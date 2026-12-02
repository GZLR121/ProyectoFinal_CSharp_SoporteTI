// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Modela los parámetros operativos del negocio almacenados en appsettings.json.
    /// </summary>
    public class ConfiguracionNegocio
    {
        private string _nombreComercial = "TechCore TI - Centro de Soporte Técnico Especializado";
        private decimal _tasaImpuestoPorcentaje = 16.0m;
        private string _horaApertura = "08:00";
        private string _horaCierre = "19:00";
        private string _moneda = "MXN";
        private string _idiomaPorDefecto = "Español";
        private decimal _porcentajeRecargoExpress = 25.0m;
        private decimal _porcentajeCoberturaGarantiaManoObra = 100.0m;
        private string _cadenaConexionSql = "Server=(localdb)\\MSSQLLocalDB;Database=SoporteTIDB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>Nombre comercial mostrado en encabezados y reportes exportados.</summary>
        public string NombreComercial { get => _nombreComercial; set => _nombreComercial = value ?? string.Empty; }

        /// <summary>Tasa de impuesto vigente expresada en porcentaje (ej. 16.0).</summary>
        public decimal TasaImpuestoPorcentaje { get => _tasaImpuestoPorcentaje; set => _tasaImpuestoPorcentaje = value; }

        /// <summary>Hora de apertura en formato 24 horas HH:mm.</summary>
        public string HoraApertura { get => _horaApertura; set => _horaApertura = value ?? "08:00"; }

        /// <summary>Hora de cierre en formato 24 horas HH:mm.</summary>
        public string HoraCierre { get => _horaCierre; set => _horaCierre = value ?? "19:00"; }

        /// <summary>Código de moneda utilizado en cálculos y exportaciones (MXN, USD).</summary>
        public string Moneda { get => _moneda; set => _moneda = value ?? "MXN"; }

        /// <summary>Idioma inicial aplicado al arrancar la aplicación.</summary>
        public string IdiomaPorDefecto { get => _idiomaPorDefecto; set => _idiomaPorDefecto = value ?? "Español"; }

        /// <summary>Porcentaje adicional sobre mano de obra aplicado a servicios urgentes.</summary>
        public decimal PorcentajeRecargoExpress { get => _porcentajeRecargoExpress; set => _porcentajeRecargoExpress = value; }

        /// <summary>Porcentaje de cobertura en mano de obra cuando la orden ingresa por garantía.</summary>
        public decimal PorcentajeCoberturaGarantiaManoObra { get => _porcentajeCoberturaGarantiaManoObra; set => _porcentajeCoberturaGarantiaManoObra = value; }

        /// <summary>Cadena de conexión ADO.NET hacia Microsoft SQL Server / LocalDB.</summary>
        public string CadenaConexionSql { get => _cadenaConexionSql; set => _cadenaConexionSql = value ?? string.Empty; }
    }
}
