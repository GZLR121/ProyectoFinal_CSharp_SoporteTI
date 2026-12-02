// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Modela un activo o equipo de cómputo perteneciente a un cliente.
    /// </summary>
    public class EquipoComputo
    {
        private int _idEquipo;
        private int _idCliente;
        private string _nombreCliente = string.Empty;
        private string _tipoEquipo = string.Empty;
        private string _marca = string.Empty;
        private string _modelo = string.Empty;
        private string _numeroSerie = string.Empty;
        private string _especificaciones = string.Empty;
        private bool _activo = true;

        /// <summary>Identificador único del equipo en SQL Server.</summary>
        public int IdEquipo { get => _idEquipo; set => _idEquipo = value; }

        /// <summary>Llave foránea al propietario en la tabla Clientes.</summary>
        public int IdCliente { get => _idCliente; set => _idCliente = value; }

        /// <summary>Nombre descriptivo del propietario (obtenido por JOIN).</summary>
        public string NombreCliente { get => _nombreCliente; set => _nombreCliente = value ?? string.Empty; }

        /// <summary>Clasificación física (Laptop, Desktop, Servidor, Workstation, Impresora).</summary>
        public string TipoEquipo { get => _tipoEquipo; set => _tipoEquipo = value ?? string.Empty; }

        /// <summary>Fabricante del equipo.</summary>
        public string Marca { get => _marca; set => _marca = value ?? string.Empty; }

        /// <summary>Modelo comercial específico.</summary>
        public string Modelo { get => _modelo; set => _modelo = value ?? string.Empty; }

        /// <summary>Número de serie o service tag único del equipo.</summary>
        public string NumeroSerie { get => _numeroSerie; set => _numeroSerie = (value ?? string.Empty).Trim().ToUpperInvariant(); }

        /// <summary>Resumen técnico de procesador, RAM y almacenamiento.</summary>
        public string Especificaciones { get => _especificaciones; set => _especificaciones = value ?? string.Empty; }

        /// <summary>Indica si el activo se encuentra vigente para atención.</summary>
        public bool Activo { get => _activo; set => _activo = value; }

        /// <summary>Devuelve el resumen corto para combos de selección.</summary>
        /// <returns>Tipo, marca, modelo y serie del equipo.</returns>
        public override string ToString() => $"{_tipoEquipo} {_marca} {_modelo} (S/N: {_numeroSerie})";
    }
}
