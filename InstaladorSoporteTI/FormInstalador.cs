// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InstaladorSoporteTI
{
    /// <summary>
    /// Asistente gráfico de instalación paso a paso para desplegar la aplicación TechCore TI
    /// y crear/poblar automáticamente la base de datos SoporteTIDB en Microsoft SQL Server.
    /// </summary>
    public class FormInstalador : Form
    {
        private readonly Panel _pnlHeader;
        private readonly TextBox _txtRutaDestino;
        private readonly TextBox _txtServidorSql;
        private readonly TextBox _txtBaseDatos;
        private readonly CheckBox _chkCrearAccesoDirecto;
        private readonly CheckBox _chkInicializarSql;
        private readonly ProgressBar _prgProgreso;
        private readonly RichTextBox _rtbRegistro;
        private readonly Button _btnExaminar;
        private readonly Button _btnProbarSql;
        private readonly Button _btnInstalar;
        private readonly Button _btnCerrar;

        /// <summary>
        /// Inicializa los controles visuales del asistente de instalación.
        /// </summary>
        public FormInstalador()
        {
            Text = "Instalador Oficial - TechCore TI (Aplicación + SQL Server)";
            Size = new Size(760, 560);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            _pnlHeader = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.FromArgb(15, 23, 42) };
            _pnlHeader.Controls.Add(new Label
            {
                Text = "ASISTENTE DE INSTALACIÓN — TECHCORE TI v1.0",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 12)
            });
            _pnlHeader.Controls.Add(new Label
            {
                Text = "Despliegue automático de aplicación de escritorio, configuración JSON y base de datos SQL Server",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(22, 42)
            });
            Controls.Add(_pnlHeader);

            var grpRuta = new GroupBox { Text = "1. Carpeta de Instalación de la Aplicación", Location = new Point(20, 86), Size = new Size(704, 78), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold) };
            _txtRutaDestino = new TextBox
            {
                Location = new Point(16, 32),
                Width = 550,
                Font = new Font("Segoe UI", 9.2f),
                Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TechCoreTI")
            };
            _btnExaminar = new Button { Text = "Examinar...", Location = new Point(576, 30), Size = new Size(112, 28), Font = new Font("Segoe UI", 9f) };
            _btnExaminar.Click += (s, e) =>
            {
                using var fbd = new FolderBrowserDialog { SelectedPath = _txtRutaDestino.Text };
                if (fbd.ShowDialog() == DialogResult.OK) _txtRutaDestino.Text = fbd.SelectedPath;
            };
            grpRuta.Controls.AddRange(new Control[] { _txtRutaDestino, _btnExaminar });
            Controls.Add(grpRuta);

            var grpSql = new GroupBox { Text = "2. Configuración de Microsoft SQL Server / LocalDB", Location = new Point(20, 174), Size = new Size(704, 125), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold) };
            grpSql.Controls.Add(new Label { Text = "Instancia SQL Server:", Location = new Point(16, 32), AutoSize = true, Font = new Font("Segoe UI", 9f) });
            _txtServidorSql = new TextBox { Location = new Point(165, 29), Width = 240, Text = @"(localdb)\MSSQLLocalDB", Font = new Font("Consolas", 9.2f) };

            grpSql.Controls.Add(new Label { Text = "Base de Datos:", Location = new Point(420, 32), AutoSize = true, Font = new Font("Segoe UI", 9f) });
            _txtBaseDatos = new TextBox { Location = new Point(525, 29), Width = 160, Text = "SoporteTIDB", Font = new Font("Consolas", 9.2f) };

            _chkInicializarSql = new CheckBox { Text = "Ejecutar script SoporteTIDB.sql y poblar datos iniciales en SQL Server", Location = new Point(16, 66), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f) };
            _chkCrearAccesoDirecto = new CheckBox { Text = "Crear acceso directo en el Escritorio y script desinstalador", Location = new Point(16, 92), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f) };
            _btnProbarSql = new Button { Text = "Probar SQL", Location = new Point(555, 76), Size = new Size(130, 32), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            _btnProbarSql.Click += BtnProbarSql_Click;

            grpSql.Controls.AddRange(new Control[] { _txtServidorSql, _txtBaseDatos, _chkInicializarSql, _chkCrearAccesoDirecto, _btnProbarSql });
            Controls.Add(grpSql);

            _prgProgreso = new ProgressBar { Location = new Point(20, 310), Size = new Size(704, 22) };
            Controls.Add(_prgProgreso);

            _rtbRegistro = new RichTextBox
            {
                Location = new Point(20, 342),
                Size = new Size(704, 120),
                ReadOnly = true,
                BackColor = Color.White,
                Font = new Font("Consolas", 8.8f),
                Text = "Listo para instalar TechCore TI v1.0...\r\nVerifique la ruta destino y la instancia SQL Server antes de iniciar."
            };
            Controls.Add(_rtbRegistro);

            _btnInstalar = new Button
            {
                Text = "Instalar Sistema y Base de Datos",
                Location = new Point(365, 474),
                Size = new Size(255, 36),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            _btnInstalar.Click += BtnInstalar_Click;

            _btnCerrar = new Button
            {
                Text = "Salir",
                Location = new Point(630, 474),
                Size = new Size(94, 36),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            _btnCerrar.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { _btnInstalar, _btnCerrar });
        }

        private void Registrar(string mensaje)
        {
            _rtbRegistro.AppendText($"[{DateTime.Now:HH:mm:ss}] {mensaje}\r\n");
            _rtbRegistro.ScrollToCaret();
            Application.DoEvents();
        }

        private string ConstruirCadenaConexion(string? baseDatosOverride = null)
        {
            string bd = baseDatosOverride ?? _txtBaseDatos.Text.Trim();
            return $"Server={_txtServidorSql.Text.Trim()};Database={bd};Trusted_Connection=True;TrustServerCertificate=True;";
        }

        private void BtnProbarSql_Click(object? sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(ConstruirCadenaConexion("master"));
                conn.Open();
                using var cmd = new SqlCommand("SELECT @@SERVERNAME;", conn);
                string? servidor = cmd.ExecuteScalar()?.ToString();
                Registrar($"Conexión SQL Server exitosa: {servidor}");
                MessageBox.Show($"Conexión correcta con SQL Server: {servidor}", "Prueba SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Registrar($"Error de conexión SQL: {ex.Message}");
                MessageBox.Show(ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnInstalar_Click(object? sender, EventArgs e)
        {
            _btnInstalar.Enabled = false;
            try
            {
                _prgProgreso.Value = 10;
                string destino = _txtRutaDestino.Text.Trim();
                Directory.CreateDirectory(destino);
                Registrar($"Directorio destino preparado: {destino}");

                // 1. Extraer paquete incrustado PayloadTechCoreTI.zip o archivo adyacente
                _prgProgreso.Value = 30;
                ExtraerPayload(destino);
                Registrar("Archivos ejecutables, DLLs, JSON y CSV extraídos correctamente.");

                // 2. Actualizar appsettings.json instalado con la instancia SQL seleccionada
                _prgProgreso.Value = 50;
                ActualizarAppSettings(destino);
                Registrar("Archivo appsettings.json configurado con la cadena de conexión SQL.");

                // 3. Inicializar SQL Server si el usuario lo solicitó
                if (_chkInicializarSql.Checked)
                {
                    _prgProgreso.Value = 75;
                    InicializarBaseDatosSql(Path.Combine(destino, "Datos", "Scripts", "SoporteTIDB.sql"));
                    Registrar($"Base de datos '{_txtBaseDatos.Text.Trim()}' creada/verificada en SQL Server.");
                }

                // 4. Crear desinstalador y acceso directo
                _prgProgreso.Value = 90;
                CrearDesinstalador(destino);
                if (_chkCrearAccesoDirecto.Checked)
                {
                    CrearAccesoDirectoEscritorio(destino);
                    Registrar("Acceso directo creado en el Escritorio.");
                }

                _prgProgreso.Value = 100;
                Registrar("INSTALACIÓN COMPLETADA EXITOSAMENTE.");
                MessageBox.Show($"TechCore TI ha sido instalado correctamente en:\n{destino}", "Instalación Finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Registrar($"ERROR DURANTE INSTALACIÓN: {ex.Message}");
                MessageBox.Show(ex.Message, "Error de Instalación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnInstalar.Enabled = true;
            }
        }

        private static void ExtraerPayload(string destino)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            string? recurso = null;
            foreach (string nombre in asm.GetManifestResourceNames())
            {
                if (nombre.EndsWith("PayloadTechCoreTI.zip", StringComparison.OrdinalIgnoreCase))
                {
                    recurso = nombre;
                    break;
                }
            }

            if (recurso != null)
            {
                using Stream? stream = asm.GetManifestResourceStream(recurso);
                if (stream != null)
                {
                    using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                    archive.ExtractToDirectory(destino, overwriteFiles: true);
                    return;
                }
            }

            string zipLocal = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PayloadTechCoreTI.zip");
            if (File.Exists(zipLocal))
            {
                ZipFile.ExtractToDirectory(zipLocal, destino, overwriteFiles: true);
                return;
            }

            throw new FileNotFoundException("No se encontró el paquete PayloadTechCoreTI.zip para instalar.");
        }

        private void ActualizarAppSettings(string destino)
        {
            string rutaCfg = Path.Combine(destino, "appsettings.json");
            if (!File.Exists(rutaCfg)) return;

            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(rutaCfg, Encoding.UTF8));
            var dic = new System.Collections.Generic.Dictionary<string, object>();
            foreach (JsonProperty prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Name == "CadenaConexionSql")
                    dic[prop.Name] = ConstruirCadenaConexion();
                else
                    dic[prop.Name] = JsonSerializer.Deserialize<object>(prop.Value.GetRawText())!;
            }
            string json = JsonSerializer.Serialize(dic, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaCfg, json, new UTF8Encoding(false));
        }

        private void InicializarBaseDatosSql(string rutaScript)
        {
            if (!File.Exists(rutaScript))
                throw new FileNotFoundException("No se encontró el script SQL de instalación.", rutaScript);

            string nombreBd = _txtBaseDatos.Text.Trim();
            using (var connMaster = new SqlConnection(ConstruirCadenaConexion("master")))
            {
                connMaster.Open();
                string sqlDb = "IF DB_ID(@bd) IS NULL BEGIN DECLARE @s NVARCHAR(MAX) = N'CREATE DATABASE [' + REPLACE(@bd, N']', N']]') + N']'; EXEC(@s); END";
                using var cmd = new SqlCommand(sqlDb, connMaster);
                cmd.Parameters.AddWithValue("@bd", nombreBd);
                cmd.ExecuteNonQuery();
            }

            using (var connBd = new SqlConnection(ConstruirCadenaConexion()))
            {
                connBd.Open();
                using var cmdChk = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE name = N'Clientes';", connBd);
                if (Convert.ToInt32(cmdChk.ExecuteScalar()) > 0) return;

                string script = File.ReadAllText(rutaScript, Encoding.UTF8);
                string[] lotes = script.Split(new[] { "\r\nGO\r\n", "\nGO\n", "\r\nGO", "\nGO" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string lote in lotes)
                {
                    string limpio = lote.Trim();
                    if (string.IsNullOrWhiteSpace(limpio)) continue;
                    if (limpio.Contains("CREATE DATABASE", StringComparison.OrdinalIgnoreCase) ||
                        limpio.StartsWith("USE ", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    using var cmdLote = new SqlCommand(limpio, connBd);
                    cmdLote.ExecuteNonQuery();
                }
            }
        }

        private static void CrearDesinstalador(string destino)
        {
            string script = $"@echo off\r\necho Desinstalando TechCore TI...\r\nrmdir /s /q \"{destino}\"\r\ndel \"%USERPROFILE%\\Desktop\\TechCore TI.lnk\" 2>nul\r\necho Desinstalacion completada.\r\npause\r\n";
            File.WriteAllText(Path.Combine(destino, "Desinstalar_TechCoreTI.cmd"), script, Encoding.ASCII);
        }

        private static void CrearAccesoDirectoEscritorio(string destino)
        {
            string exePath = Path.Combine(destino, "SistemaSoporteTI.exe");
            string lnkPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "TechCore TI.lnk");
            string ps = $"$ws = New-Object -ComObject WScript.Shell; $s = $ws.CreateShortcut('{lnkPath}'); $s.TargetPath = '{exePath}'; $s.WorkingDirectory = '{destino}'; $s.Save()";
            var psi = new ProcessStartInfo("powershell", $"-NoProfile -ExecutionPolicy Bypass -Command \"{ps}\"")
            {
                CreateNoWindow = true,
                UseShellExecute = false
            };
            Process.Start(psi)?.WaitForExit(5000);
        }
    }
}
