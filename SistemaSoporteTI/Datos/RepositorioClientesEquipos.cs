// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Datos
{
    /// <summary>
    /// Repositorio ADO.NET responsable del CRUD parametrizado de Clientes y Equipos de Cómputo en SQL Server.
    /// </summary>
    public class RepositorioClientesEquipos
    {
        private readonly ProveedorConexionSql _proveedorSql;

        /// <summary>
        /// Inicializa el repositorio con el proveedor de conexiones SQL Server.
        /// </summary>
        /// <param name="proveedorSql">Proveedor de conexión configurado.</param>
        public RepositorioClientesEquipos(ProveedorConexionSql proveedorSql)
        {
            _proveedorSql = proveedorSql ?? throw new ArgumentNullException(nameof(proveedorSql));
        }

        /// <summary>
        /// Consulta clientes con filtro de búsqueda parcial por nombre o RFC utilizando parámetros SQL.
        /// </summary>
        /// <param name="filtroTexto">Texto de búsqueda libre (vacío para todos).</param>
        /// <param name="soloActivos">Indica si se omiten los dados de baja lógica.</param>
        /// <returns>Lista tipada de clientes.</returns>
        public List<Cliente> BuscarClientes(string filtroTexto = "", bool soloActivos = false)
        {
            var lista = new List<Cliente>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            string sql = @"SELECT IdCliente, NombreCompleto, Rfc, Telefono, Correo, NivelMembresia, FechaRegistro, Activo
                           FROM dbo.Clientes
                           WHERE (@soloActivos = 0 OR Activo = 1)
                             AND (@filtro = N'' OR NombreCompleto LIKE @patron OR Rfc LIKE @patron OR Correo LIKE @patron)
                           ORDER BY IdCliente DESC;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            string limpio = (filtroTexto ?? string.Empty).Trim();
            cmd.Parameters.AddWithValue("@soloActivos", soloActivos ? 1 : 0);
            cmd.Parameters.AddWithValue("@filtro", limpio);
            cmd.Parameters.AddWithValue("@patron", $"%{limpio}%");

            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                Enum.TryParse(lector.GetString(5), out NivelMembresiaCliente membresia);
                lista.Add(new Cliente
                {
                    IdCliente = lector.GetInt32(0),
                    NombreCompleto = lector.GetString(1),
                    Rfc = lector.GetString(2),
                    Telefono = lector.GetString(3),
                    Correo = lector.GetString(4),
                    NivelMembresia = membresia,
                    FechaRegistro = lector.GetDateTime(6),
                    Activo = lector.GetBoolean(7)
                });
            }
            return lista;
        }

        /// <summary>
        /// Inserta un nuevo cliente en SQL Server y devuelve su identificador generado.
        /// </summary>
        /// <param name="cliente">Entidad cliente validada.</param>
        /// <returns>IdCliente generado por SQL Server.</returns>
        public int InsertarCliente(Cliente cliente)
        {
            if (cliente == null) throw new ArgumentNullException(nameof(cliente));

            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            string sql = @"INSERT INTO dbo.Clientes (NombreCompleto, Rfc, Telefono, Correo, NivelMembresia, Activo)
                           OUTPUT INSERTED.IdCliente
                           VALUES (@nombre, @rfc, @tel, @correo, @membresia, @activo);";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@nombre", cliente.NombreCompleto.Trim());
            cmd.Parameters.AddWithValue("@rfc", cliente.Rfc.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@tel", cliente.Telefono.Trim());
            cmd.Parameters.AddWithValue("@correo", cliente.Correo.Trim());
            cmd.Parameters.AddWithValue("@membresia", cliente.NivelMembresia.ToString());
            cmd.Parameters.AddWithValue("@activo", cliente.Activo);

            int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
            cliente.IdCliente = idGenerado;
            return idGenerado;
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente mediante consulta parametrizada.
        /// </summary>
        /// <param name="cliente">Entidad cliente modificada.</param>
        public void ActualizarCliente(Cliente cliente)
        {
            if (cliente == null) throw new ArgumentNullException(nameof(cliente));

            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            string sql = @"UPDATE dbo.Clientes
                           SET NombreCompleto = @nombre,
                               Rfc = @rfc,
                               Telefono = @tel,
                               Correo = @correo,
                               NivelMembresia = @membresia,
                               Activo = @activo
                           WHERE IdCliente = @id;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@nombre", cliente.NombreCompleto.Trim());
            cmd.Parameters.AddWithValue("@rfc", cliente.Rfc.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@tel", cliente.Telefono.Trim());
            cmd.Parameters.AddWithValue("@correo", cliente.Correo.Trim());
            cmd.Parameters.AddWithValue("@membresia", cliente.NivelMembresia.ToString());
            cmd.Parameters.AddWithValue("@activo", cliente.Activo);
            cmd.Parameters.AddWithValue("@id", cliente.IdCliente);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Intenta realizar baja física si el cliente no tiene equipos u órdenes asociadas;
        /// en caso contrario aplica baja lógica (<c>Activo = 0</c>) de forma segura.
        /// </summary>
        /// <param name="idCliente">Identificador del cliente.</param>
        /// <returns>True si fue baja física, False si se aplicó baja lógica por integridad referencial.</returns>
        public bool DarDeBajaCliente(int idCliente)
        {
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            try
            {
                using SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.Clientes WHERE IdCliente = @id;", conexion);
                cmdDel.Parameters.AddWithValue("@id", idCliente);
                cmdDel.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                using SqlCommand cmdLogica = new SqlCommand("UPDATE dbo.Clientes SET Activo = 0 WHERE IdCliente = @id;", conexion);
                cmdLogica.Parameters.AddWithValue("@id", idCliente);
                cmdLogica.ExecuteNonQuery();
                return false;
            }
        }

        /// <summary>
        /// Obtiene los equipos de cómputo registrados para un cliente determinado.
        /// </summary>
        /// <param name="idCliente">Identificador del cliente propietario.</param>
        /// <returns>Lista tipada de equipos.</returns>
        public List<EquipoComputo> ObtenerEquiposPorCliente(int idCliente)
        {
            var lista = new List<EquipoComputo>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            string sql = @"SELECT e.IdEquipo, e.IdCliente, c.NombreCompleto, e.TipoEquipo, e.Marca, e.Modelo, e.NumeroSerie, ISNULL(e.Especificaciones, N''), e.Activo
                           FROM dbo.EquiposComputo e
                           INNER JOIN dbo.Clientes c ON e.IdCliente = c.IdCliente
                           WHERE e.IdCliente = @idCliente
                           ORDER BY e.IdEquipo DESC;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@idCliente", idCliente);

            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new EquipoComputo
                {
                    IdEquipo = lector.GetInt32(0),
                    IdCliente = lector.GetInt32(1),
                    NombreCliente = lector.GetString(2),
                    TipoEquipo = lector.GetString(3),
                    Marca = lector.GetString(4),
                    Modelo = lector.GetString(5),
                    NumeroSerie = lector.GetString(6),
                    Especificaciones = lector.GetString(7),
                    Activo = lector.GetBoolean(8)
                });
            }
            return lista;
        }

        /// <summary>
        /// Inserta un nuevo equipo de cómputo vinculado a un cliente y devuelve su Id generado.
        /// </summary>
        /// <param name="equipo">Entidad equipo a insertar.</param>
        /// <returns>IdEquipo generado.</returns>
        public int InsertarEquipo(EquipoComputo equipo)
        {
            if (equipo == null) throw new ArgumentNullException(nameof(equipo));

            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            string sql = @"INSERT INTO dbo.EquiposComputo (IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Especificaciones, Activo)
                           OUTPUT INSERTED.IdEquipo
                           VALUES (@idCli, @tipo, @marca, @modelo, @serie, @espec, @activo);";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@idCli", equipo.IdCliente);
            cmd.Parameters.AddWithValue("@tipo", equipo.TipoEquipo.Trim());
            cmd.Parameters.AddWithValue("@marca", equipo.Marca.Trim());
            cmd.Parameters.AddWithValue("@modelo", equipo.Modelo.Trim());
            cmd.Parameters.AddWithValue("@serie", equipo.NumeroSerie.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@espec", equipo.Especificaciones.Trim());
            cmd.Parameters.AddWithValue("@activo", equipo.Activo);

            int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
            equipo.IdEquipo = idGenerado;
            return idGenerado;
        }

        /// <summary>
        /// Actualiza los datos técnicos de un equipo existente.
        /// </summary>
        /// <param name="equipo">Entidad equipo con datos actualizados.</param>
        public void ActualizarEquipo(EquipoComputo equipo)
        {
            if (equipo == null) throw new ArgumentNullException(nameof(equipo));

            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            string sql = @"UPDATE dbo.EquiposComputo
                           SET TipoEquipo = @tipo,
                               Marca = @marca,
                               Modelo = @modelo,
                               NumeroSerie = @serie,
                               Especificaciones = @espec,
                               Activo = @activo
                           WHERE IdEquipo = @id;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@tipo", equipo.TipoEquipo.Trim());
            cmd.Parameters.AddWithValue("@marca", equipo.Marca.Trim());
            cmd.Parameters.AddWithValue("@modelo", equipo.Modelo.Trim());
            cmd.Parameters.AddWithValue("@serie", equipo.NumeroSerie.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@espec", equipo.Especificaciones.Trim());
            cmd.Parameters.AddWithValue("@activo", equipo.Activo);
            cmd.Parameters.AddWithValue("@id", equipo.IdEquipo);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Da de baja un equipo (física si no tiene órdenes, lógica si posee historial de órdenes).
        /// </summary>
        /// <param name="idEquipo">Identificador del equipo.</param>
        /// <returns>True si se eliminó físicamente, False si pasó a baja lógica.</returns>
        public bool DarDeBajaEquipo(int idEquipo)
        {
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            try
            {
                using SqlCommand cmdDel = new SqlCommand("DELETE FROM dbo.EquiposComputo WHERE IdEquipo = @id;", conexion);
                cmdDel.Parameters.AddWithValue("@id", idEquipo);
                cmdDel.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                using SqlCommand cmdLogica = new SqlCommand("UPDATE dbo.EquiposComputo SET Activo = 0 WHERE IdEquipo = @id;", conexion);
                cmdLogica.Parameters.AddWithValue("@id", idEquipo);
                cmdLogica.ExecuteNonQuery();
                return false;
            }
        }
    }
}
