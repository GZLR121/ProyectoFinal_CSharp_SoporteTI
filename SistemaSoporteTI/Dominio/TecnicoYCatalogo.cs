// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Representa a un técnico o especialista certificado del centro de soporte TI.
    /// </summary>
    public class TecnicoEspecialista
    {
        private int _idTecnico;
        private string _nombreCompleto = string.Empty;
        private string _especialidad = string.Empty;
        private string _correo = string.Empty;
        private bool _activo = true;

        /// <summary>Identificador único del técnico.</summary>
        public int IdTecnico { get => _idTecnico; set => _idTecnico = value; }

        /// <summary>Nombre completo y título profesional del técnico.</summary>
        public string NombreCompleto { get => _nombreCompleto; set => _nombreCompleto = value ?? string.Empty; }

        /// <summary>Área de especialidad técnica asignada.</summary>
        public string Especialidad { get => _especialidad; set => _especialidad = value ?? string.Empty; }

        /// <summary>Correo corporativo del especialista.</summary>
        public string Correo { get => _correo; set => _correo = value ?? string.Empty; }

        /// <summary>Indica si el técnico está disponible para recibir asignaciones.</summary>
        public bool Activo { get => _activo; set => _activo = value; }

        /// <summary>Devuelve el nombre completo para controles visuales.</summary>
        /// <returns>Nombre y especialidad del especialista.</returns>
        public override string ToString() => $"{_nombreCompleto} - {_especialidad}";
    }

    /// <summary>
    /// Modela un servicio técnico o refacción física del catálogo en SQL Server.
    /// </summary>
    public class ItemCatalogo
    {
        private int _idItem;
        private string _codigoSku = string.Empty;
        private TipoItemCatalogo _tipo;
        private string _nombre = string.Empty;
        private string _descripcion = string.Empty;
        private decimal _precioUnitario;
        private int _stock;
        private int _stockMinimo = 3;
        private bool _activo = true;

        /// <summary>Identificador único en base de datos.</summary>
        public int IdItem { get => _idItem; set => _idItem = value; }

        /// <summary>Código SKU único normalizado en mayúsculas.</summary>
        public string CodigoSku { get => _codigoSku; set => _codigoSku = (value ?? string.Empty).Trim().ToUpperInvariant(); }

        /// <summary>Clasificación como Servicio o Refacción.</summary>
        public TipoItemCatalogo Tipo { get => _tipo; set => _tipo = value; }

        /// <summary>Nombre comercial del servicio o refacción.</summary>
        public string Nombre { get => _nombre; set => _nombre = value ?? string.Empty; }

        /// <summary>Descripción detallada del alcance o especificaciones.</summary>
        public string Descripcion { get => _descripcion; set => _descripcion = value ?? string.Empty; }

        /// <summary>Precio unitario vigente en moneda configurada.</summary>
        public decimal PrecioUnitario { get => _precioUnitario; set => _precioUnitario = value; }

        /// <summary>Unidades disponibles en almacén.</summary>
        public int Stock { get => _stock; set => _stock = value; }

        /// <summary>Existencia mínima sugerida antes de alerta.</summary>
        public int StockMinimo { get => _stockMinimo; set => _stockMinimo = value; }

        /// <summary>Indica si el concepto está habilitado para cotización.</summary>
        public bool Activo { get => _activo; set => _activo = value; }

        /// <summary>Representación legible para selección de partidas en órdenes.</summary>
        /// <returns>SKU, nombre y precio formateado.</returns>
        public override string ToString() => $"[{_codigoSku}] {_nombre} (${_precioUnitario:N2})";
    }
}
