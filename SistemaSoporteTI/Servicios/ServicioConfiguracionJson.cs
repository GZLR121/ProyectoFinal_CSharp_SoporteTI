// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Servicios
{
    /// <summary>
    /// Servicio desacoplado encargado de leer, validar y persistir la configuración operativa en <c>appsettings.json</c>.
    /// </summary>
    public class ServicioConfiguracionJson
    {
        private readonly string _rutaArchivo;
        private readonly JsonSerializerOptions _opcionesJson = new JsonSerializerOptions { WriteIndented = true };

        /// <summary>Se dispara cuando el administrador guarda nuevos parámetros operativos en JSON.</summary>
        public event EventHandler<ConfiguracionNegocio>? ConfiguracionActualizada;

        /// <summary>Indica si el archivo JSON ya existía físicamente al arrancar la aplicación.</summary>
        public bool ExistiaArchivoAlIniciar { get; private set; }

        /// <summary>
        /// Inicializa el servicio apuntando a la ruta de <c>appsettings.json</c>.
        /// </summary>
        /// <param name="rutaArchivo">Ruta física del archivo de configuración.</param>
        public ServicioConfiguracionJson(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo ?? throw new ArgumentNullException(nameof(rutaArchivo));
        }

        /// <summary>
        /// Lee la configuración desde JSON; si no existe, genera una configuración predeterminada válida.
        /// </summary>
        /// <returns>Instancia tipada de <see cref="ConfiguracionNegocio"/>.</returns>
        public ConfiguracionNegocio Cargar()
        {
            ExistiaArchivoAlIniciar = File.Exists(_rutaArchivo);
            if (!ExistiaArchivoAlIniciar)
            {
                var porDefecto = new ConfiguracionNegocio();
                Guardar(porDefecto);
                return porDefecto;
            }

            string contenido = File.ReadAllText(_rutaArchivo, Encoding.UTF8);
            ConfiguracionNegocio? config = JsonSerializer.Deserialize<ConfiguracionNegocio>(contenido);
            return config ?? new ConfiguracionNegocio();
        }

        /// <summary>
        /// Valida y persiste la configuración operativa en el archivo JSON, notificando a los suscriptores.
        /// </summary>
        /// <param name="configuracion">Parámetros actualizados del negocio.</param>
        public void Guardar(ConfiguracionNegocio configuracion)
        {
            if (configuracion == null) throw new ArgumentNullException(nameof(configuracion));
            if (string.IsNullOrWhiteSpace(configuracion.NombreComercial))
                throw new ArgumentException("El nombre comercial no puede estar vacío.");
            if (configuracion.TasaImpuestoPorcentaje < 0m || configuracion.TasaImpuestoPorcentaje > 50m)
                throw new ArgumentException("La tasa de impuesto debe encontrarse entre 0% y 50%.");
            if (!TimeSpan.TryParse(configuracion.HoraApertura, out TimeSpan apertura) ||
                !TimeSpan.TryParse(configuracion.HoraCierre, out TimeSpan cierre) ||
                cierre <= apertura)
            {
                throw new ArgumentException("El horario laboral es inválido: la hora de cierre debe ser posterior a la de apertura.");
            }

            string? directorio = Path.GetDirectoryName(_rutaArchivo);
            if (!string.IsNullOrWhiteSpace(directorio) && !Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }

            string json = JsonSerializer.Serialize(configuracion, _opcionesJson);
            File.WriteAllText(_rutaArchivo, json, new UTF8Encoding(false));
            ConfiguracionActualizada?.Invoke(this, configuracion);
        }
    }
}
