// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Servicios
{
    /// <summary>
    /// Servicio que implementa el Algoritmo de Validación de No-Solapamiento de Agenda Técnica.
    /// </summary>
    public class ValidadorAgendaService
    {
        /// <summary>
        /// Evalúa si un intervalo solicitado para un técnico es válido respecto al horario comercial
        /// configurado en JSON y no presenta traslape con las citas existentes en ese día.
        /// </summary>
        /// <param name="nuevoInicio">Fecha y hora de inicio solicitada.</param>
        /// <param name="nuevoFin">Fecha y hora de finalización solicitada.</param>
        /// <param name="citasExistentesDia">Citas activas ya agendadas para ese técnico en esa fecha.</param>
        /// <param name="config">Parámetros del negocio con horario de apertura y cierre.</param>
        /// <param name="fechaReferenciaMinima">Fecha mínima permitida opcional (por ejemplo, la fecha actual) para rechazar fechas pasadas.</param>
        /// <returns>Resultado estructurado indicando validez y sugerencia automática de horario libre.</returns>
        public ResultadoValidacionAgenda ValidarIntervalo(
            DateTime nuevoInicio,
            DateTime nuevoFin,
            IReadOnlyList<OrdenServicio> citasExistentesDia,
            ConfiguracionNegocio config,
            DateTime? fechaReferenciaMinima = null)
        {
            if (citasExistentesDia == null) throw new ArgumentNullException(nameof(citasExistentesDia));
            if (config == null) throw new ArgumentNullException(nameof(config));

            if (fechaReferenciaMinima.HasValue && nuevoInicio.Date < fechaReferenciaMinima.Value.Date)
            {
                return new ResultadoValidacionAgenda(
                    false,
                    "FECHA_PASADA",
                    $"No se pueden agendar citas en fechas anteriores a {fechaReferenciaMinima.Value:dd/MM/yyyy}.",
                    null,
                    null);
            }

            if (nuevoFin <= nuevoInicio)
            {
                return new ResultadoValidacionAgenda(
                    false,
                    "HORARIO_INVALIDO",
                    "La hora de finalización debe ser estrictamente posterior a la hora de inicio.",
                    null,
                    null);
            }

            if (nuevoInicio.Date != nuevoFin.Date)
            {
                return new ResultadoValidacionAgenda(
                    false,
                    "FUERA_DE_JORNADA",
                    "La cita técnica debe iniciar y concluir dentro de la misma jornada operativa.",
                    null,
                    null);
            }

            if (!TimeSpan.TryParse(config.HoraApertura, out TimeSpan apertura))
                apertura = new TimeSpan(8, 0, 0);
            if (!TimeSpan.TryParse(config.HoraCierre, out TimeSpan cierre))
                cierre = new TimeSpan(19, 0, 0);

            if (nuevoInicio.TimeOfDay < apertura || nuevoFin.TimeOfDay > cierre)
            {
                return new ResultadoValidacionAgenda(
                    false,
                    "FUERA_DE_JORNADA",
                    $"El horario solicitado ({nuevoInicio:HH:mm} - {nuevoFin:HH:mm}) está fuera del horario de atención ({apertura:hh\\:mm} - {cierre:hh\\:mm}).",
                    null,
                    null);
            }

            // Algoritmo de detección matemática de traslape entre intervalos semiabiertos [Inicio, Fin)
            foreach (OrdenServicio cita in citasExistentesDia)
            {
                if (cita.Estatus == EstatusOrden.Cancelada) continue;

                bool hayTraslape = (nuevoInicio < cita.FechaHoraFin) && (cita.FechaHoraInicio < nuevoFin);
                if (hayTraslape)
                {
                    TimeSpan duracion = nuevoFin - nuevoInicio;
                    (DateTime? sugInicio, DateTime? sugFin) = BuscarProximoHuecoLibre(
                        nuevoInicio.Date,
                        duracion,
                        citasExistentesDia,
                        apertura,
                        cierre);

                    string textoSugerencia = sugInicio.HasValue
                        ? $" Siguiente espacio disponible hoy: {sugInicio.Value:HH:mm} a {sugFin!.Value:HH:mm}."
                        : " No hay espacios libres suficientes en la jornada de hoy.";

                    return new ResultadoValidacionAgenda(
                        false,
                        "TRASLAPE",
                        $"Conflicto con la orden {cita.Folio} ({cita.FechaHoraInicio:HH:mm} - {cita.FechaHoraFin:HH:mm} - {cita.NombreCliente}).{textoSugerencia}",
                        sugInicio,
                        sugFin);
                }
            }

            return new ResultadoValidacionAgenda(
                true,
                "OK",
                $"Horario disponible ({nuevoInicio:HH:mm} - {nuevoFin:HH:mm}).",
                nuevoInicio,
                nuevoFin);
        }

        /// <summary>
        /// Recorre cronológicamente las citas ordenadas del día para localizar el primer hueco libre
        /// donde quepa la duración solicitada sin rebasar la hora de cierre.
        /// </summary>
        private static (DateTime? inicio, DateTime? fin) BuscarProximoHuecoLibre(
            DateTime fecha,
            TimeSpan duracion,
            IReadOnlyList<OrdenServicio> citasExistentes,
            TimeSpan apertura,
            TimeSpan cierre)
        {
            var activas = new List<OrdenServicio>();
            foreach (OrdenServicio cita in citasExistentes)
            {
                if (cita.Estatus != EstatusOrden.Cancelada) activas.Add(cita);
            }
            activas.Sort((a, b) => a.FechaHoraInicio.CompareTo(b.FechaHoraInicio));

            DateTime cursor = fecha.Date.Add(apertura);
            DateTime limiteCierre = fecha.Date.Add(cierre);

            foreach (OrdenServicio cita in activas)
            {
                if (cursor.Add(duracion) <= cita.FechaHoraInicio)
                {
                    return (cursor, cursor.Add(duracion));
                }
                if (cita.FechaHoraFin > cursor)
                {
                    cursor = cita.FechaHoraFin;
                }
            }

            if (cursor.Add(duracion) <= limiteCierre)
            {
                return (cursor, cursor.Add(duracion));
            }

            return (null, null);
        }
    }
}
