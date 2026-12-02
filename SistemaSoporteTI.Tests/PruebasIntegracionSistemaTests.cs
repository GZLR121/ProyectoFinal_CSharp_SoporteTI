// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaSoporteTI.Datos;
using SistemaSoporteTI.Dominio;
using SistemaSoporteTI.Servicios;

namespace SistemaSoporteTI.Tests
{
    /// <summary>
    /// Pruebas de integración reales contra Microsoft SQL Server LocalDB y sistema de archivos (JSON/CSV).
    /// </summary>
    [TestClass]
    public class PruebasIntegracionSistemaTests
    {
        private const string NombreBdPrueba = "SoporteTIDB_Test";
        private static readonly string CadenaPrueba = $"Server=(localdb)\\MSSQLLocalDB;Database={NombreBdPrueba};Trusted_Connection=True;TrustServerCertificate=True;";
        private static ProveedorConexionSql _proveedor = null!;

        /// <summary>Crea e inicializa una base de datos aislada SoporteTIDB_Test antes de ejecutar la suite.</summary>
        [ClassInitialize]
        public static void InicializarBaseDeDatosPrueba(TestContext context)
        {
            var masterBuilder = new SqlConnectionStringBuilder(CadenaPrueba) { InitialCatalog = "master" };
            using (var conn = new SqlConnection(masterBuilder.ConnectionString))
            {
                conn.Open();
                string sqlReset = $@"
                    IF DB_ID(N'{NombreBdPrueba}') IS NOT NULL
                    BEGIN
                        ALTER DATABASE [{NombreBdPrueba}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                        DROP DATABASE [{NombreBdPrueba}];
                    END";
                using var cmd = new SqlCommand(sqlReset, conn);
                cmd.ExecuteNonQuery();
            }

            _proveedor = new ProveedorConexionSql(CadenaPrueba);
            string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Scripts", "SoporteTIDB.sql");
            _proveedor.AsegurarBaseDatosInicializada(scriptPath);
        }

        /// <summary>Elimina la base de datos temporal de pruebas al concluir toda la ejecución.</summary>
        [ClassCleanup]
        public static void LimpiarBaseDeDatosPrueba()
        {
            var masterBuilder = new SqlConnectionStringBuilder(CadenaPrueba) { InitialCatalog = "master" };
            using var conn = new SqlConnection(masterBuilder.ConnectionString);
            conn.Open();
            string sqlDrop = $@"
                IF DB_ID(N'{NombreBdPrueba}') IS NOT NULL
                BEGIN
                    ALTER DATABASE [{NombreBdPrueba}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE [{NombreBdPrueba}];
                END";
            using var cmd = new SqlCommand(sqlDrop, conn);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Verifica lectura, validación y escritura real del archivo appsettings.json.</summary>
        [TestMethod]
        public void ConfiguracionJson_GuardarYCargar_DebePersistirParametrosCorrectamente()
        {
            string tmpJson = Path.Combine(Path.GetTempPath(), $"cfg_{Guid.NewGuid():N}.json");
            try
            {
                var servicio = new ServicioConfiguracionJson(tmpJson);
                var original = new ConfiguracionNegocio
                {
                    NombreComercial = "TechCore TI Integración",
                    TasaImpuestoPorcentaje = 16.0m,
                    HoraApertura = "08:30",
                    HoraCierre = "19:30",
                    Moneda = "MXN",
                    IdiomaPorDefecto = "English",
                    PorcentajeRecargoExpress = 30.0m,
                    CadenaConexionSql = CadenaPrueba
                };

                servicio.Guardar(original);
                ConfiguracionNegocio leida = servicio.Cargar();

                Assert.AreEqual("TechCore TI Integración", leida.NombreComercial);
                Assert.AreEqual("08:30", leida.HoraApertura);
                Assert.AreEqual(30.0m, leida.PorcentajeRecargoExpress);
                Assert.AreEqual("English", leida.IdiomaPorDefecto);
            }
            finally
            {
                if (File.Exists(tmpJson)) File.Delete(tmpJson);
            }
        }

        /// <summary>Verifica que el diccionario JSON de internacionalización cargue Español e Inglés completos.</summary>
        [TestMethod]
        public void IdiomasJson_CargarYAlternar_DebeCargarEspanolEInglesCompletos()
        {
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recursos", "etiquetas.json");
            var gestor = new GestorIdiomaService(ruta);

            gestor.CargarDesdeArchivo("Español");
            Assert.AreEqual(2, gestor.IdiomasDisponibles.Count);
            Assert.AreEqual("Español", gestor.EtiquetasActuales.Idioma);

            gestor.SeleccionarIdiomaPorNombre("English");
            Assert.AreEqual("English", gestor.EtiquetasActuales.Idioma);
            Assert.IsTrue(gestor.EtiquetasActuales.ColumnasTablero.Count >= 9);
        }

        /// <summary>Verifica inserción, consulta, actualización y baja de Cliente + Equipo en SQL Server.</summary>
        [TestMethod]
        public void SqlServer_CrudClienteYEquipo_DebePersistirYConsultarSinErrores()
        {
            var repo = new RepositorioClientesEquipos(_proveedor);
            string rfcUnico = $"TST{DateTime.Now:HHmmss}A1";

            var cliente = new Cliente
            {
                NombreCompleto = "Empresa Pruebas Integración S.A.",
                Rfc = rfcUnico,
                Telefono = "449-999-0000",
                Correo = "qa@techcoreti.mx",
                NivelMembresia = NivelMembresiaCliente.CorporativoVip,
                Activo = true
            };

            int idCli = repo.InsertarCliente(cliente);
            Assert.IsTrue(idCli > 0);

            var equipo = new EquipoComputo
            {
                IdCliente = idCli,
                TipoEquipo = "Servidor",
                Marca = "Dell",
                Modelo = "PowerEdge R250",
                NumeroSerie = $"SN-TEST-{Guid.NewGuid():N}".Substring(0, 18),
                Especificaciones = "Xeon 32GB ECC"
            };
            int idEq = repo.InsertarEquipo(equipo);
            Assert.IsTrue(idEq > 0);

            cliente.Telefono = "449-111-2222";
            repo.ActualizarCliente(cliente);

            List<Cliente> encontrados = repo.BuscarClientes(rfcUnico);
            Assert.AreEqual(1, encontrados.Count);
            Assert.AreEqual("449-111-2222", encontrados[0].Telefono);

            Assert.IsTrue(repo.DarDeBajaEquipo(idEq));
            Assert.IsTrue(repo.DarDeBajaCliente(idCli));
        }

        /// <summary>Verifica que consultas parametrizadas bloqueen intentos de inyección SQL en búsqueda en vivo.</summary>
        [TestMethod]
        public void SqlServer_BusquedaConIntentoInyeccionSql_NoDebeAlterarTablaClientes()
        {
            var repo = new RepositorioClientesEquipos(_proveedor);
            int antes = repo.BuscarClientes().Count;

            List<Cliente> resultado = repo.BuscarClientes("'; DROP TABLE dbo.Clientes; --");
            int despues = repo.BuscarClientes().Count;

            Assert.AreEqual(0, resultado.Count);
            Assert.AreEqual(antes, despues);
        }

        /// <summary>Verifica que CrearOrdenTransaccional descuente stock real en SQL Server.</summary>
        [TestMethod]
        public void SqlServer_CrearOrdenTransaccional_DebeDescontarStockYRegistrarOrden()
        {
            var repoOrdenes = new RepositorioOrdenesAgenda(_proveedor);
            var repoCat = new RepositorioCatalogo(_proveedor);
            var repoCli = new RepositorioClientesEquipos(_proveedor);

            List<ItemCatalogo> catalogoAntes = repoCat.ObtenerCatalogo("REF-NVME500");
            int stockInicial = catalogoAntes[0].Stock;

            List<Cliente> clientes = repoCli.BuscarClientes("", true);
            List<EquipoComputo> equipos = repoCli.ObtenerEquiposPorCliente(clientes[0].IdCliente);

            var orden = new OrdenServicio
            {
                Folio = $"ORD-TEST-{Guid.NewGuid():N}".Substring(0, 18),
                IdCliente = clientes[0].IdCliente,
                IdEquipo = equipos[0].IdEquipo,
                IdTecnico = 1,
                TipoServicio = TipoServicioOrden.Estandar,
                FechaHoraInicio = DateTime.Today.AddDays(5).AddHours(9),
                FechaHoraFin = DateTime.Today.AddDays(5).AddHours(10),
                Diagnostico = "Prueba integración descuento stock",
                Estatus = EstatusOrden.Pendiente,
                SubtotalManoObra = 0m,
                SubtotalInsumos = catalogoAntes[0].PrecioUnitario * 2,
                Impuesto = 100m,
                Total = 1660m,
                Detalles = new List<DetalleOrden>
                {
                    new DetalleOrden
                    {
                        IdItem = catalogoAntes[0].IdItem,
                        CodigoSku = catalogoAntes[0].CodigoSku,
                        TipoItem = TipoItemCatalogo.Refaccion,
                        NombreItem = catalogoAntes[0].Nombre,
                        Cantidad = 2,
                        PrecioUnitario = catalogoAntes[0].PrecioUnitario
                    }
                }
            };

            int idOrden = repoOrdenes.CrearOrdenTransaccional(orden);
            Assert.IsTrue(idOrden > 0);

            int stockDespues = repoCat.ObtenerCatalogo("REF-NVME500")[0].Stock;
            Assert.AreEqual(stockInicial - 2, stockDespues);
        }

        /// <summary>Verifica que cancelar una orden en SQL Server reintegre automáticamente el stock al catálogo.</summary>
        [TestMethod]
        public void SqlServer_CancelarOrdenTransaccional_DebeReintegrarStock()
        {
            var repoOrdenes = new RepositorioOrdenesAgenda(_proveedor);
            var repoCat = new RepositorioCatalogo(_proveedor);
            var repoCli = new RepositorioClientesEquipos(_proveedor);

            ItemCatalogo ram = repoCat.ObtenerCatalogo("REF-RAM16D4")[0];
            int stockAntes = ram.Stock;

            List<Cliente> clientes = repoCli.BuscarClientes("", true);
            List<EquipoComputo> equipos = repoCli.ObtenerEquiposPorCliente(clientes[0].IdCliente);

            var orden = new OrdenServicio
            {
                Folio = $"ORD-CANC-{Guid.NewGuid():N}".Substring(0, 18),
                IdCliente = clientes[0].IdCliente,
                IdEquipo = equipos[0].IdEquipo,
                IdTecnico = 2,
                TipoServicio = TipoServicioOrden.Estandar,
                FechaHoraInicio = DateTime.Today.AddDays(6).AddHours(11),
                FechaHoraFin = DateTime.Today.AddDays(6).AddHours(12),
                Diagnostico = "Prueba cancelación y reintegro",
                Estatus = EstatusOrden.Pendiente,
                SubtotalInsumos = ram.PrecioUnitario * 3,
                Total = 2400m,
                Detalles = new List<DetalleOrden>
                {
                    new DetalleOrden
                    {
                        IdItem = ram.IdItem,
                        CodigoSku = ram.CodigoSku,
                        TipoItem = TipoItemCatalogo.Refaccion,
                        NombreItem = ram.Nombre,
                        Cantidad = 3,
                        PrecioUnitario = ram.PrecioUnitario
                    }
                }
            };

            int idOrden = repoOrdenes.CrearOrdenTransaccional(orden);
            Assert.AreEqual(stockAntes - 3, repoCat.ObtenerCatalogo("REF-RAM16D4")[0].Stock);

            repoOrdenes.CambiarEstatusTransaccional(idOrden, EstatusOrden.Cancelada);
            Assert.AreEqual(stockAntes, repoCat.ObtenerCatalogo("REF-RAM16D4")[0].Stock);
        }

        /// <summary>Verifica sincronización transaccional CSV -> SQL Server (inserción de nuevos y actualización de precios).</summary>
        [TestMethod]
        public void SqlServer_SincronizarCsvMuestra_DebeInsertarYActualizarTransaccionalmente()
        {
            var repoCat = new RepositorioCatalogo(_proveedor);
            var csvService = new ServicioCatalogoCsv();
            string rutaMuestra = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Muestras", "catalogo_insumos_ti_lote.csv");

            Dictionary<string, decimal> preciosBd = repoCat.ObtenerMapaPreciosPorSku();
            ResultadoAuditoriaCsv auditoria = csvService.AuditarYSanitizarCsv(rutaMuestra, preciosBd);

            (int ins, int act) = repoCat.SincronizarCatalogoTransaccional(auditoria.ItemsValidos);

            Assert.IsTrue(ins >= 4);
            Assert.IsTrue(act >= 3);
            Assert.AreEqual(3, auditoria.ErroresBitacora.Count);
        }

        /// <summary>Verifica exportación real de órdenes finalizadas hacia un archivo CSV con corte de caja.</summary>
        [TestMethod]
        public void ExportarCsv_OrdenesCerradasDesdeSql_DebeGenerarArchivoConResumen()
        {
            var repoOrdenes = new RepositorioOrdenesAgenda(_proveedor);
            var csvService = new ServicioCatalogoCsv();
            List<OrdenServicio> todas = repoOrdenes.ObtenerOrdenes();

            string tmpOut = Path.Combine(Path.GetTempPath(), $"corte_{Guid.NewGuid():N}.csv");
            try
            {
                int exportadas = csvService.ExportarOrdenesCerradasCsv(tmpOut, todas, new ConfiguracionNegocio());
                Assert.IsTrue(exportadas >= 2);
                string texto = File.ReadAllText(tmpOut, Encoding.UTF8);
                Assert.IsTrue(texto.Contains("RESUMEN CORTE DE CAJA"));
            }
            finally
            {
                if (File.Exists(tmpOut)) File.Delete(tmpOut);
            }
        }
    }
}
