// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Clase base abstracta para el motor polimórfico de cálculo de costos y descuentos escalonados.
    /// </summary>
    public abstract class ServicioSoporteBase
    {
        /// <summary>Modalidad de servicio representada por la subclase concreta.</summary>
        public abstract TipoServicioOrden Modalidad { get; }

        /// <summary>
        /// Calcula el desglose financiero completo combinando las reglas de cada subclase
        /// con los parámetros operativos provenientes de appsettings.json.
        /// </summary>
        /// <param name="partidas">Lista de servicios e insumos incluidos en la orden.</param>
        /// <param name="membresia">Nivel de membresía del cliente.</param>
        /// <param name="fechaHoraInicio">Fecha y hora de inicio programada.</param>
        /// <param name="config">Parámetros dinámicos cargados desde JSON.</param>
        /// <returns>Desglose financiero inmutable listo para persistir o mostrar en UI.</returns>
        public DesgloseCostoOrden CalcularCosto(
            IReadOnlyList<DetalleOrden> partidas,
            NivelMembresiaCliente membresia,
            DateTime fechaHoraInicio,
            ConfiguracionNegocio config)
        {
            if (partidas == null) throw new ArgumentNullException(nameof(partidas));
            if (config == null) throw new ArgumentNullException(nameof(config));

            decimal subManoObra = 0m;
            decimal subInsumos = 0m;
            int cantidadTotalInsumos = 0;

            foreach (DetalleOrden linea in partidas)
            {
                if (linea.TipoItem == TipoItemCatalogo.Servicio)
                {
                    subManoObra += linea.SubtotalLinea;
                }
                else
                {
                    subInsumos += linea.SubtotalLinea;
                    cantidadTotalInsumos += linea.Cantidad;
                }
            }

            // Descuento escalonado por volumen de refacciones/insumos
            decimal tasaVolumen = ObtenerPorcentajeDescuentoPorVolumen(cantidadTotalInsumos);
            decimal descEscalonadoInsumos = Math.Round(subInsumos * tasaVolumen, 2);

            // Descuento por nivel de membresía del cliente sobre mano de obra
            decimal tasaMembresia = membresia switch
            {
                NivelMembresiaCliente.CorporativoVip => 0.10m,
                NivelMembresiaCliente.Frecuente => 0.05m,
                _ => 0.00m
            };

            var detalleRegla = new StringBuilder();
            decimal ajustePolimorfico = CalcularAjusteEspecifico(
                subManoObra,
                subInsumos,
                fechaHoraInicio,
                config,
                out decimal descMembresiaOGarantia,
                tasaMembresia,
                detalleRegla);

            if (tasaVolumen > 0m)
            {
                detalleRegla.Append($" | Desc. volumen insumos ({cantidadTotalInsumos} u. -> {tasaVolumen * 100:N0}%): -${descEscalonadoInsumos:N2}");
            }

            decimal totalDescuentos = descEscalonadoInsumos + descMembresiaOGarantia;
            decimal baseGravable = Math.Max(0m, subManoObra + subInsumos + ajustePolimorfico - totalDescuentos);
            decimal montoImpuesto = Math.Round(baseGravable * (config.TasaImpuestoPorcentaje / 100m), 2);
            decimal totalFinal = baseGravable + montoImpuesto;

            return new DesgloseCostoOrden(
                Math.Round(subManoObra, 2),
                Math.Round(subInsumos, 2),
                Math.Round(ajustePolimorfico, 2),
                descEscalonadoInsumos,
                Math.Round(descMembresiaOGarantia, 2),
                Math.Round(baseGravable, 2),
                montoImpuesto,
                Math.Round(totalFinal, 2),
                detalleRegla.ToString().Trim());
        }

        /// <summary>
        /// Determina el porcentaje de descuento escalonado según la cantidad total de insumos.
        /// </summary>
        /// <param name="totalUnidadesInsumos">Total de piezas físicas en la orden.</param>
        /// <returns>Factor decimal entre 0.00 y 0.15.</returns>
        public static decimal ObtenerPorcentajeDescuentoPorVolumen(int totalUnidadesInsumos)
        {
            if (totalUnidadesInsumos >= 10) return 0.15m;
            if (totalUnidadesInsumos >= 5) return 0.10m;
            if (totalUnidadesInsumos >= 3) return 0.05m;
            return 0.00m;
        }

        /// <summary>
        /// Método polimórfico implementado por cada tipo de servicio para calcular su recargo o cobertura.
        /// </summary>
        protected abstract decimal CalcularAjusteEspecifico(
            decimal subtotalManoObra,
            decimal subtotalInsumos,
            DateTime fechaHoraInicio,
            ConfiguracionNegocio config,
            out decimal descuentoAdicional,
            decimal tasaMembresia,
            StringBuilder detalleRegla);
    }

    /// <summary>
    /// Implementación estándar sin recargos adicionales y con descuento de membresía completo.
    /// </summary>
    public sealed class ServicioEstandar : ServicioSoporteBase
    {
        /// <inheritdoc />
        public override TipoServicioOrden Modalidad => TipoServicioOrden.Estandar;

        /// <inheritdoc />
        protected override decimal CalcularAjusteEspecifico(
            decimal subtotalManoObra,
            decimal subtotalInsumos,
            DateTime fechaHoraInicio,
            ConfiguracionNegocio config,
            out decimal descuentoAdicional,
            decimal tasaMembresia,
            StringBuilder detalleRegla)
        {
            descuentoAdicional = Math.Round(subtotalManoObra * tasaMembresia, 2);
            detalleRegla.Append($"Tarifa Estándar | Membresía ({tasaMembresia * 100:N0}% M.O.): -${descuentoAdicional:N2}");
            return 0m;
        }
    }

    /// <summary>
    /// Implementación para atención urgente con recargo dinámico desde JSON y recargo por horario próximo al cierre.
    /// </summary>
    public sealed class ServicioUrgenteExpress : ServicioSoporteBase
    {
        /// <inheritdoc />
        public override TipoServicioOrden Modalidad => TipoServicioOrden.UrgenteExpress;

        /// <inheritdoc />
        protected override decimal CalcularAjusteEspecifico(
            decimal subtotalManoObra,
            decimal subtotalInsumos,
            DateTime fechaHoraInicio,
            ConfiguracionNegocio config,
            out decimal descuentoAdicional,
            decimal tasaMembresia,
            StringBuilder detalleRegla)
        {
            decimal recargoExpress = Math.Round(subtotalManoObra * (config.PorcentajeRecargoExpress / 100m), 2);
            decimal recargoHorarioCierre = 0m;

            if (TimeSpan.TryParse(config.HoraCierre, out TimeSpan horaCierre))
            {
                TimeSpan inicioVentanaCritica = horaCierre.Subtract(TimeSpan.FromHours(2));
                if (fechaHoraInicio.TimeOfDay >= inicioVentanaCritica && fechaHoraInicio.TimeOfDay <= horaCierre)
                {
                    recargoHorarioCierre = Math.Round(subtotalManoObra * 0.10m, 2);
                }
            }

            descuentoAdicional = Math.Round(subtotalManoObra * tasaMembresia, 2);
            detalleRegla.Append($"Express (+{config.PorcentajeRecargoExpress:N0}% M.O. = +${recargoExpress:N2})");
            if (recargoHorarioCierre > 0m)
            {
                detalleRegla.Append($" + Horario Crítico Cierre (+10% = +${recargoHorarioCierre:N2})");
            }
            if (descuentoAdicional > 0m)
            {
                detalleRegla.Append($" | Membresía: -${descuentoAdicional:N2}");
            }

            return recargoExpress + recargoHorarioCierre;
        }
    }

    /// <summary>
    /// Implementación para órdenes ingresadas bajo póliza de garantía del centro de soporte.
    /// </summary>
    public sealed class ServicioConGarantia : ServicioSoporteBase
    {
        /// <inheritdoc />
        public override TipoServicioOrden Modalidad => TipoServicioOrden.ConGarantia;

        /// <inheritdoc />
        protected override decimal CalcularAjusteEspecifico(
            decimal subtotalManoObra,
            decimal subtotalInsumos,
            DateTime fechaHoraInicio,
            ConfiguracionNegocio config,
            out decimal descuentoAdicional,
            decimal tasaMembresia,
            StringBuilder detalleRegla)
        {
            decimal coberturaManoObra = Math.Round(subtotalManoObra * (config.PorcentajeCoberturaGarantiaManoObra / 100m), 2);
            decimal descPreferencialRefacciones = Math.Round(subtotalInsumos * 0.20m, 2);

            descuentoAdicional = descPreferencialRefacciones;
            detalleRegla.Append($"Póliza de Garantía ({config.PorcentajeCoberturaGarantiaManoObra:N0}% M.O. cubierta: -${coberturaManoObra:N2})");
            if (descPreferencialRefacciones > 0m)
            {
                detalleRegla.Append($" | Apoyo 20% refacciones: -${descPreferencialRefacciones:N2}");
            }

            return -coberturaManoObra;
        }
    }

    /// <summary>
    /// Fábrica estática que instancia el motor polimórfico correspondiente a cada tipo de servicio.
    /// </summary>
    public static class FabricaServicioSoporte
    {
        /// <summary>
        /// Obtiene la instancia concreta de <see cref="ServicioSoporteBase"/>.
        /// </summary>
        /// <param name="tipoServicio">Tipo de servicio elegido para la orden.</param>
        /// <returns>Estrategia polimórfica de cálculo.</returns>
        public static ServicioSoporteBase Crear(TipoServicioOrden tipoServicio)
        {
            return tipoServicio switch
            {
                TipoServicioOrden.UrgenteExpress => new ServicioUrgenteExpress(),
                TipoServicioOrden.ConGarantia => new ServicioConGarantia(),
                _ => new ServicioEstandar()
            };
        }
    }
}
