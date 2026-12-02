// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Datos
{
    /// <summary>
    /// Repositorio ADO.NET que gestiona técnicos, citas en agenda y operaciones transaccionales de órdenes de servicio.
    /// </summary>
    public class RepositorioOrdenesAgenda
    {
        private readonly ProveedorConexionSql _proveedorSql;

        /// <summary>
        /// Inicializa el repositorio de órdenes y agenda.
        /// </summary>
        /// <param name="proveedorSql">Proveedor de conexiones SQL Server.</param>
        public RepositorioOrdenesAgenda(ProveedorConexionSql proveedorSql)
        {
            _proveedorSql = proveedorSql ?? throw new ArgumentNullException(nameof(proveedorSql));
        }

        /// <summary>
        /// Obtiene la plantilla de técnicos activos disponibles para asignación.
        /// </summary>
        /// <returns>Lista de especialistas.</returns>
        public List<TecnicoEspecialista> ObtenerTecnicosActivos()
        {
            var lista = new List<TecnicoEspecialista>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            using SqlCommand cmd = new SqlCommand("SELECT IdTecnico, NombreCompleto, Especialidad, Correo, Activo FROM dbo.Tecnicos WHERE Activo = 1 ORDER BY IdTecnico;", conexion);
            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new TecnicoEspecialista
                {
                    IdTecnico = lector.GetInt32(0),
                    NombreCompleto = lector.GetString(1),
                    Especialidad = lector.GetString(2),
                    Correo = lector.GetString(3),
                    Activo = lector.GetBoolean(4)
                });
            }
            return lista;
        }

        /// <summary>
        /// Consulta todas las órdenes con datos relacionados de cliente, equipo y técnico mediante INNER JOIN.
        /// </summary>
        /// <param name="estatusFiltro">Estatus específico o vacío/TODOS para incluir todos.</param>
        /// <param name="textoFiltro">Filtro libre por folio, cliente o técnico.</param>
        /// <returns>Lista de órdenes de servicio ordenadas de más reciente a más antigua.</returns>
        public List<OrdenServicio> ObtenerOrdenes(string estatusFiltro = "", string textoFiltro = "")
        {
            var lista = new List<OrdenServicio>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            string sql = @"SELECT o.IdOrden, o.Folio, o.IdCliente, o.IdEquipo, o.IdTecnico, o.TipoServicio,
                                  o.FechaHoraInicio, o.FechaHoraFin, o.Diagnostico, o.Estatus,
                                  o.SubtotalManoObra, o.SubtotalInsumos, o.AjustePolimorfico, o.DescuentoAplicado,
                                  o.Impuesto, o.Total,
                                  c.NombreCompleto,
                                  (e.TipoEquipo + N' ' + e.Marca + N' ' + e.Modelo) AS EquipoResumen,
                                  t.NombreCompleto
                           FROM dbo.OrdenesServicio o
                           INNER JOIN dbo.Clientes c ON o.IdCliente = c.IdCliente
                           INNER JOIN dbo.EquiposComputo e ON o.IdEquipo = e.IdEquipo
                           INNER JOIN dbo.Tecnicos t ON o.IdTecnico = t.IdTecnico
                           WHERE (@estatus = N'' OR o.Estatus = @estatus)
                             AND (@texto = N'' OR o.Folio LIKE @patron OR c.NombreCompleto LIKE @patron OR t.NombreCompleto LIKE @patron)
                           ORDER BY o.FechaHoraInicio DESC, o.IdOrden DESC;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            string est = string.Equals(estatusFiltro, "TODOS", StringComparison.OrdinalIgnoreCase) ? string.Empty : (estatusFiltro ?? string.Empty).Trim();
            string txt = (textoFiltro ?? string.Empty).Trim();
            cmd.Parameters.AddWithValue("@estatus", est);
            cmd.Parameters.AddWithValue("@texto", txt);
            cmd.Parameters.AddWithValue("@patron", $"%{txt}%");

            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                Enum.TryParse(lector.GetString(5), out TipoServicioOrden tipoSrv);
                Enum.TryParse(lector.GetString(9), out EstatusOrden estatus);

                lista.Add(new OrdenServicio
                {
                    IdOrden = lector.GetInt32(0),
                    Folio = lector.GetString(1),
                    IdCliente = lector.GetInt32(2),
                    IdEquipo = lector.GetInt32(3),
                    IdTecnico = lector.GetInt32(4),
                    TipoServicio = tipoSrv,
                    FechaHoraInicio = lector.GetDateTime(6),
                    FechaHoraFin = lector.GetDateTime(7),
                    Diagnostico = lector.GetString(8),
                    Estatus = estatus,
                    SubtotalManoObra = lector.GetDecimal(10),
                    SubtotalInsumos = lector.GetDecimal(11),
                    AjustePolimorfico = lector.GetDecimal(12),
                    DescuentoAplicado = lector.GetDecimal(13),
                    Impuesto = lector.GetDecimal(14),
                    Total = lector.GetDecimal(15),
                    NombreCliente = lector.GetString(16),
                    EquipoResumen = lector.GetString(17),
                    NombreTecnico = lector.GetString(18)
                });
            }
            return lista;
        }

        /// <summary>
        /// Obtiene el detalle de partidas asociadas a una orden específica.
        /// </summary>
        /// <param name="idOrden">Identificador de la orden.</param>
        /// <returns>Lista de partidas aplicadas.</returns>
        public List<DetalleOrden> ObtenerDetallesPorOrden(int idOrden)
        {
            var detalles = new List<DetalleOrden>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            string sql = @"SELECT IdDetalle, IdOrden, IdItem, CodigoSku, TipoItem, NombreItem, Cantidad, PrecioUnitario
                           FROM dbo.DetalleOrdenServicio
                           WHERE IdOrden = @idOrden;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@idOrden", idOrden);

            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                Enum.TryParse(lector.GetString(4), out TipoItemCatalogo tipoItem);
                detalles.Add(new DetalleOrden
                {
                    IdDetalle = lector.GetInt32(0),
                    IdOrden = lector.GetInt32(1),
                    IdItem = lector.GetInt32(2),
                    CodigoSku = lector.GetString(3),
                    TipoItem = tipoItem,
                    NombreItem = lector.GetString(5),
                    Cantidad = lector.GetInt32(6),
                    PrecioUnitario = lector.GetDecimal(7)
                });
            }
            return detalles;
        }

        /// <summary>
        /// Obtiene las citas activas (Pendiente o EnProceso) de un técnico para una fecha específica.
        /// Base de consulta para el algoritmo de No-Solapamiento.
        /// </summary>
        /// <param name="idTecnico">Identificador del especialista.</param>
        /// <param name="fecha">Día a consultar.</param>
        /// <param name="idOrdenExcluir">Opcional: Id de la orden en reprogramación para excluirla.</param>
        /// <returns>Lista de citas ordenadas cronológicamente por hora de inicio.</returns>
        public List<OrdenServicio> ObtenerCitasActivasTecnicoPorFecha(int idTecnico, DateTime fecha, int? idOrdenExcluir = null)
        {
            var citas = new List<OrdenServicio>();
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();

            DateTime inicioDia = fecha.Date;
            DateTime finDia = inicioDia.AddDays(1);

            string sql = @"SELECT o.IdOrden, o.Folio, o.FechaHoraInicio, o.FechaHoraFin, o.Estatus, c.NombreCompleto
                           FROM dbo.OrdenesServicio o
                           INNER JOIN dbo.Clientes c ON o.IdCliente = c.IdCliente
                           WHERE o.IdTecnico = @idTec
                             AND o.Estatus <> N'Cancelada'
                             AND o.FechaHoraInicio >= @inicioDia
                             AND o.FechaHoraInicio < @finDia
                             AND (@excluirId IS NULL OR o.IdOrden <> @excluirId)
                           ORDER BY o.FechaHoraInicio ASC;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@idTec", idTecnico);
            cmd.Parameters.AddWithValue("@inicioDia", inicioDia);
            cmd.Parameters.AddWithValue("@finDia", finDia);
            cmd.Parameters.AddWithValue("@excluirId", idOrdenExcluir.HasValue ? (object)idOrdenExcluir.Value : DBNull.Value);

            using SqlDataReader lector = cmd.ExecuteReader();
            while (lector.Read())
            {
                Enum.TryParse(lector.GetString(4), out EstatusOrden est);
                citas.Add(new OrdenServicio
                {
                    IdOrden = lector.GetInt32(0),
                    Folio = lector.GetString(1),
                    FechaHoraInicio = lector.GetDateTime(2),
                    FechaHoraFin = lector.GetDateTime(3),
                    Estatus = est,
                    NombreCliente = lector.GetString(5)
                });
            }
            return citas;
        }

        /// <summary>
        /// Inserta una orden, todas sus partidas y descuenta el inventario de refacciones dentro de una <see cref="SqlTransaction"/>.
        /// </summary>
        /// <param name="orden">Orden completa con su colección de partidas.</param>
        /// <returns>Identificador generado en SQL Server.</returns>
        public int CrearOrdenTransaccional(OrdenServicio orden)
        {
            if (orden == null) throw new ArgumentNullException(nameof(orden));

            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            using SqlTransaction transaccion = conexion.BeginTransaction();
            try
            {
                if (string.IsNullOrWhiteSpace(orden.Folio))
                {
                    orden.Folio = $"ORD-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";
                }

                string sqlOrden = @"INSERT INTO dbo.OrdenesServicio
                                    (Folio, IdCliente, IdEquipo, IdTecnico, TipoServicio, FechaHoraInicio, FechaHoraFin, Diagnostico, Estatus,
                                     SubtotalManoObra, SubtotalInsumos, AjustePolimorfico, DescuentoAplicado, Impuesto, Total)
                                    OUTPUT INSERTED.IdOrden
                                    VALUES (@folio, @idCli, @idEq, @idTec, @tipoSrv, @inicio, @fin, @diag, @estatus,
                                            @subMo, @subIns, @ajuste, @desc, @iva, @total);";

                int idGenerado;
                using (SqlCommand cmdOrd = new SqlCommand(sqlOrden, conexion, transaccion))
                {
                    cmdOrd.Parameters.AddWithValue("@folio", orden.Folio);
                    cmdOrd.Parameters.AddWithValue("@idCli", orden.IdCliente);
                    cmdOrd.Parameters.AddWithValue("@idEq", orden.IdEquipo);
                    cmdOrd.Parameters.AddWithValue("@idTec", orden.IdTecnico);
                    cmdOrd.Parameters.AddWithValue("@tipoSrv", orden.TipoServicio.ToString());
                    cmdOrd.Parameters.AddWithValue("@inicio", orden.FechaHoraInicio);
                    cmdOrd.Parameters.AddWithValue("@fin", orden.FechaHoraFin);
                    cmdOrd.Parameters.AddWithValue("@diag", orden.Diagnostico);
                    cmdOrd.Parameters.AddWithValue("@estatus", orden.Estatus.ToString());
                    cmdOrd.Parameters.AddWithValue("@subMo", orden.SubtotalManoObra);
                    cmdOrd.Parameters.AddWithValue("@subIns", orden.SubtotalInsumos);
                    cmdOrd.Parameters.AddWithValue("@ajuste", orden.AjustePolimorfico);
                    cmdOrd.Parameters.AddWithValue("@desc", orden.DescuentoAplicado);
                    cmdOrd.Parameters.AddWithValue("@iva", orden.Impuesto);
                    cmdOrd.Parameters.AddWithValue("@total", orden.Total);
                    idGenerado = Convert.ToInt32(cmdOrd.ExecuteScalar());
                }

                foreach (DetalleOrden det in orden.Detalles)
                {
                    if (det.TipoItem == TipoItemCatalogo.Refaccion)
                    {
                        using SqlCommand cmdStock = new SqlCommand("SELECT Stock FROM dbo.CatalogoInsumosServicios WHERE IdItem = @idItem;", conexion, transaccion);
                        cmdStock.Parameters.AddWithValue("@idItem", det.IdItem);
                        int stockActual = Convert.ToInt32(cmdStock.ExecuteScalar());
                        if (stockActual < det.Cantidad)
                        {
                            throw new InvalidOperationException($"Stock insuficiente para la refacción {det.NombreItem} (Disponible: {stockActual}, Solicitado: {det.Cantidad}).");
                        }

                        using SqlCommand cmdDesc = new SqlCommand("UPDATE dbo.CatalogoInsumosServicios SET Stock = Stock - @cant WHERE IdItem = @idItem;", conexion, transaccion);
                        cmdDesc.Parameters.AddWithValue("@cant", det.Cantidad);
                        cmdDesc.Parameters.AddWithValue("@idItem", det.IdItem);
                        cmdDesc.ExecuteNonQuery();
                    }

                    string sqlDet = @"INSERT INTO dbo.DetalleOrdenServicio
                                      (IdOrden, IdItem, CodigoSku, TipoItem, NombreItem, Cantidad, PrecioUnitario, SubtotalLinea)
                                      VALUES (@idOrd, @idItem, @sku, @tipo, @nombre, @cant, @precio, @sub);";
                    using SqlCommand cmdDet = new SqlCommand(sqlDet, conexion, transaccion);
                    cmdDet.Parameters.AddWithValue("@idOrd", idGenerado);
                    cmdDet.Parameters.AddWithValue("@idItem", det.IdItem);
                    cmdDet.Parameters.AddWithValue("@sku", det.CodigoSku);
                    cmdDet.Parameters.AddWithValue("@tipo", det.TipoItem.ToString());
                    cmdDet.Parameters.AddWithValue("@nombre", det.NombreItem);
                    cmdDet.Parameters.AddWithValue("@cant", det.Cantidad);
                    cmdDet.Parameters.AddWithValue("@precio", det.PrecioUnitario);
                    cmdDet.Parameters.AddWithValue("@sub", det.SubtotalLinea);
                    cmdDet.ExecuteNonQuery();
                }

                transaccion.Commit();
                orden.IdOrden = idGenerado;
                return idGenerado;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Cambia el estatus de una orden dentro de una transacción. Si pasa a Cancelada desde un estatus activo,
        /// reintegra automáticamente las refacciones consumidas al inventario en SQL Server.
        /// </summary>
        /// <param name="idOrden">Identificador de la orden.</param>
        /// <param name="nuevoEstatus">Nuevo estatus operativo.</param>
        public void CambiarEstatusTransaccional(int idOrden, EstatusOrden nuevoEstatus)
        {
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            using SqlTransaction transaccion = conexion.BeginTransaction();
            try
            {
                string estatusPrevioTxt = string.Empty;
                using (SqlCommand cmdGet = new SqlCommand("SELECT Estatus FROM dbo.OrdenesServicio WHERE IdOrden = @id;", conexion, transaccion))
                {
                    cmdGet.Parameters.AddWithValue("@id", idOrden);
                    estatusPrevioTxt = cmdGet.ExecuteScalar()?.ToString() ?? string.Empty;
                }

                using (SqlCommand cmdUpd = new SqlCommand("UPDATE dbo.OrdenesServicio SET Estatus = @est WHERE IdOrden = @id;", conexion, transaccion))
                {
                    cmdUpd.Parameters.AddWithValue("@est", nuevoEstatus.ToString());
                    cmdUpd.Parameters.AddWithValue("@id", idOrden);
                    cmdUpd.ExecuteNonQuery();
                }

                if (nuevoEstatus == EstatusOrden.Cancelada && estatusPrevioTxt != EstatusOrden.Cancelada.ToString())
                {
                    var aReintegrar = new List<(int idItem, int cant)>();
                    string sqlDet = "SELECT IdItem, Cantidad FROM dbo.DetalleOrdenServicio WHERE IdOrden = @id AND TipoItem = N'Refaccion';";
                    using (SqlCommand cmdDet = new SqlCommand(sqlDet, conexion, transaccion))
                    {
                        cmdDet.Parameters.AddWithValue("@id", idOrden);
                        using SqlDataReader r = cmdDet.ExecuteReader();
                        while (r.Read())
                        {
                            aReintegrar.Add((r.GetInt32(0), r.GetInt32(1)));
                        }
                    }

                    foreach ((int idItem, int cant) in aReintegrar)
                    {
                        using SqlCommand cmdRestore = new SqlCommand("UPDATE dbo.CatalogoInsumosServicios SET Stock = Stock + @c WHERE IdItem = @id;", conexion, transaccion);
                        cmdRestore.Parameters.AddWithValue("@c", cant);
                        cmdRestore.Parameters.AddWithValue("@id", idItem);
                        cmdRestore.ExecuteNonQuery();
                    }
                }

                transaccion.Commit();
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Reprograma el técnico y rango horario de una orden existente tras validar no-solapamiento.
        /// </summary>
        /// <param name="idOrden">Identificador de la orden.</param>
        /// <param name="idTecnico">Técnico asignado.</param>
        /// <param name="nuevoInicio">Nueva fecha/hora de inicio.</param>
        /// <param name="nuevoFin">Nueva fecha/hora de finalización.</param>
        public void ReprogramarOrden(int idOrden, int idTecnico, DateTime nuevoInicio, DateTime nuevoFin)
        {
            using SqlConnection conexion = _proveedorSql.CrearConexion();
            conexion.Open();
            string sql = @"UPDATE dbo.OrdenesServicio
                           SET IdTecnico = @tec,
                               FechaHoraInicio = @ini,
                               FechaHoraFin = @fin
                           WHERE IdOrden = @id;";

            using SqlCommand cmd = new SqlCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@tec", idTecnico);
            cmd.Parameters.AddWithValue("@ini", nuevoInicio);
            cmd.Parameters.AddWithValue("@fin", nuevoFin);
            cmd.Parameters.AddWithValue("@id", idOrden);
            cmd.ExecuteNonQuery();
        }
    }
}
