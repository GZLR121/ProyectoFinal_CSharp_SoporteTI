// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Windows.Forms;

namespace InstaladorSoporteTI
{
    /// <summary>
    /// Punto de entrada del asistente gráfico de instalación de TechCore TI.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Inicia el asistente de instalación.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormInstalador());
        }
    }
}
