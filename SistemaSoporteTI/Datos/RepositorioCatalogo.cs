// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Datos
{
    /// <summary>
    /// Repositorio ADO.NET encargado de administrar el catálogo de servicios e insumos en SQL Server.
    /// </summary>
    public class RepositorioCatalogo
    {
        private readonly ProveedorConexionSql _proveedorSql;

        /// <summary>
        /// Inicializa el repositorio de catálogo.
        /// </summary>
        /// <param name="proveedorSql">Proveedor de conexiones SQL Server.</param>
        public RepositorioCatalogo(ProveedorConexionSql proveedorSql)
        {
            _proveedorSql = proveedorSql ?? throw new ArgumentNullException(nameof(proveedorSql));
        }

        /// <summary>
        /// Consulta los conceptos activos del catálogo con filtro opcional por SKU o nombre.
        /// </summary>
        /// <param name="filtro">Texto parcial a buscar.</param>
        /// <returns>Lista ordenada de ítems de catálogo.</returns>
        public List<ItemCatalogo> ObtenerCatalogo(string filtro = "")
        {
            var lista = new List<ItemCatalogo>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            string sql = @"SELECT IdItem, CodigoSku, Tipo, Nombre, ISNULL(Descripcion, N''), PrecioUnitario, Stock, StockMinimo, Activo
                           FROM dbo.CatalogoInsumosServicios
                           WHERE Activo = 1
                             AND (@filtro = N'' OR CodigoSku LIKE @patron OR Nombre LIKE @patron)
                           ORDER BY Tipo DESC, CodigoSku ASC;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            string limpio = (filtro ?? string.Empty).Trim();
            cmd.Parameters.AddWithValue("@filtro", limpio);
            cmd.Parameters.AddWithValue("@patron", $"%{limpio}%");

            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                Enum.TryParse(lector.GetString(2), out TipoItemCatalogo tipo);
                lista.Add(new ItemCatalogo
                {
                    IdItem = lector.GetInt32(0),
                    CodigoSku = lector.GetString(1),
                    Tipo = tipo,
                    Nombre = lector.GetString(3),
                    Descripcion = lector.GetString(4),
                    PrecioUnitario = lector.GetDecimal(5),
                    Stock = lector.GetInt32(6),
                    StockMinimo = lector.GetInt32(7),
                    Activo = lector.GetBoolean(8)
                });
            }
            return lista;
        }

        /// <summary>
        /// Construye un diccionario SKU -> PrecioUnitario vigente en base de datos para auditoría rápida en memoria.
        /// </summary>
        /// <returns>Diccionario insensible a mayúsculas con los SKUs actuales.</returns>
        public Dictionary<string, decimal> ObtenerMapaPreciosPorSku()
        {
            var mapa = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            using SqlCommand cmd = new SqlCommand("SELECT CodigoSku, PrecioUnitario FROM dbo.CatalogoInsumosServicios;", conexion);
            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                mapa[lector.GetString(0)] = lector.GetDecimal(1);
            }
            return mapa;
        }

        /// <summary>
        /// Sincroniza un lote auditado de CSV contra SQL Server dentro de una única <see cref="SqlTransaction"/> atómica.
        /// </summary>
        /// <param name="items">Ítems validados y reconciliados listos para persistencia.</param>
        /// <returns>Tupla con cantidad de registros insertados y actualizados.</returns>
        public (int insertados, int actualizados) SincronizarCatalogoTransaccional(IEnumerable<ItemCsvReconciliado> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));

            int insertados = 0;
            int actualizados = 0;

            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            using SqlTransaction transaccion = conexion.BeginTransaction();
            try
            {
                foreach (ItemCsvReconciliado item in items)
                {
                    bool existe;
                    using (SqlCommand cmdExiste = new SqlCommand("SELECT COUNT(1) FROM dbo.CatalogoInsumosServicios WHERE CodigoSku = @sku;", conexion, transaccion))
                    {
                        cmdExiste.Parameters.AddWithValue("@sku", item.CodigoSku);
                        existe = Convert.ToInt32(cmdExiste.ExecuteScalar()) > 0;
                    }

                    if (!existe)
                    {
                        string sqlInsert = @"INSERT INTO dbo.CatalogoInsumosServicios
                                             (CodigoSku, Tipo, Nombre, Descripcion, PrecioUnitario, Stock, StockMinimo, Activo)
                                             VALUES (@sku, @tipo, @nombre, @desc, @precio, @stock, @stockMin, 1);";
                        using SqlCommand cmdIns = new SqlCommand(sqlInsert, conexion, transaccion);
                        cmdIns.Parameters.AddWithValue("@sku", item.CodigoSku);
                        cmdIns.Parameters.AddWithValue("@tipo", item.Tipo);
                        cmdIns.Parameters.AddWithValue("@nombre", item.Nombre);
                        cmdIns.Parameters.AddWithValue("@desc", item.Descripcion);
                        cmdIns.Parameters.AddWithValue("@precio", item.PrecioNuevo);
                        cmdIns.Parameters.AddWithValue("@stock", item.Stock);
                        cmdIns.Parameters.AddWithValue("@stockMin", item.StockMinimo);
                        cmdIns.ExecuteNonQuery();
                        insertados++;
                    }
                    else
                    {
                        string sqlUpdate = @"UPDATE dbo.CatalogoInsumosServicios
                                             SET Nombre = @nombre,
                                                 Descripcion = @desc,
                                                 PrecioUnitario = @precio,
                                                 Stock = Stock + @stockAdicional,
                                                 StockMinimo = @stockMin,
                                                 Activo = 1
                                             WHERE CodigoSku = @sku;";
                        using SqlCommand cmdUpd = new SqlCommand(sqlUpdate, conexion, transaccion);
                        cmdUpd.Parameters.AddWithValue("@nombre", item.Nombre);
                        cmdUpd.Parameters.AddWithValue("@desc", item.Descripcion);
                        cmdUpd.Parameters.AddWithValue("@precio", item.PrecioNuevo);
                        cmdUpd.Parameters.AddWithValue("@stockAdicional", item.Tipo == "Servicio" ? 0 : item.Stock);
                        cmdUpd.Parameters.AddWithValue("@stockMin", item.StockMinimo);
                        cmdUpd.Parameters.AddWithValue("@sku", item.CodigoSku);
                        cmdUpd.ExecuteNonQuery();
                        actualizados++;
                    }
                }

                transaccion.Commit();
                return (insertados, actualizados);
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }
    }
}
