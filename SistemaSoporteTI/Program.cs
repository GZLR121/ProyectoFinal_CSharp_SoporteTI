// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Windows.Forms;
using SistemaSoporteTI.Presentacion;

namespace SistemaSoporteTI
{
    /// <summary>
    /// Punto de entrada principal de la aplicación Windows Forms.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Inicializa los estilos visuales de Windows Forms y ejecuta el formulario principal.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}
