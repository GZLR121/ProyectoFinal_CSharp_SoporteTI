// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using SistemaSoporteTI.Dominio;

namespace SistemaSoporteTI.Servicios
{
    /// <summary>
    /// Servicio de internacionalización dinámica que carga diccionarios JSON y notifica cambios en caliente.
    /// </summary>
    public class GestorIdiomaService
    {
        private readonly string _rutaEtiquetasJson;
        private List<EtiquetasIdioma> _idiomasDisponibles = new List<EtiquetasIdioma>();
        private EtiquetasIdioma _etiquetasActuales = new EtiquetasIdioma();

        /// <summary>Evento publicado cuando el usuario cambia el idioma en tiempo de ejecución.</summary>
        public event EventHandler<EtiquetasIdioma>? IdiomaCambiado;

        /// <summary>Lista de paquetes de idioma cargados desde <c>Recursos\etiquetas.json</c>.</summary>
        public IReadOnlyList<EtiquetasIdioma> IdiomasDisponibles => _idiomasDisponibles;

        /// <summary>Diccionario de etiquetas correspondiente al idioma activo.</summary>
        public EtiquetasIdioma EtiquetasActuales => _etiquetasActuales;

        /// <summary>
        /// Inicializa el gestor de idiomas apuntando al archivo JSON de recursos.
        /// </summary>
        /// <param name="rutaEtiquetasJson">Ruta física hacia <c>Recursos\etiquetas.json</c>.</param>
        public GestorIdiomaService(string rutaEtiquetasJson)
        {
            _rutaEtiquetasJson = rutaEtiquetasJson ?? throw new ArgumentNullException(nameof(rutaEtiquetasJson));
        }

        /// <summary>
        /// Deserializa la lista de idiomas disponibles y selecciona el idioma inicial configurado.
        /// </summary>
        /// <param name="idiomaPorDefecto">Nombre del idioma configurado en <c>appsettings.json</c>.</param>
        public void CargarDesdeArchivo(string idiomaPorDefecto = "Español")
        {
            if (!File.Exists(_rutaEtiquetasJson))
                throw new FileNotFoundException("No se encontró el archivo de diccionarios de idioma.", _rutaEtiquetasJson);

            string json = File.ReadAllText(_rutaEtiquetasJson, Encoding.UTF8);
            List<EtiquetasIdioma>? lista = JsonSerializer.Deserialize<List<EtiquetasIdioma>>(json);
            if (lista == null || lista.Count == 0)
                throw new InvalidDataException("El archivo de idiomas está vacío o corrupto.");

            _idiomasDisponibles = lista;
            SeleccionarIdiomaPorNombre(idiomaPorDefecto);
        }

        /// <summary>
        /// Cambia el idioma activo por índice y dispara <see cref="IdiomaCambiado"/>.
        /// </summary>
        /// <param name="indice">Índice dentro de <see cref="IdiomasDisponibles"/>.</param>
        public void SeleccionarIdiomaPorIndice(int indice)
        {
            if (_idiomasDisponibles.Count == 0) return;
            if (indice < 0 || indice >= _idiomasDisponibles.Count) indice = 0;

            _etiquetasActuales = _idiomasDisponibles[indice];
            IdiomaCambiado?.Invoke(this, _etiquetasActuales);
        }

        /// <summary>
        /// Cambia el idioma activo buscando por nombre (<c>Español</c> o <c>English</c>).
        /// </summary>
        /// <param name="nombreIdioma">Nombre del idioma deseado.</param>
        /// <returns>Índice seleccionado.</returns>
        public int SeleccionarIdiomaPorNombre(string nombreIdioma)
        {
            for (int i = 0; i < _idiomasDisponibles.Count; i++)
            {
                if (string.Equals(_idiomasDisponibles[i].Idioma, nombreIdioma, StringComparison.OrdinalIgnoreCase))
                {
                    SeleccionarIdiomaPorIndice(i);
                    return i;
                }
            }

            SeleccionarIdiomaPorIndice(0);
            return 0;
        }
    }
}
