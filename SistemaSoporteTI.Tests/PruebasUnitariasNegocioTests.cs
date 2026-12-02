// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaSoporteTI.Dominio;
using SistemaSoporteTI.Servicios;

namespace SistemaSoporteTI.Tests
{
    /// <summary>
    /// Pruebas unitarias enfocadas en los 3 retos de lógica de programación y reglas de dominio.
    /// </summary>
    [TestClass]
    public class PruebasUnitariasNegocioTests
    {
        private readonly ConfiguracionNegocio _configBase = new ConfiguracionNegocio
        {
            NombreComercial = "TechCore TI Test",
            TasaImpuestoPorcentaje = 16.0m,
            HoraApertura = "08:00",
            HoraCierre = "19:00",
            Moneda = "MXN",
            PorcentajeRecargoExpress = 25.0m,
            PorcentajeCoberturaGarantiaManoObra = 100.0m
        };

        /// <summary>Verifica rechazo cuando la hora fin es menor o igual a la hora inicio.</summary>
        [TestMethod]
        public void ValidarAgenda_HoraFinMenorOIgualAInicio_DebeRetornarHorarioInvalido()
        {
            var validador = new ValidadorAgendaService();
            var citas = new List<OrdenServicio>();
            DateTime inicio = new DateTime(2026, 12, 5, 10, 0, 0);

            ResultadoValidacionAgenda res = validador.ValidarIntervalo(inicio, inicio, citas, _configBase);

            Assert.IsFalse(res.EsValido);
            Assert.AreEqual("HORARIO_INVALIDO", res.CodigoMotivo);
        }

        /// <summary>Verifica rechazo cuando el intervalo rebasa el horario de apertura/cierre JSON.</summary>
        [TestMethod]
        public void ValidarAgenda_FueraDeHorarioLaboralJson_DebeRechazar()
        {
            var validador = new ValidadorAgendaService();
            var citas = new List<OrdenServicio>();
            DateTime inicio = new DateTime(2026, 12, 5, 18, 30, 0);
            DateTime fin = new DateTime(2026, 12, 5, 19, 30, 0);

            ResultadoValidacionAgenda res = validador.ValidarIntervalo(inicio, fin, citas, _configBase);

            Assert.IsFalse(res.EsValido);
            Assert.AreEqual("FUERA_DE_JORNADA", res.CodigoMotivo);
        }

        /// <summary>Verifica detección de traslape parcial y cálculo del siguiente bloque libre disponible.</summary>
        [TestMethod]
        public void ValidarAgenda_TraslapeParcial_DebeDetectarConflictoYSugerirSiguienteEspacio()
        {
            var validador = new ValidadorAgendaService();
            var dia = new DateTime(2026, 12, 5);
            var citas = new List<OrdenServicio>
            {
                new OrdenServicio
                {
                    IdOrden = 10,
                    Folio = "ORD-10",
                    FechaHoraInicio = dia.AddHours(9),
                    FechaHoraFin = dia.AddHours(11),
                    Estatus = EstatusOrden.EnProceso,
                    NombreCliente = "Cliente A"
                }
            };

            ResultadoValidacionAgenda res = validador.ValidarIntervalo(dia.AddHours(10), dia.AddHours(12), citas, _configBase);

            Assert.IsFalse(res.EsValido);
            Assert.AreEqual("TRASLAPE", res.CodigoMotivo);
            Assert.IsNotNull(res.HorarioSugeridoInicio);
            Assert.AreEqual(dia.AddHours(11), res.HorarioSugeridoInicio!.Value);
            Assert.AreEqual(dia.AddHours(13), res.HorarioSugeridoFin!.Value);
        }

        /// <summary>Verifica que citas exactamente contiguas (11:00 fin y 11:00 inicio) no se traslapen.</summary>
        [TestMethod]
        public void ValidarAgenda_CitasContiguasExactas_DebePermitirse()
        {
            var validador = new ValidadorAgendaService();
            var dia = new DateTime(2026, 12, 5);
            var citas = new List<OrdenServicio>
            {
                new OrdenServicio
                {
                    IdOrden = 10,
                    Folio = "ORD-10",
                    FechaHoraInicio = dia.AddHours(9),
                    FechaHoraFin = dia.AddHours(11),
                    Estatus = EstatusOrden.Pendiente
                }
            };

            ResultadoValidacionAgenda res = validador.ValidarIntervalo(dia.AddHours(11), dia.AddHours(12), citas, _configBase);

            Assert.IsTrue(res.EsValido);
            Assert.AreEqual("OK", res.CodigoMotivo);
        }

        /// <summary>Verifica que las citas canceladas no bloqueen la disponibilidad de agenda del técnico.</summary>
        [TestMethod]
        public void ValidarAgenda_CitaCanceladaEnMismoHorario_DebePermitirse()
        {
            var validador = new ValidadorAgendaService();
            var dia = new DateTime(2026, 12, 5);
            var citas = new List<OrdenServicio>
            {
                new OrdenServicio
                {
                    IdOrden = 99,
                    Folio = "ORD-99",
                    FechaHoraInicio = dia.AddHours(10),
                    FechaHoraFin = dia.AddHours(12),
                    Estatus = EstatusOrden.Cancelada
                }
            };

            ResultadoValidacionAgenda res = validador.ValidarIntervalo(dia.AddHours(10), dia.AddHours(11), citas, _configBase);

            Assert.IsTrue(res.EsValido);
        }

        /// <summary>Verifica sanitización de símbolos ($), detección de filas corruptas sin abortar y fusión de SKUs duplicados.</summary>
        [TestMethod]
        public void AuditarCsv_ConFilasCorruptasYDuplicados_DebeSanitizarYReconciliarSinDetenerse()
        {
            string tmpCsv = Path.Combine(Path.GetTempPath(), $"test_csv_{Guid.NewGuid():N}.csv");
            try
            {
                string contenido = string.Join(Environment.NewLine, new[]
                {
                    "CodigoSku,Tipo,Nombre,Descripcion,PrecioUnitario,Stock,StockMinimo",
                    "ref-usb8 ,Refaccion,\"Hub USB-C 8 en 1\",\"Adaptador\",$680.00,10,3",
                    "REF-USB8,Refaccion,\"Hub USB-C 8 en 1\",\"Lote adicional\",$700.00,5,3",
                    "BAD-LINE,Refaccion,PrecioTexto,Desc,ABC,4,2",
                    "BAD-COLS,Refaccion,Incompleta",
                    "SRV-NEW,Servicio,\"Formateo Linux\",\"Ubuntu LTS\",500.00,999,5"
                });
                File.WriteAllText(tmpCsv, contenido, Encoding.UTF8);

                var catalogoBd = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                {
                    ["REF-USB8"] = 620.00m
                };

                var servicio = new ServicioCatalogoCsv();
                ResultadoAuditoriaCsv res = servicio.AuditarYSanitizarCsv(tmpCsv, catalogoBd);

                Assert.AreEqual(2, res.ItemsValidos.Count);
                Assert.AreEqual(2, res.ErroresBitacora.Count);
                Assert.AreEqual(1, res.DuplicadosEnCsvDetectados);

                Assert.AreEqual("REF-USB8", res.ItemsValidos[0].CodigoSku);
                Assert.AreEqual(15, res.ItemsValidos[0].Stock);
                Assert.AreEqual(700.00m, res.ItemsValidos[0].PrecioNuevo);
                Assert.AreEqual(AccionReconciliacionCsv.ActualizarExistente, res.ItemsValidos[0].Accion);
                Assert.IsTrue(res.ItemsValidos[0].FusionadoPorDuplicadoCsv);

                Assert.AreEqual("SRV-NEW", res.ItemsValidos[1].CodigoSku);
                Assert.AreEqual(AccionReconciliacionCsv.InsertarNuevo, res.ItemsValidos[1].Accion);
            }
            finally
            {
                if (File.Exists(tmpCsv)) File.Delete(tmpCsv);
            }
        }

        /// <summary>Verifica que los escalones de descuento por volumen correspondan a 0%, 5%, 10% y 15%.</summary>
        [TestMethod]
        public void MotorPolimorfico_DescuentosEscalonadosPorVolumen_DebenCumplirRangos()
        {
            Assert.AreEqual(0.00m, ServicioSoporteBase.ObtenerPorcentajeDescuentoPorVolumen(2));
            Assert.AreEqual(0.05m, ServicioSoporteBase.ObtenerPorcentajeDescuentoPorVolumen(3));
            Assert.AreEqual(0.10m, ServicioSoporteBase.ObtenerPorcentajeDescuentoPorVolumen(6));
            Assert.AreEqual(0.15m, ServicioSoporteBase.ObtenerPorcentajeDescuentoPorVolumen(10));
        }

        /// <summary>Verifica el cálculo polimórfico Estándar con membresía CorporativoVip y descuento de volumen del 10%.</summary>
        [TestMethod]
        public void MotorPolimorfico_ServicioEstandarVipConVolumen_DebeAplicarDescuentosEImpuesto()
        {
            var partidas = new List<DetalleOrden>
            {
                new DetalleOrden { CodigoSku = "SRV-1", TipoItem = TipoItemCatalogo.Servicio, NombreItem = "Mantenimiento", Cantidad = 1, PrecioUnitario = 1000m },
                new DetalleOrden { CodigoSku = "REF-1", TipoItem = TipoItemCatalogo.Refaccion, NombreItem = "RAM", Cantidad = 5, PrecioUnitario = 200m }
            };

            ServicioSoporteBase motor = FabricaServicioSoporte.Crear(TipoServicioOrden.Estandar);
            DesgloseCostoOrden desglose = motor.CalcularCosto(partidas, NivelMembresiaCliente.CorporativoVip, new DateTime(2026, 12, 5, 10, 0, 0), _configBase);

            // MO: 1000 - 10% VIP (100) = 900; Insumos: 1000 - 10% vol (100) = 900; Base = 1800; IVA 16% = 288; Total = 2088
            Assert.AreEqual(1000m, desglose.SubtotalManoObra);
            Assert.AreEqual(1000m, desglose.SubtotalInsumos);
            Assert.AreEqual(100m, desglose.DescuentoEscalonadoInsumos);
            Assert.AreEqual(100m, desglose.DescuentoMembresiaOGarantia);
            Assert.AreEqual(1800m, desglose.BaseGravable);
            Assert.AreEqual(288m, desglose.MontoImpuesto);
            Assert.AreEqual(2088m, desglose.TotalFinal);
        }

        /// <summary>Verifica que UrgenteExpress aplique recargo JSON del 25% más 10% adicional en horario crítico cercano al cierre.</summary>
        [TestMethod]
        public void MotorPolimorfico_ServicioUrgenteExpressEnHorarioCierre_DebeAplicarDobleRecargo()
        {
            var partidas = new List<DetalleOrden>
            {
                new DetalleOrden { CodigoSku = "SRV-1", TipoItem = TipoItemCatalogo.Servicio, NombreItem = "Reparación", Cantidad = 1, PrecioUnitario = 1000m }
            };

            ServicioSoporteBase motor = FabricaServicioSoporte.Crear(TipoServicioOrden.UrgenteExpress);
            // 18:00 está dentro de las últimas 2 horas antes del cierre (19:00)
            DesgloseCostoOrden desglose = motor.CalcularCosto(partidas, NivelMembresiaCliente.General, new DateTime(2026, 12, 5, 18, 0, 0), _configBase);

            // Recargo: 25% (250) + 10% cierre (100) = 350; Base = 1350; IVA 16% = 216; Total = 1566
            Assert.AreEqual(350m, desglose.RecargoPolimorfico);
            Assert.AreEqual(1350m, desglose.BaseGravable);
            Assert.AreEqual(1566m, desglose.TotalFinal);
        }

        /// <summary>Verifica que ServicioConGarantia cubra 100% la mano de obra y otorgue 20% en refacciones.</summary>
        [TestMethod]
        public void MotorPolimorfico_ServicioConGarantia_DebeCubrirManoObraYDescontarRefacciones()
        {
            var partidas = new List<DetalleOrden>
            {
                new DetalleOrden { CodigoSku = "SRV-1", TipoItem = TipoItemCatalogo.Servicio, NombreItem = "Revisión", Cantidad = 1, PrecioUnitario = 500m },
                new DetalleOrden { CodigoSku = "REF-1", TipoItem = TipoItemCatalogo.Refaccion, NombreItem = "Ventilador", Cantidad = 1, PrecioUnitario = 1000m }
            };

            ServicioSoporteBase motor = FabricaServicioSoporte.Crear(TipoServicioOrden.ConGarantia);
            DesgloseCostoOrden desglose = motor.CalcularCosto(partidas, NivelMembresiaCliente.General, new DateTime(2026, 12, 5, 11, 0, 0), _configBase);

            // MO cubierta -500; Insumos 1000 - 20% (200) = 800; Base = 800; IVA 16% = 128; Total = 928
            Assert.AreEqual(-500m, desglose.RecargoPolimorfico);
            Assert.AreEqual(200m, desglose.DescuentoMembresiaOGarantia);
            Assert.AreEqual(800m, desglose.BaseGravable);
            Assert.AreEqual(928m, desglose.TotalFinal);
        }
    }
}
