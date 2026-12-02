// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;

namespace SistemaSoporteTI.Datos
{
    /// <summary>
    /// Administra la creación de conexiones ADO.NET hacia Microsoft SQL Server
    /// e inicializa automáticamente el esquema de SoporteTIDB si aún no existe.
    /// </summary>
    public class ProveedorConexionSql
    {
        private string _cadenaConexion;

        /// <summary>
        /// Inicializa el proveedor con la cadena de conexión configurada.
        /// </summary>
        /// <param name="cadenaConexion">Cadena de conexión SQL Server.</param>
        public ProveedorConexionSql(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion ?? throw new ArgumentNullException(nameof(cadenaConexion));
        }

        /// <summary>Cadena de conexión actualmente configurada.</summary>
        public string CadenaConexion
        {
            get => _cadenaConexion;
            set => _cadenaConexion = value ?? string.Empty;
        }

        /// <summary>
        /// Crea y devuelve una nueva conexión <see cref="SqlConnection"/> cerrada lista para usar dentro de un bloque <c>using</c>.
        /// </summary>
        /// <returns>Instancia de <see cref="SqlConnection"/>.</returns>
        public SqlConnection CrearConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }

        /// <summary>
        /// Verifica conectividad real ejecutando una consulta escalar simple contra SQL Server.
        /// </summary>
        /// <returns>Versión resumida del servidor SQL Server conectado.</returns>
        public string ProbarConexion()
        {
            using SqlConnection conexion = CrearConexion();
            conexion.Open();
            using SqlCommand cmd = new SqlCommand("SELECT @@SERVERNAME + N' - SQL ' + CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(40));", conexion);
            object? resultado = cmd.ExecuteScalar();
            return resultado?.ToString() ?? "SQL Server";
        }

        /// <summary>
        /// Asegura que la base de datos destino exista y ejecuta el script T-SQL de inicialización si las tablas aún no están creadas.
        /// </summary>
        /// <param name="rutaScriptSql">Ruta del archivo SoporteTIDB.sql.</param>
        public void AsegurarBaseDatosInicializada(string rutaScriptSql)
        {
            if (string.IsNullOrWhiteSpace(rutaScriptSql) || !File.Exists(rutaScriptSql))
                throw new FileNotFoundException("No se encontró el script T-SQL de inicialización.", rutaScriptSql);

            var builderTarget = new SqlConnectionStringBuilder(_cadenaConexion);
            string nombreBd = string.IsNullOrWhiteSpace(builderTarget.InitialCatalog) ? "SoporteTIDB" : builderTarget.InitialCatalog;

            var builderMaster = new SqlConnectionStringBuilder(_cadenaConexion)
            {
                InitialCatalog = "master"
            };

            using (SqlConnection connMaster = new SqlConnection(builderMaster.ConnectionString))
            {
                connMaster.Open();
                string sqlCrearBd = $"IF DB_ID(@nombreBd) IS NULL BEGIN DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE [' + REPLACE(@nombreBd, N']', N']]') + N']'; EXEC(@sql); END";
                using SqlCommand cmdCrearBd = new SqlCommand(sqlCrearBd, connMaster);
                cmdCrearBd.Parameters.AddWithValue("@nombreBd", nombreBd);
                cmdCrearBd.ExecuteNonQuery();
            }

            using (SqlConnection connTarget = CrearConexion())
            {
                connTarget.Open();
                using SqlCommand cmdExiste = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE name = N'Clientes';", connTarget);
                int tablasExistentes = Convert.ToInt32(cmdExiste.ExecuteScalar());
                if (tablasExistentes > 0)
                {
                    return;
                }

                string scriptCompleto = File.ReadAllText(rutaScriptSql, Encoding.UTF8);
                string[] lotes = scriptCompleto.Split(new[] { "\r\nGO\r\n", "\nGO\n", "\r\nGO", "\nGO" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string lote in lotes)
                {
                    string limpio = lote.Trim();
                    if (string.IsNullOrWhiteSpace(limpio)) continue;
                    // Saltar instrucciones CREATE DATABASE / USE ya manejadas por la conexión directa al catálogo
                    if (limpio.Contains("CREATE DATABASE", StringComparison.OrdinalIgnoreCase) ||
                        limpio.StartsWith("USE ", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    using SqlCommand cmdLote = new SqlCommand(limpio, connTarget);
                    cmdLote.ExecuteNonQuery();
                }
            }
        }
    }
}
