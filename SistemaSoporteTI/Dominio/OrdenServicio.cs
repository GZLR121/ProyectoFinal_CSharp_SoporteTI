// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Representa una partida individual (servicio o refacción) aplicada dentro de una orden.
    /// </summary>
    public class DetalleOrden
    {
        private int _idDetalle;
        private int _idOrden;
        private int _idItem;
        private string _codigoSku = string.Empty;
        private TipoItemCatalogo _tipoItem;
        private string _nombreItem = string.Empty;
        private int _cantidad = 1;
        private decimal _precioUnitario;

        /// <summary>Identificador único de la partida.</summary>
        public int IdDetalle { get => _idDetalle; set => _idDetalle = value; }

        /// <summary>Llave foránea hacia la orden padre.</summary>
        public int IdOrden { get => _idOrden; set => _idOrden = value; }

        /// <summary>Llave foránea al catálogo de insumos y servicios.</summary>
        public int IdItem { get => _idItem; set => _idItem = value; }

        /// <summary>Código SKU al momento de registrar la orden.</summary>
        public string CodigoSku { get => _codigoSku; set => _codigoSku = value ?? string.Empty; }

        /// <summary>Clasificación de la partida (Servicio o Refaccion).</summary>
        public TipoItemCatalogo TipoItem { get => _tipoItem; set => _tipoItem = value; }

        /// <summary>Nombre descriptivo del concepto aplicado.</summary>
        public string NombreItem { get => _nombreItem; set => _nombreItem = value ?? string.Empty; }

        /// <summary>Cantidad de unidades o intervenciones aplicadas.</summary>
        public int Cantidad { get => _cantidad; set => _cantidad = value > 0 ? value : 1; }

        /// <summary>Precio unitario congelado en la orden.</summary>
        public decimal PrecioUnitario { get => _precioUnitario; set => _precioUnitario = value; }

        /// <summary>Importe bruto calculado de la partida.</summary>
        public decimal SubtotalLinea => _cantidad * _precioUnitario;
    }

    /// <summary>
    /// Modela una orden de servicio y cita técnica agendada en el centro de soporte TI.
    /// </summary>
    public class OrdenServicio
    {
        private int _idOrden;
        private string _folio = string.Empty;
        private int _idCliente;
        private int _idEquipo;
        private int _idTecnico;
        private TipoServicioOrden _tipoServicio;
        private DateTime _fechaHoraInicio;
        private DateTime _fechaHoraFin;
        private string _diagnostico = string.Empty;
        private EstatusOrden _estatus = EstatusOrden.Pendiente;
        private decimal _subtotalManoObra;
        private decimal _subtotalInsumos;
        private decimal _ajustePolimorfico;
        private decimal _descuentoAplicado;
        private decimal _impuesto;
        private decimal _total;
        private string _nombreCliente = string.Empty;
        private string _equipoResumen = string.Empty;
        private string _nombreTecnico = string.Empty;
        private List<DetalleOrden> _detalles = new List<DetalleOrden>();

        /// <summary>Identificador único de la orden en SQL Server.</summary>
        public int IdOrden { get => _idOrden; set => _idOrden = value; }

        /// <summary>Folio comercial único de la orden (ej. ORD-2026-0001).</summary>
        public string Folio { get => _folio; set => _folio = value ?? string.Empty; }

        /// <summary>Identificador del cliente propietario.</summary>
        public int IdCliente { get => _idCliente; set => _idCliente = value; }

        /// <summary>Identificador del equipo intervenido.</summary>
        public int IdEquipo { get => _idEquipo; set => _idEquipo = value; }

        /// <summary>Identificador del técnico responsable.</summary>
        public int IdTecnico { get => _idTecnico; set => _idTecnico = value; }

        /// <summary>Modalidad de atención que selecciona la estrategia polimórfica de cálculo.</summary>
        public TipoServicioOrden TipoServicio { get => _tipoServicio; set => _tipoServicio = value; }

        /// <summary>Fecha y hora exacta de inicio reservada en agenda.</summary>
        public DateTime FechaHoraInicio { get => _fechaHoraInicio; set => _fechaHoraInicio = value; }

        /// <summary>Fecha y hora exacta de finalización reservada en agenda.</summary>
        public DateTime FechaHoraFin { get => _fechaHoraFin; set => _fechaHoraFin = value; }

        /// <summary>Descripción del problema reportado y diagnóstico inicial.</summary>
        public string Diagnostico { get => _diagnostico; set => _diagnostico = value ?? string.Empty; }

        /// <summary>Estatus operativo actual de la orden.</summary>
        public EstatusOrden Estatus { get => _estatus; set => _estatus = value; }

        /// <summary>Total bruto de partidas de mano de obra.</summary>
        public decimal SubtotalManoObra { get => _subtotalManoObra; set => _subtotalManoObra = value; }

        /// <summary>Total bruto de refacciones aplicadas.</summary>
        public decimal SubtotalInsumos { get => _subtotalInsumos; set => _subtotalInsumos = value; }

        /// <summary>Recargo o cobertura polimórfica según la modalidad del servicio.</summary>
        public decimal AjustePolimorfico { get => _ajustePolimorfico; set => _ajustePolimorfico = value; }

        /// <summary>Suma de descuentos escalonados y por membresía aplicados.</summary>
        public decimal DescuentoAplicado { get => _descuentoAplicado; set => _descuentoAplicado = value; }

        /// <summary>Impuesto vigente aplicado sobre la base gravable.</summary>
        public decimal Impuesto { get => _impuesto; set => _impuesto = value; }

        /// <summary>Importe total final de la orden.</summary>
        public decimal Total { get => _total; set => _total = value; }

        /// <summary>Nombre del cliente (para despliegue tabular).</summary>
        public string NombreCliente { get => _nombreCliente; set => _nombreCliente = value ?? string.Empty; }

        /// <summary>Descripción corta del equipo atendido.</summary>
        public string EquipoResumen { get => _equipoResumen; set => _equipoResumen = value ?? string.Empty; }

        /// <summary>Nombre del técnico asignado.</summary>
        public string NombreTecnico { get => _nombreTecnico; set => _nombreTecnico = value ?? string.Empty; }

        /// <summary>Colección de partidas de servicio y refacciones asociadas.</summary>
        public List<DetalleOrden> Detalles { get => _detalles; set => _detalles = value ?? new List<DetalleOrden>(); }
    }
}
