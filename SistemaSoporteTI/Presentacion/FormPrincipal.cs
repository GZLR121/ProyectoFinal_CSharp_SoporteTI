// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SistemaSoporteTI.Datos;
using SistemaSoporteTI.Dominio;
using SistemaSoporteTI.Servicios;

namespace SistemaSoporteTI.Presentacion
{
    /// <summary>
    /// Formulario principal de recepción, agenda técnica, auditoría CSV y administración SQL Server.
    /// Delega toda lógica de negocio, validación, cálculos y persistencia a las capas de Servicios y Datos.
    /// </summary>
    public partial class FormPrincipal : Form
    {
        private static readonly string[] _tiposEquipoCanonicos =
        {
            "Laptop", "Desktop", "Workstation", "Servidor", "All-in-One", "Impresora Red"
        };

        private static readonly Dictionary<string, string> _catalogoNombresIngles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["SRV-DIAG"] = "Advanced Technical Diagnostics",
            ["SRV-MANT"] = "Preventive Maintenance + Thermal Paste",
            ["SRV-SO"] = "OS Installation + Drivers + Data Backup",
            ["SRV-REC"] = "Logical Data Recovery",
            ["SRV-MIC"] = "Microsoldering & Motherboard Reballing",
            ["SRV-RED"] = "Network / NAS Server Configuration",
            ["SRV-BIOS"] = "BIOS/UEFI Firmware Update & Recovery",
            ["REF-NVME500"] = "Kingston 500GB NVMe M.2 PCIe 4.0 SSD",
            ["REF-NVME1TB"] = "Samsung 980 Pro 1TB NVMe M.2 SSD",
            ["REF-RAM16D4"] = "16GB DDR4 3200MHz SODIMM Memory",
            ["REF-RAM16D5"] = "16GB DDR5 5600MHz SODIMM Memory",
            ["REF-PASTA"] = "Arctic MX-6 4g Thermal Paste Syringe",
            ["REF-BATT4"] = "Original ThinkPad T14 Internal Battery",
            ["REF-FUE650"] = "ATX 650W 80+ Bronze Power Supply",
            ["REF-PAN15"] = "15.6 FHD IPS 30-Pin Laptop Display Panel",
            ["REF-CADDY"] = "2.5 SATA to USB 3.0 Aluminum Caddy",
            ["REF-COOL"] = "120mm PWM Heatsink Cooling Fan",
            ["REF-UPS800"] = "800VA/480W AVR Uninterruptible Power Supply",
            ["REF-RJ45"] = "Shielded Cat6 RJ45 Connector Kit (10 pcs)",
            ["REF-HUBUSBC"] = "USB-C 8-in-1 Hub HDMI 4K + Ethernet",
            ["REF-WIFIAX"] = "Wi-Fi 6E AX210 M.2 Dual Band Card",
            ["REF-TECLAT"] = "Dell Latitude Backlit Replacement Keyboard",
            ["REF-THERMAL"] = "Silicone Thermal Pad 1.5mm 100x100mm",
            ["REF-CABLEHD"] = "HDMI 2.1 Ultra High Speed Cable 2m",
            ["REF-DISIP"] = "4-Heatpipe ARGB Tower CPU Cooler"
        };

        private readonly ServicioConfiguracionJson _servicioConfig;
        private readonly GestorIdiomaService _gestorIdioma;
        private readonly ValidadorAgendaService _validadorAgenda;
        private readonly ServicioCatalogoCsv _servicioCsv;

        private ConfiguracionNegocio _configuracion;
        private ProveedorConexionSql _proveedorSql;
        private RepositorioClientesEquipos _repoClientes;
        private RepositorioCatalogo _repoCatalogo;
        private RepositorioOrdenesAgenda _repoOrdenes;

        private List<OrdenServicio> _ordenesTablero = new List<OrdenServicio>();
        private List<Cliente> _clientesActuales = new List<Cliente>();
        private List<EquipoComputo> _equiposClienteActual = new List<EquipoComputo>();
        private List<ItemCatalogo> _catalogoActual = new List<ItemCatalogo>();
        private List<DetalleOrden> _partidasEnCaptura = new List<DetalleOrden>();
        private ResultadoAuditoriaCsv? _auditoriaCsvActual;
        private string _rutaUltimoCsvAuditado = string.Empty;
        private bool _actualizandoComboIdioma;
        private bool _actualizandoCombosTraducidos;
        private bool _ordenEnCapturaModificada;

        /// <summary>
        /// Inicializa dependencias, asegura la base de datos SQL Server, carga la configuración JSON y aplica el idioma inicial.
        /// </summary>
        public FormPrincipal()
        {
            InitializeComponent();

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _servicioConfig = new ServicioConfiguracionJson(Path.Combine(baseDir, "appsettings.json"));
            _gestorIdioma = new GestorIdiomaService(Path.Combine(baseDir, "Recursos", "etiquetas.json"));
            _validadorAgenda = new ValidadorAgendaService();
            _servicioCsv = new ServicioCatalogoCsv();

            _configuracion = _servicioConfig.Cargar();
            _proveedorSql = new ProveedorConexionSql(_configuracion.CadenaConexionSql);
            _repoClientes = new RepositorioClientesEquipos(_proveedorSql);
            _repoCatalogo = new RepositorioCatalogo(_proveedorSql);
            _repoOrdenes = new RepositorioOrdenesAgenda(_proveedorSql);

            InicializarCombosFijos();
            SuscribirEventos();

            try
            {
                string rutaScript = Path.Combine(baseDir, "Datos", "Scripts", "SoporteTIDB.sql");
                if (File.Exists(rutaScript))
                {
                    _proveedorSql.AsegurarBaseDatosInicializada(rutaScript);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Aviso al inicializar SQL Server: {ex.Message}", "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            _gestorIdioma.CargarDesdeArchivo(_configuracion.IdiomaPorDefecto);
            PoblarSelectorIdiomas();
            CargarPanelConfiguracionDesdeObjeto();
            RecargarTodosLosDatos();

            string csvMuestra = Path.Combine(baseDir, "Datos", "Muestras", "catalogo_insumos_ti_lote.csv");
            if (File.Exists(csvMuestra))
            {
                EjecutarAuditoriaCsv(csvMuestra, mostrarDialogo: false);
            }
        }

        /// <summary>Permite cambiar la pestaña activa externamente (útil para inspecciones y pruebas visuales).</summary>
        /// <param name="indicePestana">Índice base 0 de la pestaña.</param>
        public void SeleccionarPestana(int indicePestana)
        {
            if (indicePestana >= 0 && indicePestana < tabPrincipal.TabPages.Count)
            {
                tabPrincipal.SelectedIndex = indicePestana;
            }
        }

        /// <summary>Cambia dinámicamente el idioma de la interfaz por índice.</summary>
        /// <param name="indice">0 para Español, 1 para Inglés.</param>
        public void CambiarIdiomaPorIndice(int indice)
        {
            if (indice >= 0 && indice < cmbIdioma.Items.Count)
            {
                cmbIdioma.SelectedIndex = indice;
            }
        }

        /// <summary>Simula en la pestaña de Órdenes un conflicto de agenda para demostrar la detección de traslapes.</summary>
        public void SimularValidacionAgendaActual()
        {
            ActualizarAgendaTecnicoYValidar();
        }

        private bool EsIngles() =>
            string.Equals(_gestorIdioma.EtiquetasActuales.Idioma, "English", StringComparison.OrdinalIgnoreCase);

        private string TraducirEstatus(EstatusOrden est)
        {
            bool en = EsIngles();
            return est switch
            {
                EstatusOrden.Pendiente => en ? "Pending" : "Pendiente",
                EstatusOrden.EnProceso => en ? "In Progress" : "En Proceso",
                EstatusOrden.Finalizada => en ? "Completed" : "Finalizada",
                EstatusOrden.Cancelada => en ? "Cancelled" : "Cancelada",
                _ => est.ToString()
            };
        }

        private string TraducirModalidad(TipoServicioOrden tipo)
        {
            bool en = EsIngles();
            return tipo switch
            {
                TipoServicioOrden.UrgenteExpress => en ? "Urgent / Express" : "Urgente / Express",
                TipoServicioOrden.ConGarantia => en ? "Under Warranty" : "Con Garantía",
                _ => en ? "Standard" : "Estándar"
            };
        }

        private string TraducirMembresia(NivelMembresiaCliente mem)
        {
            bool en = EsIngles();
            return mem switch
            {
                NivelMembresiaCliente.Frecuente => en ? "Frequent" : "Frecuente",
                NivelMembresiaCliente.CorporativoVip => en ? "Corporate VIP" : "Corporativo VIP",
                _ => "General"
            };
        }

        private string TraducirTipoItem(TipoItemCatalogo tipo)
        {
            bool en = EsIngles();
            return tipo == TipoItemCatalogo.Servicio
                ? (en ? "Service" : "Servicio")
                : (en ? "Spare Part" : "Refacción");
        }

        private string TraducirTipoItemTexto(string tipo)
        {
            bool en = EsIngles();
            if (string.Equals(tipo, "Servicio", StringComparison.OrdinalIgnoreCase))
                return en ? "Service" : "Servicio";
            return en ? "Spare Part" : "Refacción";
        }

        private string TraducirAccionCsv(AccionReconciliacionCsv accion)
        {
            bool en = EsIngles();
            return accion == AccionReconciliacionCsv.InsertarNuevo
                ? (en ? "Insert New" : "Insertar Nuevo")
                : (en ? "Update Existing" : "Actualizar Existente");
        }

        private string TraducirTipoEquipoTexto(string tipoCanonico)
        {
            if (!EsIngles()) return tipoCanonico;
            return tipoCanonico switch
            {
                "Servidor" => "Server",
                "Impresora Red" => "Network Printer",
                _ => tipoCanonico
            };
        }

        private string TraducirNombreCatalogo(string sku, string nombreOriginal)
        {
            if (EsIngles() && _catalogoNombresIngles.TryGetValue(sku ?? string.Empty, out string? traducido))
            {
                return traducido;
            }
            return nombreOriginal;
        }

        private string TraducirEspecialidadTecnico(string especialidad)
        {
            if (!EsIngles()) return especialidad;
            return especialidad switch
            {
                "Microelectrónica, Diagnóstico y Servidores" => "Microelectronics, Diagnostics & Servers",
                "Redes, Virtualización y Recuperación de Datos" => "Networking, Virtualization & Data Recovery",
                "Mantenimiento Preventivo, Workstations y macOS" => "Preventive Maintenance, Workstations & macOS",
                "Sistemas Operativos, Respaldo y Periféricos" => "Operating Systems, Backups & Peripherals",
                _ => especialidad
            };
        }

        private string TraducirDiagnosticoMuestra(string diagnostico)
        {
            if (!EsIngles()) return diagnostico;
            return diagnostico switch
            {
                "Falla en arreglo RAID y reemplazo preventivo de SSD en PowerEdge T150." => "RAID array failure and preventive SSD replacement on PowerEdge T150.",
                "Sobrecalentamiento severo en MacBook Pro M3; mantenimiento y pasta térmica." => "Severe overheating on MacBook Pro M3; preventive maintenance and thermal paste.",
                "Ampliación de 32GB RAM DDR5 e instalación de unidad NVMe secundaria." => "32GB DDR5 RAM upgrade and secondary NVMe drive installation.",
                "Revisión por garantía de sistema operativo y actualización de drivers táctiles." => "Warranty inspection of operating system and touch driver update.",
                "Equipo no daba video; reemplazo de fuente de poder 650W y pruebas de estabilidad." => "No video output; 650W power supply replacement and stability testing.",
                "Cambio urgente de pantalla 15.6 FHD y SSD NVMe 500GB antes de cierre." => "Urgent 15.6 FHD screen and 500GB NVMe SSD replacement before closing.",
                "Cancelada por cliente previo al ingreso a laboratorio." => "Cancelled by client prior to lab check-in.",
                _ => diagnostico
            };
        }

        private string TraducirMotivoErrorCsv(string motivo)
        {
            if (!EsIngles()) return motivo;
            if (motivo.StartsWith("Columnas incompletas", StringComparison.OrdinalIgnoreCase))
            {
                int idxPar = motivo.IndexOf('(');
                string conteo = idxPar >= 0 ? motivo.Substring(idxPar).Replace("esperadas", "expected") : "";
                return $"Incomplete columns {conteo}".Trim();
            }
            if (motivo.StartsWith("Código SKU inválido", StringComparison.OrdinalIgnoreCase))
                return "Invalid or too short SKU code.";
            if (motivo.StartsWith("Tipo '", StringComparison.OrdinalIgnoreCase))
                return motivo.Replace("Tipo '", "Invalid type '").Replace("' inválido (use 'Servicio' o 'Refaccion').", "' (use 'Servicio' or 'Refaccion').");
            if (motivo.StartsWith("El nombre del servicio", StringComparison.OrdinalIgnoreCase))
                return "Service or spare part name is required.";
            if (motivo.StartsWith("Precio unitario inválido", StringComparison.OrdinalIgnoreCase))
                return motivo.Replace("Precio unitario inválido", "Invalid unit price");
            if (motivo.StartsWith("Cantidad de stock inválida", StringComparison.OrdinalIgnoreCase))
                return motivo.Replace("Cantidad de stock inválida o negativa", "Invalid or negative stock quantity");
            return motivo;
        }

        private void InicializarCombosFijos()
        {
            RepoblarCombosTraducidos();
            RefrescarCombosObjetosTraducidos();
            dtpFechaAgenda.Value = DateTime.Today;
            dtpHoraInicio.Value = DateTime.Today.AddHours(9);
        }

        private void RepoblarCombosTraducidos()
        {
            _actualizandoCombosTraducidos = true;
            try
            {
                bool en = EsIngles();

                int idxFiltro = cmbFiltroEstatus.SelectedIndex >= 0 ? cmbFiltroEstatus.SelectedIndex : 0;
                cmbFiltroEstatus.Items.Clear();
                cmbFiltroEstatus.Items.AddRange(en
                    ? new object[] { "ALL", "Pending", "In Progress", "Completed", "Cancelled" }
                    : new object[] { "TODOS", "Pendiente", "En Proceso", "Finalizada", "Cancelada" });
                cmbFiltroEstatus.SelectedIndex = Math.Min(idxFiltro, cmbFiltroEstatus.Items.Count - 1);

                int idxServicio = cmbTipoServicioOrden.SelectedIndex >= 0 ? cmbTipoServicioOrden.SelectedIndex : 0;
                cmbTipoServicioOrden.DataSource = null;
                cmbTipoServicioOrden.Items.Clear();
                cmbTipoServicioOrden.Items.AddRange(en
                    ? new object[] { "Standard", "Urgent / Express", "Under Warranty" }
                    : new object[] { "Estándar", "Urgente / Express", "Con Garantía" });
                cmbTipoServicioOrden.SelectedIndex = Math.Min(idxServicio, cmbTipoServicioOrden.Items.Count - 1);

                int idxMembresia = cmbMembresiaCliente.SelectedIndex >= 0 ? cmbMembresiaCliente.SelectedIndex : 0;
                cmbMembresiaCliente.DataSource = null;
                cmbMembresiaCliente.Items.Clear();
                cmbMembresiaCliente.Items.AddRange(en
                    ? new object[] { "General", "Frequent", "Corporate VIP" }
                    : new object[] { "General", "Frecuente", "Corporativo VIP" });
                cmbMembresiaCliente.SelectedIndex = Math.Min(idxMembresia, cmbMembresiaCliente.Items.Count - 1);

                int idxEquipo = cmbTipoEquipo.SelectedIndex >= 0 ? cmbTipoEquipo.SelectedIndex : 0;
                cmbTipoEquipo.Items.Clear();
                cmbTipoEquipo.Items.AddRange(en
                    ? new object[] { "Laptop", "Desktop", "Workstation", "Server", "All-in-One", "Network Printer" }
                    : new object[] { "Laptop", "Desktop", "Workstation", "Servidor", "All-in-One", "Impresora Red" });
                cmbTipoEquipo.SelectedIndex = Math.Min(idxEquipo, cmbTipoEquipo.Items.Count - 1);
            }
            finally
            {
                _actualizandoCombosTraducidos = false;
            }
        }

        private void SuscribirEventos()
        {
            Load += FormPrincipal_Load;
            FormClosing += FormPrincipal_FormClosing;
            _gestorIdioma.IdiomaCambiado += GestorIdioma_IdiomaCambiado;
            _servicioConfig.ConfiguracionActualizada += ServicioConfig_ConfiguracionActualizada;

            cmbIdioma.SelectedIndexChanged += CmbIdioma_SelectedIndexChanged;
            mnuSalir.Click += (s, e) => Close();
            mnuRecargarBd.Click += (s, e) => RecargarTodosLosDatos();
            mnuExportarCorte.Click += BtnExportarCorteCsv_Click;
            mnuAcercaDe.Click += (s, e) => MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgAcercaDe, _gestorIdioma.EtiquetasActuales.MnuAcercaDe, MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Tablero
            cmbFiltroEstatus.SelectedIndexChanged += (s, e) => { if (!_actualizandoCombosTraducidos) CargarTableroOrdenes(); };
            txtBuscarTablero.TextChanged += (s, e) => CargarTableroOrdenes();
            dgvTableroOrdenes.SelectionChanged += DgvTableroOrdenes_SelectionChanged;
            dgvTableroOrdenes.RowPrePaint += DgvTableroOrdenes_RowPrePaint;
            btnIniciarProceso.Click += (s, e) => CambiarEstatusOrdenSeleccionada(EstatusOrden.EnProceso);
            btnFinalizarOrden.Click += (s, e) => CambiarEstatusOrdenSeleccionada(EstatusOrden.Finalizada);
            btnCancelarOrden.Click += BtnCancelarOrden_Click;
            btnExportarCorteCsv.Click += BtnExportarCorteCsv_Click;

            // Órdenes y Agenda
            cmbClienteOrden.FormattingEnabled = true;
            cmbClienteOrden.Format += (s, e) =>
            {
                if (e.ListItem is Cliente cli)
                    e.Value = $"{cli.NombreCompleto} [{TraducirMembresia(cli.NivelMembresia)}]";
            };
            cmbTecnicoOrden.FormattingEnabled = true;
            cmbTecnicoOrden.Format += (s, e) =>
            {
                if (e.ListItem is TecnicoEspecialista tec)
                    e.Value = $"{tec.NombreCompleto} - {TraducirEspecialidadTecnico(tec.Especialidad)}";
            };
            cmbPartidaItem.FormattingEnabled = true;
            cmbPartidaItem.Format += (s, e) =>
            {
                if (e.ListItem is ItemCatalogo item)
                    e.Value = $"[{item.CodigoSku}] {TraducirNombreCatalogo(item.CodigoSku, item.Nombre)} (${item.PrecioUnitario:N2})";
            };
            cmbClienteOrden.DropDown += AjustarAnchoDesplegable;
            cmbEquipoOrden.DropDown += AjustarAnchoDesplegable;
            cmbTecnicoOrden.DropDown += AjustarAnchoDesplegable;
            cmbPartidaItem.DropDown += AjustarAnchoDesplegable;

            cmbClienteOrden.SelectedIndexChanged += (s, e) => { if (!_actualizandoCombosTraducidos) CmbClienteOrden_SelectedIndexChanged(s, e); };
            cmbTecnicoOrden.SelectedIndexChanged += (s, e) => { if (!_actualizandoCombosTraducidos) ActualizarAgendaTecnicoYValidar(); };
            cmbTipoServicioOrden.SelectedIndexChanged += (s, e) => { if (!_actualizandoCombosTraducidos) RecalcularDesgloseOrdenEnVivo(); };
            dtpFechaAgenda.ValueChanged += (s, e) => ActualizarAgendaTecnicoYValidar();
            dtpHoraInicio.ValueChanged += (s, e) => { ActualizarAgendaTecnicoYValidar(); RecalcularDesgloseOrdenEnVivo(); };
            numDuracionMin.ValueChanged += (s, e) => ActualizarAgendaTecnicoYValidar();
            txtDiagnostico.TextChanged += (s, e) => _ordenEnCapturaModificada = !string.IsNullOrWhiteSpace(txtDiagnostico.Text) || _partidasEnCaptura.Count > 1;
            btnAgregarPartida.Click += BtnAgregarPartida_Click;
            btnQuitarPartida.Click += BtnQuitarPartida_Click;
            btnAgendarOrden.Click += BtnAgendarOrden_Click;
            btnReprogramarOrden.Click += BtnReprogramarOrden_Click;

            // Clientes y Equipos
            txtBuscarCliente.TextChanged += (s, e) => CargarClientes();
            dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;
            dgvEquipos.SelectionChanged += DgvEquipos_SelectionChanged;
            txtTelefonoCliente.KeyPress += TxtTelefonoCliente_KeyPress;
            btnGuardarCliente.Click += BtnGuardarCliente_Click;
            btnActualizarCliente.Click += BtnActualizarCliente_Click;
            btnEliminarCliente.Click += BtnEliminarCliente_Click;
            btnLimpiarCliente.Click += (s, e) => LimpiarFormularioCliente();
            btnGuardarEquipo.Click += BtnGuardarEquipo_Click;
            btnActualizarEquipo.Click += BtnActualizarEquipo_Click;
            btnEliminarEquipo.Click += BtnEliminarEquipo_Click;
            foreach (Control ctrl in new Control[] { txtNombreCliente, txtRfcCliente, txtTelefonoCliente, txtCorreoCliente, txtMarcaEquipo, txtSerieEquipo })
            {
                ctrl.TextChanged += (s, e) => { if (s is Control c) errValidacion.SetError(c, string.Empty); };
            }

            // Catálogo CSV
            txtBuscarCatalogo.TextChanged += (s, e) => CargarCatalogoSql();
            btnCargarCsvMuestra.Click += BtnCargarCsvMuestra_Click;
            btnSeleccionarCsv.Click += BtnSeleccionarCsv_Click;
            btnSincronizarCsvSql.Click += BtnSincronizarCsvSql_Click;
            dgvPreviewCsv.RowPrePaint += DgvPreviewCsv_RowPrePaint;

            // Configuración JSON
            btnProbarConexion.Click += BtnProbarConexion_Click;
            btnGuardarConfigJson.Click += BtnGuardarConfigJson_Click;
        }

        private void FormPrincipal_Load(object? sender, EventArgs e)
        {
            if (dgvTableroOrdenes.Rows.Count > 0)
            {
                dgvTableroOrdenes.Focus();
            }
        }

        private void FormPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_ordenEnCapturaModificada || e.CloseReason != CloseReason.UserClosing) return;

            bool en = EsIngles();
            DialogResult respuesta = MessageBox.Show(
                en ? "You have an unsaved service order in progress. Exit anyway?" : "Tiene una orden en captura sin guardar. ¿Desea salir de todas formas?",
                en ? "Confirm Exit" : "Confirmar Salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void PoblarSelectorIdiomas()
        {
            _actualizandoComboIdioma = true;
            cmbIdioma.Items.Clear();
            int indiceActivo = 0;
            for (int i = 0; i < _gestorIdioma.IdiomasDisponibles.Count; i++)
            {
                EtiquetasIdioma item = _gestorIdioma.IdiomasDisponibles[i];
                cmbIdioma.Items.Add(item.Idioma);
                if (string.Equals(item.Idioma, _gestorIdioma.EtiquetasActuales.Idioma, StringComparison.OrdinalIgnoreCase))
                {
                    indiceActivo = i;
                }
            }
            if (cmbIdioma.Items.Count > 0) cmbIdioma.SelectedIndex = indiceActivo;
            _actualizandoComboIdioma = false;
            AplicarEtiquetasIdioma(_gestorIdioma.EtiquetasActuales);
        }

        private void CmbIdioma_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_actualizandoComboIdioma) return;
            _gestorIdioma.SeleccionarIdiomaPorIndice(cmbIdioma.SelectedIndex);
        }

        private void GestorIdioma_IdiomaCambiado(object? sender, EtiquetasIdioma e)
        {
            AplicarEtiquetasIdioma(e);
        }

        private void ServicioConfig_ConfiguracionActualizada(object? sender, ConfiguracionNegocio nuevaConfig)
        {
            _configuracion = nuevaConfig;
            _proveedorSql.CadenaConexion = nuevaConfig.CadenaConexionSql;
            ActualizarBannerConfiguracion();
            RecalcularDesgloseOrdenEnVivo();
        }

        private void ActualizarBannerConfiguracion()
        {
            EtiquetasIdioma et = _gestorIdioma.EtiquetasActuales;
            Text = $"{_configuracion.NombreComercial} - {et.TituloVentana}";
            lblTituloNegocio.Text = $"{_configuracion.NombreComercial}";
            string etiquetaIva = EsIngles() ? "Tax" : "IVA";
            lblInfoOperativa.Text = $"{et.TituloVentana} | {etiquetaIva}: {_configuracion.TasaImpuestoPorcentaje:N1}% | {_configuracion.HoraApertura}-{_configuracion.HoraCierre} | {_configuracion.Moneda}";
        }

        private void AplicarEtiquetasIdioma(EtiquetasIdioma et)
        {
            ActualizarBannerConfiguracion();
            lblIdiomaSelector.Text = et.LblIdiomaSelector;
            mnuArchivo.Text = et.MnuArchivo;
            mnuSalir.Text = et.MnuSalir;
            mnuModulos.Text = et.MnuModulos;
            mnuRecargarBd.Text = et.MnuRecargarBd;
            mnuExportarCorte.Text = et.MnuExportarCorte;
            mnuAyuda.Text = et.MnuAyuda;
            mnuAcercaDe.Text = et.MnuAcercaDe;

            tabTablero.Text = et.TabTablero.Replace("&", "&&");
            tabOrdenes.Text = et.TabOrdenes.Replace("&", "&&");
            tabClientes.Text = et.TabClientes.Replace("&", "&&");
            tabCatalogo.Text = et.TabCatalogo.Replace("&", "&&");
            tabConfiguracion.Text = et.TabConfiguracion.Replace("&", "&&");

            lblKpiPendientesTitulo.Text = et.LblKpiPendientes;
            lblKpiEnProcesoTitulo.Text = et.LblKpiEnProceso;
            lblKpiFinalizadasTitulo.Text = et.LblKpiFinalizadas;
            lblKpiIngresosTitulo.Text = et.LblKpiIngresos;
            lblFiltroEstatus.Text = et.LblFiltroEstatus;
            lblBuscarTablero.Text = et.LblBuscarTablero;
            btnIniciarProceso.Text = et.BtnIniciarProceso;
            btnFinalizarOrden.Text = et.BtnFinalizarOrden;
            btnCancelarOrden.Text = et.BtnCancelarOrden;
            btnExportarCorteCsv.Text = et.BtnExportarCorteCsv;
            grpInspeccionDetalle.Text = et.GrpInspeccionDetalle.Replace("&", "&&");

            grpNuevaOrden.Text = et.GrpNuevaOrden.Replace("&", "&&");
            lblClienteOrden.Text = et.LblClienteOrden;
            lblEquipoOrden.Text = et.LblEquipoOrden;
            lblTecnicoOrden.Text = et.LblTecnicoOrden;
            lblTipoServicioOrden.Text = et.LblTipoServicioOrden;
            lblFechaAgenda.Text = et.LblFechaAgenda;
            lblHoraInicio.Text = et.LblHoraInicio;
            lblDuracionMin.Text = et.LblDuracionMin;
            lblDiagnostico.Text = et.LblDiagnostico;
            lblPartidaItem.Text = et.LblPartidaItem;
            lblCantidadPartida.Text = et.LblCantidadPartida;
            btnAgregarPartida.Text = et.BtnAgregarPartida;
            btnQuitarPartida.Text = et.BtnQuitarPartida;
            btnAgendarOrden.Text = et.BtnAgendarOrden.Replace("&", "&&");
            btnReprogramarOrden.Text = et.BtnReprogramarOrden;
            grpAgendaTecnico.Text = et.GrpAgendaTecnico.Replace("&", "&&");
            grpResumenFinanciero.Text = et.GrpResumenFinanciero.Replace("&", "&&");

            grpClientes.Text = et.GrpClientes.Replace("&", "&&");
            lblBuscarCliente.Text = et.LblBuscarCliente;
            lblNombreCliente.Text = et.LblNombreCliente;
            lblRfcCliente.Text = et.LblRfcCliente;
            lblTelefonoCliente.Text = et.LblTelefonoCliente;
            lblCorreoCliente.Text = et.LblCorreoCliente;
            lblMembresiaCliente.Text = et.LblMembresiaCliente;
            chkClienteActivo.Text = et.ChkClienteActivo;
            btnGuardarCliente.Text = et.BtnGuardarCliente;
            btnActualizarCliente.Text = et.BtnActualizarCliente;
            btnEliminarCliente.Text = et.BtnEliminarCliente;
            btnLimpiarCliente.Text = et.BtnLimpiarCliente;

            grpEquipos.Text = et.GrpEquipos.Replace("&", "&&");
            lblTipoEquipo.Text = et.LblTipoEquipo;
            lblMarcaEquipo.Text = et.LblMarcaEquipo;
            lblModeloEquipo.Text = et.LblModeloEquipo;
            lblSerieEquipo.Text = et.LblSerieEquipo;
            lblEspecEquipo.Text = et.LblEspecEquipo;
            btnGuardarEquipo.Text = et.BtnGuardarEquipo;
            btnActualizarEquipo.Text = et.BtnActualizarEquipo;
            btnEliminarEquipo.Text = et.BtnEliminarEquipo;

            grpCatalogoSql.Text = et.GrpCatalogoSql.Replace("&", "&&");
            lblBuscarCatalogo.Text = et.LblBuscarCatalogo;
            grpImportadorCsv.Text = et.GrpImportadorCsv.Replace("&", "&&");
            btnCargarCsvMuestra.Text = et.BtnCargarCsvMuestra;
            btnSeleccionarCsv.Text = et.BtnSeleccionarCsv;
            btnSincronizarCsvSql.Text = et.BtnSincronizarCsvSql;
            lblBitacoraCsv.Text = et.LblBitacoraCsv.Replace("&", "&&");

            grpConfigJson.Text = et.GrpConfigJson.Replace("&", "&&");
            lblConfigNombre.Text = et.LblConfigNombre;
            lblConfigIva.Text = et.LblConfigIva;
            lblConfigApertura.Text = et.LblConfigApertura;
            lblConfigCierre.Text = et.LblConfigCierre;
            lblConfigMoneda.Text = et.LblConfigMoneda;
            lblConfigIdiomaDef.Text = et.LblConfigIdiomaDef;
            lblConfigRecargoExpress.Text = et.LblConfigRecargoExpress;
            lblConfigCoberturaGarantia.Text = et.LblConfigCoberturaGarantia;
            lblConfigCadenaSql.Text = et.LblConfigCadenaSql;
            btnProbarConexion.Text = et.BtnProbarConexion;
            btnGuardarConfigJson.Text = et.BtnGuardarConfigJson;

            RepoblarCombosTraducidos();
            RefrescarCombosObjetosTraducidos();

            if (_ordenesTablero.Count > 0 || dgvTableroOrdenes.Columns.Count > 0)
            {
                CargarTableroOrdenes();
            }
            if (_clientesActuales.Count > 0 || dgvClientes.Columns.Count > 0)
            {
                CargarClientes();
            }
            if (_catalogoActual.Count > 0 || dgvCatalogoSql.Columns.Count > 0)
            {
                CargarCatalogoSql();
            }
            RefrescarGridPartidas();
            ActualizarAgendaTecnicoYValidar();
            RecalcularDesgloseOrdenEnVivo();
            if (_auditoriaCsvActual != null)
            {
                RenderizarPreviewCsv();
            }
        }

        private void RefrescarCombosObjetosTraducidos()
        {
            _actualizandoCombosTraducidos = true;
            try
            {
                ReasignarDisplayCombo(cmbClienteOrden);
                ReasignarDisplayCombo(cmbTecnicoOrden);
                ReasignarDisplayCombo(cmbPartidaItem);
            }
            finally
            {
                _actualizandoCombosTraducidos = false;
            }
        }

        private static void ReasignarDisplayCombo(ComboBox combo)
        {
            if (combo.DataSource == null) return;
            int idx = combo.SelectedIndex;
            object ds = combo.DataSource;
            combo.DataSource = null;
            combo.DataSource = ds;
            if (idx >= 0 && idx < combo.Items.Count)
            {
                combo.SelectedIndex = idx;
            }
            AjustarAnchoDesplegable(combo, EventArgs.Empty);
        }

        private static void AjustarAnchoDesplegable(object? sender, EventArgs e)
        {
            if (sender is not ComboBox combo || combo.Items.Count == 0) return;
            int anchoMax = combo.Width;
            foreach (object item in combo.Items)
            {
                string texto = combo.GetItemText(item) ?? string.Empty;
                int anchoTexto = TextRenderer.MeasureText(texto, combo.Font).Width + SystemInformation.VerticalScrollBarWidth + 20;
                if (anchoTexto > anchoMax) anchoMax = anchoTexto;
            }
            combo.DropDownWidth = Math.Min(anchoMax, 640);
        }

        private static void AplicarEncabezadosTabla(DataGridView grid, List<string> nombres, int[]? anchos = null)
        {
            if (grid.Columns.Count == 0 || nombres.Count == 0) return;
            for (int i = 0; i < Math.Min(grid.Columns.Count, nombres.Count); i++)
            {
                grid.Columns[i].HeaderText = nombres[i];
                if (anchos != null && i < anchos.Length)
                {
                    grid.Columns[i].Width = anchos[i];
                }
            }
        }

        private void RecargarTodosLosDatos()
        {
            CargarClientes();
            CargarCatalogoSql();
            CargarCombosOrdenes();
            CargarTableroOrdenes();
            ActualizarAgendaTecnicoYValidar();
            RecalcularDesgloseOrdenEnVivo();
        }

        private void CargarCombosOrdenes()
        {
            var clientesActivos = _repoClientes.BuscarClientes("", soloActivos: true);
            cmbClienteOrden.DataSource = null;
            cmbClienteOrden.DataSource = clientesActivos;

            var tecnicos = _repoOrdenes.ObtenerTecnicosActivos();
            cmbTecnicoOrden.DataSource = null;
            cmbTecnicoOrden.DataSource = tecnicos;

            cmbPartidaItem.DataSource = null;
            cmbPartidaItem.DataSource = new List<ItemCatalogo>(_catalogoActual);

            if (_partidasEnCaptura.Count == 0 && _catalogoActual.Count >= 2)
            {
                ItemCatalogo srv = _catalogoActual[0];
                _partidasEnCaptura.Add(new DetalleOrden
                {
                    IdItem = srv.IdItem,
                    CodigoSku = srv.CodigoSku,
                    TipoItem = srv.Tipo,
                    NombreItem = srv.Nombre,
                    Cantidad = 1,
                    PrecioUnitario = srv.PrecioUnitario
                });
                RefrescarGridPartidas();
            }
        }

        private void CmbClienteOrden_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbClienteOrden.SelectedItem is Cliente cli)
            {
                var eqs = _repoClientes.ObtenerEquiposPorCliente(cli.IdCliente);
                cmbEquipoOrden.DataSource = null;
                cmbEquipoOrden.DataSource = eqs;
                RecalcularDesgloseOrdenEnVivo();
            }
        }

        private string ObtenerClaveEstatusFiltroSql()
        {
            return cmbFiltroEstatus.SelectedIndex switch
            {
                1 => "Pendiente",
                2 => "EnProceso",
                3 => "Finalizada",
                4 => "Cancelada",
                _ => "TODOS"
            };
        }

        private TipoServicioOrden ObtenerModalidadSeleccionada()
        {
            return cmbTipoServicioOrden.SelectedIndex switch
            {
                1 => TipoServicioOrden.UrgenteExpress,
                2 => TipoServicioOrden.ConGarantia,
                _ => TipoServicioOrden.Estandar
            };
        }

        private NivelMembresiaCliente ObtenerMembresiaSeleccionada()
        {
            return cmbMembresiaCliente.SelectedIndex switch
            {
                1 => NivelMembresiaCliente.Frecuente,
                2 => NivelMembresiaCliente.CorporativoVip,
                _ => NivelMembresiaCliente.General
            };
        }

        private string ObtenerTipoEquipoCanonicoSeleccionado()
        {
            int idx = cmbTipoEquipo.SelectedIndex;
            if (idx >= 0 && idx < _tiposEquipoCanonicos.Length)
            {
                return _tiposEquipoCanonicos[idx];
            }
            return "Laptop";
        }

        private void CargarTableroOrdenes()
        {
            string estatus = ObtenerClaveEstatusFiltroSql();
            _ordenesTablero = _repoOrdenes.ObtenerOrdenes(estatus, txtBuscarTablero.Text);

            var vista = new List<object>(_ordenesTablero.Count);
            int pend = 0, proc = 0, fin = 0;
            decimal ingresos = 0m;

            foreach (OrdenServicio o in _ordenesTablero)
            {
                if (o.Estatus == EstatusOrden.Pendiente) pend++;
                else if (o.Estatus == EstatusOrden.EnProceso) proc++;
                else if (o.Estatus == EstatusOrden.Finalizada)
                {
                    fin++;
                    ingresos += o.Total;
                }

                vista.Add(new
                {
                    o.Folio,
                    Cliente = o.NombreCliente,
                    Equipo = o.EquipoResumen,
                    Tecnico = o.NombreTecnico,
                    Modalidad = TraducirModalidad(o.TipoServicio),
                    Inicio = o.FechaHoraInicio.ToString("dd/MM/yyyy HH:mm"),
                    Fin = o.FechaHoraFin.ToString("dd/MM/yyyy HH:mm"),
                    Estatus = TraducirEstatus(o.Estatus),
                    Total = $"${o.Total:N2}"
                });
            }

            dgvTableroOrdenes.DataSource = vista;
            AplicarEncabezadosTabla(dgvTableroOrdenes, _gestorIdioma.EtiquetasActuales.ColumnasTablero, new[] { 145, 195, 185, 185, 130, 128, 128, 100, 95 });

            lblKpiPendientesValor.Text = pend.ToString();
            lblKpiEnProcesoValor.Text = proc.ToString();
            lblKpiFinalizadasValor.Text = fin.ToString();
            lblKpiIngresosValor.Text = $"${ingresos:N2}";
        }

        private void DgvTableroOrdenes_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _ordenesTablero.Count) return;
            OrdenServicio ord = _ordenesTablero[e.RowIndex];
            DataGridViewRow fila = dgvTableroOrdenes.Rows[e.RowIndex];

            if (ord.Estatus == EstatusOrden.Cancelada)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else if (ord.Estatus == EstatusOrden.Finalizada)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else if (ord.Estatus == EstatusOrden.EnProceso)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(30, 64, 175);
            }
            else
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                fila.DefaultCellStyle.ForeColor = Color.FromArgb(133, 77, 14);
            }
        }

        private void DgvTableroOrdenes_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvTableroOrdenes.CurrentRow == null || dgvTableroOrdenes.CurrentRow.Index < 0 || dgvTableroOrdenes.CurrentRow.Index >= _ordenesTablero.Count)
            {
                rtbFichaInspeccion.Clear();
                return;
            }

            OrdenServicio ord = _ordenesTablero[dgvTableroOrdenes.CurrentRow.Index];
            List<DetalleOrden> detalles = _repoOrdenes.ObtenerDetallesPorOrden(ord.IdOrden);
            bool en = EsIngles();
            string estatusTxt = TraducirEstatus(ord.Estatus);
            string modalidadTxt = TraducirModalidad(ord.TipoServicio);

            var sb = new StringBuilder();
            sb.AppendLine($"========================================");
            sb.AppendLine($" FOLIO: {ord.Folio}");
            sb.AppendLine(en ? $" STATUS: {estatusTxt} | TIER: {modalidadTxt}" : $" ESTATUS: {estatusTxt} | MODALIDAD: {modalidadTxt}");
            sb.AppendLine($"========================================");
            sb.AppendLine(en ? $"Client     : {ord.NombreCliente}" : $"Cliente    : {ord.NombreCliente}");
            sb.AppendLine(en ? $"Asset      : {ord.EquipoResumen}" : $"Equipo     : {ord.EquipoResumen}");
            sb.AppendLine(en ? $"Specialist : {ord.NombreTecnico}" : $"Técnico    : {ord.NombreTecnico}");
            sb.AppendLine(en ? $"Schedule   : {ord.FechaHoraInicio:dd/MM/yyyy HH:mm} - {ord.FechaHoraFin:HH:mm}" : $"Horario    : {ord.FechaHoraInicio:dd/MM/yyyy HH:mm} - {ord.FechaHoraFin:HH:mm}");
            sb.AppendLine($"----------------------------------------");
            sb.AppendLine(en ? $"INITIAL DIAGNOSIS:" : $"DIAGNÓSTICO:");
            sb.AppendLine(TraducirDiagnosticoMuestra(ord.Diagnostico));
            sb.AppendLine($"----------------------------------------");
            sb.AppendLine(en ? $"APPLIED LINES ({detalles.Count}):" : $"PARTIDAS APLICADAS ({detalles.Count}):");
            foreach (DetalleOrden d in detalles)
            {
                string nombreItem = TraducirNombreCatalogo(d.CodigoSku, d.NombreItem);
                sb.AppendLine($" • [{d.CodigoSku}] {d.Cantidad}x {nombreItem}");
                sb.AppendLine($"   @ ${d.PrecioUnitario:N2} = ${d.SubtotalLinea:N2}");
            }
            sb.AppendLine($"----------------------------------------");
            sb.AppendLine(en ? $"Labor            : ${ord.SubtotalManoObra:N2}" : $"Mano de Obra     : ${ord.SubtotalManoObra:N2}");
            sb.AppendLine(en ? $"Spare Parts      : ${ord.SubtotalInsumos:N2}" : $"Refacciones      : ${ord.SubtotalInsumos:N2}");
            sb.AppendLine(en ? $"Polymorphic Adj. : ${ord.AjustePolimorfico:N2}" : $"Ajuste Polimórf. : ${ord.AjustePolimorfico:N2}");
            sb.AppendLine(en ? $"Discounts        : -${ord.DescuentoAplicado:N2}" : $"Descuentos       : -${ord.DescuentoAplicado:N2}");
            sb.AppendLine(en ? $"Tax ({_configuracion.TasaImpuestoPorcentaje:N0}%)        : ${ord.Impuesto:N2}" : $"Impuesto ({_configuracion.TasaImpuestoPorcentaje:N0}%)   : ${ord.Impuesto:N2}");
            sb.AppendLine(en ? $"NET TOTAL        : ${ord.Total:N2} {_configuracion.Moneda}" : $"TOTAL NETO       : ${ord.Total:N2} {_configuracion.Moneda}");

            rtbFichaInspeccion.Text = sb.ToString();
        }

        private void CambiarEstatusOrdenSeleccionada(EstatusOrden nuevo)
        {
            if (dgvTableroOrdenes.CurrentRow == null || dgvTableroOrdenes.CurrentRow.Index >= _ordenesTablero.Count)
            {
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgSeleccioneOrden, EsIngles() ? "Notice" : "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OrdenServicio ord = _ordenesTablero[dgvTableroOrdenes.CurrentRow.Index];
            if (ord.Estatus == EstatusOrden.Cancelada || ord.Estatus == EstatusOrden.Finalizada)
            {
                MessageBox.Show(EsIngles() ? "Completed or cancelled orders cannot change status." : "Las órdenes finalizadas o canceladas no pueden cambiar de estatus.", EsIngles() ? "Notice" : "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (ord.Estatus == nuevo) return;
            _repoOrdenes.CambiarEstatusTransaccional(ord.IdOrden, nuevo);
            RecargarTodosLosDatos();
        }

        private void BtnCancelarOrden_Click(object? sender, EventArgs e)
        {
            if (dgvTableroOrdenes.CurrentRow == null || dgvTableroOrdenes.CurrentRow.Index >= _ordenesTablero.Count)
            {
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgSeleccioneOrden, EsIngles() ? "Notice" : "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OrdenServicio ord = _ordenesTablero[dgvTableroOrdenes.CurrentRow.Index];
            if (ord.Estatus == EstatusOrden.Cancelada || ord.Estatus == EstatusOrden.Finalizada)
            {
                MessageBox.Show(EsIngles() ? "Completed or already cancelled orders cannot be cancelled." : "No es posible cancelar una orden que ya está finalizada o cancelada.", EsIngles() ? "Notice" : "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult confirm = MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgConfirmarCancelacion, EsIngles() ? "Confirm" : "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _repoOrdenes.CambiarEstatusTransaccional(ord.IdOrden, EstatusOrden.Cancelada);
                RecargarTodosLosDatos();
            }
        }

        private void BtnExportarCorteCsv_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = EsIngles() ? "CSV Files (*.csv)|*.csv" : "Archivos CSV (*.csv)|*.csv",
                FileName = $"Corte_Ordenes_Cerradas_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                int exportadas = _servicioCsv.ExportarOrdenesCerradasCsv(sfd.FileName, _ordenesTablero, _configuracion);
                MessageBox.Show(string.Format(_gestorIdioma.EtiquetasActuales.MsgExportacionExitosa, exportadas, sfd.FileName), "CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string FormatearMensajeAgendaLocalizado(ResultadoValidacionAgenda res, DateTime inicio, DateTime fin)
        {
            if (!EsIngles()) return res.MensajeDetalle;

            return res.CodigoMotivo switch
            {
                "OK" => $"Available slot ({inicio:HH:mm} - {fin:HH:mm}).",
                "FECHA_PASADA" => $"Cannot schedule appointments on dates earlier than {DateTime.Today:dd/MM/yyyy}.",
                "HORARIO_INVALIDO" => "End time must be strictly after start time.",
                "FUERA_DE_JORNADA" => $"Requested time slot ({inicio:HH:mm} - {fin:HH:mm}) is outside business hours ({_configuracion.HoraApertura} - {_configuracion.HoraCierre}).",
                "TRASLAPE" => res.HorarioSugeridoInicio.HasValue
                    ? $"Schedule conflict detected with an existing order. Next available slot today: {res.HorarioSugeridoInicio.Value:HH:mm} to {res.HorarioSugeridoFin!.Value:HH:mm}."
                    : "Schedule conflict detected. No available slots remain today.",
                _ => res.MensajeDetalle
            };
        }

        private void ActualizarAgendaTecnicoYValidar()
        {
            if (cmbTecnicoOrden.SelectedItem is not TecnicoEspecialista tec) return;

            DateTime fecha = dtpFechaAgenda.Value.Date;
            DateTime inicio = fecha.Add(dtpHoraInicio.Value.TimeOfDay);
            DateTime fin = inicio.AddMinutes((int)numDuracionMin.Value);

            List<OrdenServicio> citasDia = _repoOrdenes.ObtenerCitasActivasTecnicoPorFecha(tec.IdTecnico, fecha);
            var vistaCitas = new List<object>(citasDia.Count);
            foreach (OrdenServicio c in citasDia)
            {
                vistaCitas.Add(new
                {
                    c.Folio,
                    Inicio = c.FechaHoraInicio.ToString("HH:mm"),
                    Fin = c.FechaHoraFin.ToString("HH:mm"),
                    Cliente = c.NombreCliente,
                    Estatus = TraducirEstatus(c.Estatus)
                });
            }
            dgvAgendaTecnico.DataSource = vistaCitas;
            AplicarEncabezadosTabla(dgvAgendaTecnico, EsIngles()
                ? new List<string> { "Folio", "Start", "End", "Client", "Status" }
                : new List<string> { "Folio", "Inicio", "Fin", "Cliente", "Estatus" },
                new[] { 145, 65, 65, 175, 95 });

            ResultadoValidacionAgenda res = _validadorAgenda.ValidarIntervalo(inicio, fin, citasDia, _configuracion, DateTime.Today);
            lblEstadoAgenda.Text = FormatearMensajeAgendaLocalizado(res, inicio, fin);
            lblEstadoAgenda.ForeColor = res.EsValido ? Color.FromArgb(22, 163, 74) : Color.FromArgb(185, 28, 28);
        }

        private void BtnAgregarPartida_Click(object? sender, EventArgs e)
        {
            if (cmbPartidaItem.SelectedItem is not ItemCatalogo item) return;
            int cant = (int)numCantidadPartida.Value;

            DetalleOrden? existente = null;
            foreach (DetalleOrden det in _partidasEnCaptura)
            {
                if (det.IdItem == item.IdItem) { existente = det; break; }
            }

            if (existente != null)
            {
                existente.Cantidad += cant;
            }
            else
            {
                _partidasEnCaptura.Add(new DetalleOrden
                {
                    IdItem = item.IdItem,
                    CodigoSku = item.CodigoSku,
                    TipoItem = item.Tipo,
                    NombreItem = item.Nombre,
                    Cantidad = cant,
                    PrecioUnitario = item.PrecioUnitario
                });
            }

            _ordenEnCapturaModificada = true;
            RefrescarGridPartidas();
            RecalcularDesgloseOrdenEnVivo();
        }

        private void BtnQuitarPartida_Click(object? sender, EventArgs e)
        {
            if (dgvPartidasOrden.CurrentRow == null || dgvPartidasOrden.CurrentRow.Index >= _partidasEnCaptura.Count) return;
            _partidasEnCaptura.RemoveAt(dgvPartidasOrden.CurrentRow.Index);
            _ordenEnCapturaModificada = true;
            RefrescarGridPartidas();
            RecalcularDesgloseOrdenEnVivo();
        }

        private void RefrescarGridPartidas()
        {
            var vista = new List<object>(_partidasEnCaptura.Count);
            foreach (DetalleOrden d in _partidasEnCaptura)
            {
                vista.Add(new
                {
                    SKU = d.CodigoSku,
                    Tipo = TraducirTipoItem(d.TipoItem),
                    Concepto = TraducirNombreCatalogo(d.CodigoSku, d.NombreItem),
                    Cantidad = d.Cantidad,
                    PrecioUnit = $"${d.PrecioUnitario:N2}",
                    Subtotal = $"${d.SubtotalLinea:N2}"
                });
            }
            dgvPartidasOrden.DataSource = vista;
            AplicarEncabezadosTabla(dgvPartidasOrden, _gestorIdioma.EtiquetasActuales.ColumnasPartidas, new[] { 105, 85, 250, 55, 95, 95 });
        }

        private DesgloseCostoOrden? RecalcularDesgloseOrdenEnVivo()
        {
            NivelMembresiaCliente membresia = (cmbClienteOrden.SelectedItem is Cliente cli)
                ? cli.NivelMembresia
                : NivelMembresiaCliente.General;
            TipoServicioOrden modalidad = ObtenerModalidadSeleccionada();
            DateTime inicio = dtpFechaAgenda.Value.Date.Add(dtpHoraInicio.Value.TimeOfDay);

            ServicioSoporteBase motor = FabricaServicioSoporte.Crear(modalidad);
            DesgloseCostoOrden desglose = motor.CalcularCosto(_partidasEnCaptura, membresia, inicio, _configuracion);

            bool en = EsIngles();
            string modTxt = TraducirModalidad(modalidad);
            string memTxt = TraducirMembresia(membresia);
            string reglaTxt = desglose.DescripcionRegla;
            if (en)
            {
                reglaTxt = reglaTxt
                    .Replace("Tarifa Estándar", "Standard Tier")
                    .Replace("Membresía", "Membership")
                    .Replace("Póliza de Garantía", "Warranty Policy")
                    .Replace("M.O. cubierta", "Labor covered")
                    .Replace("Apoyo 20% refacciones", "20% spare parts support")
                    .Replace("Horario Crítico Cierre", "Near-Closing Critical Hour")
                    .Replace("Desc. volumen insumos", "Parts volume discount");
            }

            var sb = new StringBuilder();
            sb.AppendLine(en ? $"Active Tier      : {modTxt}" : $"Modalidad Activa : {modTxt}");
            sb.AppendLine(en ? $"Client Tier      : {memTxt}" : $"Membresía Cliente: {memTxt}");
            sb.AppendLine($"------------------------------------------");
            sb.AppendLine(en ? $"Labor            : ${desglose.SubtotalManoObra:N2}" : $"Mano de Obra     : ${desglose.SubtotalManoObra:N2}");
            sb.AppendLine(en ? $"Spare Parts      : ${desglose.SubtotalInsumos:N2}" : $"Insumos/Refacc.  : ${desglose.SubtotalInsumos:N2}");
            sb.AppendLine(en ? $"Polymorphic Adj. : ${desglose.RecargoPolimorfico:N2}" : $"Ajuste Polimórf. : ${desglose.RecargoPolimorfico:N2}");
            sb.AppendLine(en ? $"Volume Discount  : -${desglose.DescuentoEscalonadoInsumos:N2}" : $"Desc. Volumen    : -${desglose.DescuentoEscalonadoInsumos:N2}");
            sb.AppendLine(en ? $"Extra Discount   : -${desglose.DescuentoMembresiaOGarantia:N2}" : $"Desc. Adicional  : -${desglose.DescuentoMembresiaOGarantia:N2}");
            sb.AppendLine(en ? $"Taxable Base     : ${desglose.BaseGravable:N2}" : $"Base Gravable    : ${desglose.BaseGravable:N2}");
            sb.AppendLine(en ? $"Tax ({_configuracion.TasaImpuestoPorcentaje:N1}%)      : ${desglose.MontoImpuesto:N2}" : $"Impuesto ({_configuracion.TasaImpuestoPorcentaje:N1}%) : ${desglose.MontoImpuesto:N2}");
            sb.AppendLine(en ? $"NET TOTAL        : ${desglose.TotalFinal:N2} {_configuracion.Moneda}" : $"TOTAL NETO       : ${desglose.TotalFinal:N2} {_configuracion.Moneda}");
            sb.AppendLine($"------------------------------------------");
            sb.AppendLine(reglaTxt);

            rtbResumenFinanciero.Text = sb.ToString();
            return desglose;
        }

        private void BtnAgendarOrden_Click(object? sender, EventArgs e)
        {
            EtiquetasIdioma et = _gestorIdioma.EtiquetasActuales;
            string tituloVal = EsIngles() ? "Validation" : "Validación";
            string tituloAgenda = EsIngles() ? "Schedule" : "Agenda";
            string tituloOrden = EsIngles() ? "Service Order" : "Orden";

            if (cmbClienteOrden.SelectedItem is not Cliente cli ||
                cmbEquipoOrden.SelectedItem is not EquipoComputo eq ||
                cmbTecnicoOrden.SelectedItem is not TecnicoEspecialista tec)
            {
                MessageBox.Show(et.MsgValidacionCampos, tituloVal, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_partidasEnCaptura.Count == 0)
            {
                MessageBox.Show(et.MsgSinPartidas, tituloVal, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime inicio = dtpFechaAgenda.Value.Date.Add(dtpHoraInicio.Value.TimeOfDay);
            DateTime fin = inicio.AddMinutes((int)numDuracionMin.Value);
            List<OrdenServicio> citasDia = _repoOrdenes.ObtenerCitasActivasTecnicoPorFecha(tec.IdTecnico, inicio.Date);
            ResultadoValidacionAgenda validacion = _validadorAgenda.ValidarIntervalo(inicio, fin, citasDia, _configuracion, DateTime.Today);

            if (!validacion.EsValido)
            {
                string msgDet = FormatearMensajeAgendaLocalizado(validacion, inicio, fin);
                MessageBox.Show(string.Format(et.MsgTraslapeDetectado, msgDet), tituloAgenda, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DesgloseCostoOrden desglose = RecalcularDesgloseOrdenEnVivo()!;
            var nuevaOrden = new OrdenServicio
            {
                Folio = $"ORD-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}",
                IdCliente = cli.IdCliente,
                IdEquipo = eq.IdEquipo,
                IdTecnico = tec.IdTecnico,
                TipoServicio = ObtenerModalidadSeleccionada(),
                FechaHoraInicio = inicio,
                FechaHoraFin = fin,
                Diagnostico = string.IsNullOrWhiteSpace(txtDiagnostico.Text)
                    ? (EsIngles() ? "General inspection requested at front desk." : "Revisión general solicitada en recepción.")
                    : txtDiagnostico.Text.Trim(),
                Estatus = EstatusOrden.Pendiente,
                SubtotalManoObra = desglose.SubtotalManoObra,
                SubtotalInsumos = desglose.SubtotalInsumos,
                AjustePolimorfico = desglose.RecargoPolimorfico,
                DescuentoAplicado = desglose.DescuentoEscalonadoInsumos + desglose.DescuentoMembresiaOGarantia,
                Impuesto = desglose.MontoImpuesto,
                Total = desglose.TotalFinal,
                Detalles = new List<DetalleOrden>(_partidasEnCaptura)
            };

            try
            {
                _repoOrdenes.CrearOrdenTransaccional(nuevaOrden);
                _partidasEnCaptura.Clear();
                txtDiagnostico.Clear();
                _ordenEnCapturaModificada = false;
                RefrescarGridPartidas();
                RecargarTodosLosDatos();
                MessageBox.Show(string.Format(et.MsgOrdenCreada, nuevaOrden.Folio, nuevaOrden.Total, _configuracion.Moneda), tituloOrden, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReprogramarOrden_Click(object? sender, EventArgs e)
        {
            EtiquetasIdioma et = _gestorIdioma.EtiquetasActuales;
            string tituloAgenda = EsIngles() ? "Schedule" : "Agenda";
            if (dgvTableroOrdenes.CurrentRow == null || dgvTableroOrdenes.CurrentRow.Index >= _ordenesTablero.Count)
            {
                MessageBox.Show(et.MsgSeleccioneOrden, EsIngles() ? "Notice" : "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbTecnicoOrden.SelectedItem is not TecnicoEspecialista tec) return;

            OrdenServicio ord = _ordenesTablero[dgvTableroOrdenes.CurrentRow.Index];
            DateTime inicio = dtpFechaAgenda.Value.Date.Add(dtpHoraInicio.Value.TimeOfDay);
            DateTime fin = inicio.AddMinutes((int)numDuracionMin.Value);

            List<OrdenServicio> citasDia = _repoOrdenes.ObtenerCitasActivasTecnicoPorFecha(tec.IdTecnico, inicio.Date, ord.IdOrden);
            ResultadoValidacionAgenda validacion = _validadorAgenda.ValidarIntervalo(inicio, fin, citasDia, _configuracion, DateTime.Today);

            if (!validacion.EsValido)
            {
                string msgDet = FormatearMensajeAgendaLocalizado(validacion, inicio, fin);
                MessageBox.Show(string.Format(et.MsgTraslapeDetectado, msgDet), tituloAgenda, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repoOrdenes.ReprogramarOrden(ord.IdOrden, tec.IdTecnico, inicio, fin);
            RecargarTodosLosDatos();
            MessageBox.Show($"{ord.Folio} -> {inicio:dd/MM/yyyy HH:mm} - {fin:HH:mm}", tituloAgenda, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CargarClientes()
        {
            _clientesActuales = _repoClientes.BuscarClientes(txtBuscarCliente.Text);
            var vista = new List<object>(_clientesActuales.Count);
            bool en = EsIngles();
            foreach (Cliente c in _clientesActuales)
            {
                vista.Add(new
                {
                    ID = c.IdCliente,
                    Nombre = c.NombreCompleto,
                    RFC = c.Rfc,
                    Telefono = c.Telefono,
                    Correo = c.Correo,
                    Membresia = TraducirMembresia(c.NivelMembresia),
                    Activo = c.Activo ? (en ? "Yes" : "Sí") : "No"
                });
            }
            dgvClientes.DataSource = vista;
            AplicarEncabezadosTabla(dgvClientes, _gestorIdioma.EtiquetasActuales.ColumnasClientes, new[] { 45, 200, 125, 115, 185, 115, 60 });
        }

        private void DgvClientes_SelectionChanged(object? sender, EventArgs e)
        {
            errValidacion.Clear();
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index < 0 || dgvClientes.CurrentRow.Index >= _clientesActuales.Count)
                return;

            Cliente c = _clientesActuales[dgvClientes.CurrentRow.Index];
            txtNombreCliente.Text = c.NombreCompleto;
            txtRfcCliente.Text = c.Rfc;
            txtTelefonoCliente.Text = c.Telefono;
            txtCorreoCliente.Text = c.Correo;
            _actualizandoCombosTraducidos = true;
            cmbMembresiaCliente.SelectedIndex = (int)c.NivelMembresia;
            _actualizandoCombosTraducidos = false;
            chkClienteActivo.Checked = c.Activo;

            CargarEquiposCliente(c.IdCliente);
        }

        private void CargarEquiposCliente(int idCliente)
        {
            _equiposClienteActual = _repoClientes.ObtenerEquiposPorCliente(idCliente);
            var vista = new List<object>(_equiposClienteActual.Count);
            bool en = EsIngles();
            foreach (EquipoComputo eq in _equiposClienteActual)
            {
                vista.Add(new
                {
                    ID = eq.IdEquipo,
                    Tipo = TraducirTipoEquipoTexto(eq.TipoEquipo),
                    Marca = eq.Marca,
                    Modelo = eq.Modelo,
                    Serie = eq.NumeroSerie,
                    Especificaciones = eq.Especificaciones,
                    Activo = eq.Activo ? (en ? "Yes" : "Sí") : "No"
                });
            }
            dgvEquipos.DataSource = vista;
            AplicarEncabezadosTabla(dgvEquipos, _gestorIdioma.EtiquetasActuales.ColumnasEquipos, new[] { 45, 100, 95, 130, 135, 225, 60 });
        }

        private void DgvEquipos_SelectionChanged(object? sender, EventArgs e)
        {
            errValidacion.Clear();
            if (dgvEquipos.CurrentRow == null || dgvEquipos.CurrentRow.Index < 0 || dgvEquipos.CurrentRow.Index >= _equiposClienteActual.Count)
                return;

            EquipoComputo eq = _equiposClienteActual[dgvEquipos.CurrentRow.Index];
            int idxEq = Array.IndexOf(_tiposEquipoCanonicos, eq.TipoEquipo);
            cmbTipoEquipo.SelectedIndex = idxEq >= 0 ? idxEq : 0;
            txtMarcaEquipo.Text = eq.Marca;
            txtModeloEquipo.Text = eq.Modelo;
            txtSerieEquipo.Text = eq.NumeroSerie;
            txtEspecEquipo.Text = eq.Especificaciones;
        }

        private void TxtTelefonoCliente_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private bool ValidarFormularioCliente()
        {
            errValidacion.Clear();
            bool en = EsIngles();
            bool valido = true;
            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text))
            {
                errValidacion.SetError(txtNombreCliente, en ? "Required" : "Requerido");
                valido = false;
            }
            string rfc = txtRfcCliente.Text.Trim();
            if (string.IsNullOrWhiteSpace(rfc) || rfc.Length < 12 || rfc.Length > 13)
            {
                errValidacion.SetError(txtRfcCliente, en ? "Invalid Tax ID (12-13 chars)" : "RFC inválido (12-13 caracteres)");
                valido = false;
            }
            string tel = txtTelefonoCliente.Text.Trim();
            int digitos = 0;
            foreach (char ch in tel)
            {
                if (char.IsDigit(ch)) digitos++;
            }
            if (digitos < 10 || digitos > 15 || tel.Length > 25)
            {
                errValidacion.SetError(txtTelefonoCliente, en ? "Invalid phone (10-15 digits)" : "Teléfono inválido (10-15 dígitos)");
                valido = false;
            }
            string correo = txtCorreoCliente.Text.Trim();
            int idxAt = correo.IndexOf('@');
            bool correoValido = !string.IsNullOrWhiteSpace(correo)
                && !correo.Contains(' ')
                && idxAt > 0
                && correo.LastIndexOf('@') == idxAt
                && correo.IndexOf('.', idxAt + 2) > idxAt + 1
                && !correo.EndsWith(".");
            if (!correoValido)
            {
                errValidacion.SetError(txtCorreoCliente, en ? "Invalid email" : "Correo inválido");
                valido = false;
            }
            return valido;
        }

        private void BtnGuardarCliente_Click(object? sender, EventArgs e)
        {
            if (!ValidarFormularioCliente())
            {
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgValidacionCampos, EsIngles() ? "Validation" : "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var cli = new Cliente
                {
                    NombreCompleto = txtNombreCliente.Text.Trim(),
                    Rfc = txtRfcCliente.Text.Trim(),
                    Telefono = txtTelefonoCliente.Text.Trim(),
                    Correo = txtCorreoCliente.Text.Trim(),
                    NivelMembresia = ObtenerMembresiaSeleccionada(),
                    Activo = chkClienteActivo.Checked
                };
                _repoClientes.InsertarCliente(cli);
                RecargarTodosLosDatos();
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgClienteGuardado, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error #{ex.Number}: {ex.Message}", "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizarCliente_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index >= _clientesActuales.Count) return;
            if (!ValidarFormularioCliente()) return;

            try
            {
                Cliente sel = _clientesActuales[dgvClientes.CurrentRow.Index];
                sel.NombreCompleto = txtNombreCliente.Text.Trim();
                sel.Rfc = txtRfcCliente.Text.Trim();
                sel.Telefono = txtTelefonoCliente.Text.Trim();
                sel.Correo = txtCorreoCliente.Text.Trim();
                sel.NivelMembresia = ObtenerMembresiaSeleccionada();
                sel.Activo = chkClienteActivo.Checked;
                _repoClientes.ActualizarCliente(sel);
                RecargarTodosLosDatos();
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgClienteGuardado, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error #{ex.Number}: {ex.Message}", "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarCliente_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index >= _clientesActuales.Count) return;
            if (MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgConfirmarEliminacion, EsIngles() ? "Confirm" : "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Cliente sel = _clientesActuales[dgvClientes.CurrentRow.Index];
                bool eliminadoFisico = _repoClientes.DarDeBajaCliente(sel.IdCliente);
                RecargarTodosLosDatos();
                bool en = EsIngles();
                string msg = eliminadoFisico
                    ? (en ? "Client permanently deleted (no linked orders or assets)." : "Cliente eliminado permanentemente (sin historial de órdenes ni equipos).")
                    : (en ? "Client has linked history in SQL Server; logical deactivation (Active = No) was applied to preserve referential integrity." : "El cliente tiene historial en SQL Server; se aplicó baja lógica (Activo = No) para preservar la integridad referencial.");
                MessageBox.Show(msg, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LimpiarFormularioCliente()
        {
            errValidacion.Clear();
            txtNombreCliente.Clear();
            txtRfcCliente.Clear();
            txtTelefonoCliente.Clear();
            txtCorreoCliente.Clear();
            cmbMembresiaCliente.SelectedIndex = 0;
            chkClienteActivo.Checked = true;
        }

        private void BtnGuardarEquipo_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index >= _clientesActuales.Count) return;
            errValidacion.Clear();
            bool en = EsIngles();
            bool eqValido = true;
            if (string.IsNullOrWhiteSpace(txtMarcaEquipo.Text))
            {
                errValidacion.SetError(txtMarcaEquipo, en ? "Required" : "Requerido");
                eqValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtSerieEquipo.Text))
            {
                errValidacion.SetError(txtSerieEquipo, en ? "Required" : "Requerido");
                eqValido = false;
            }
            if (!eqValido)
            {
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgValidacionCampos, en ? "Validation" : "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Cliente cli = _clientesActuales[dgvClientes.CurrentRow.Index];
                var eq = new EquipoComputo
                {
                    IdCliente = cli.IdCliente,
                    TipoEquipo = ObtenerTipoEquipoCanonicoSeleccionado(),
                    Marca = txtMarcaEquipo.Text.Trim(),
                    Modelo = txtModeloEquipo.Text.Trim(),
                    NumeroSerie = txtSerieEquipo.Text.Trim(),
                    Especificaciones = txtEspecEquipo.Text.Trim(),
                    Activo = true
                };
                _repoClientes.InsertarEquipo(eq);
                CargarEquiposCliente(cli.IdCliente);
                CargarCombosOrdenes();
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgEquipoGuardado, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error #{ex.Number}: {ex.Message}", "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizarEquipo_Click(object? sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow == null || dgvEquipos.CurrentRow.Index >= _equiposClienteActual.Count) return;
            try
            {
                EquipoComputo eq = _equiposClienteActual[dgvEquipos.CurrentRow.Index];
                eq.TipoEquipo = ObtenerTipoEquipoCanonicoSeleccionado();
                eq.Marca = txtMarcaEquipo.Text.Trim();
                eq.Modelo = txtModeloEquipo.Text.Trim();
                eq.NumeroSerie = txtSerieEquipo.Text.Trim();
                eq.Especificaciones = txtEspecEquipo.Text.Trim();
                _repoClientes.ActualizarEquipo(eq);
                CargarEquiposCliente(eq.IdCliente);
                CargarCombosOrdenes();
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgEquipoGuardado, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error #{ex.Number}: {ex.Message}", "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarEquipo_Click(object? sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow == null || dgvEquipos.CurrentRow.Index >= _equiposClienteActual.Count) return;
            if (MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgConfirmarEliminacion, EsIngles() ? "Confirm" : "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                EquipoComputo eq = _equiposClienteActual[dgvEquipos.CurrentRow.Index];
                bool eliminadoFisico = _repoClientes.DarDeBajaEquipo(eq.IdEquipo);
                CargarEquiposCliente(eq.IdCliente);
                CargarCombosOrdenes();
                bool en = EsIngles();
                string msg = eliminadoFisico
                    ? (en ? "Asset permanently deleted (no linked order history)." : "Equipo eliminado permanentemente (sin historial de órdenes).")
                    : (en ? "Asset has linked order history in SQL Server; logical deactivation (Active = No) was applied to preserve referential integrity." : "El equipo cuenta con historial de órdenes en SQL Server; se aplicó baja lógica (Activo = No) para preservar la integridad referencial.");
                MessageBox.Show(msg, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CargarCatalogoSql()
        {
            _catalogoActual = _repoCatalogo.ObtenerCatalogo(txtBuscarCatalogo.Text);
            var vista = new List<object>(_catalogoActual.Count);
            foreach (ItemCatalogo item in _catalogoActual)
            {
                vista.Add(new
                {
                    SKU = item.CodigoSku,
                    Tipo = TraducirTipoItem(item.Tipo),
                    Nombre = TraducirNombreCatalogo(item.CodigoSku, item.Nombre),
                    Precio = $"${item.PrecioUnitario:N2}",
                    Stock = item.Stock,
                    StockMin = item.StockMinimo
                });
            }
            dgvCatalogoSql.DataSource = vista;
            AplicarEncabezadosTabla(dgvCatalogoSql, _gestorIdioma.EtiquetasActuales.ColumnasCatalogo, new[] { 130, 110, 480, 150, 140, 150 });
        }

        private void BtnCargarCsvMuestra_Click(object? sender, EventArgs e)
        {
            string csvMuestra = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Muestras", "catalogo_insumos_ti_lote.csv");
            EjecutarAuditoriaCsv(csvMuestra, mostrarDialogo: true);
        }

        private void BtnSeleccionarCsv_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = EsIngles() ? "CSV Files (*.csv)|*.csv|All (*.*)|*.*" : "Archivos CSV (*.csv)|*.csv|Todos (*.*)|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                EjecutarAuditoriaCsv(ofd.FileName, mostrarDialogo: true);
            }
        }

        private void EjecutarAuditoriaCsv(string rutaCsv, bool mostrarDialogo)
        {
            _rutaUltimoCsvAuditado = rutaCsv;
            Dictionary<string, decimal> mapaBd = _repoCatalogo.ObtenerMapaPreciosPorSku();
            _auditoriaCsvActual = _servicioCsv.AuditarYSanitizarCsv(rutaCsv, mapaBd);
            RenderizarPreviewCsv();

            if (mostrarDialogo)
            {
                MessageBox.Show(string.Format(
                    _gestorIdioma.EtiquetasActuales.MsgCsvAuditado,
                    _auditoriaCsvActual.ItemsValidos.Count,
                    _auditoriaCsvActual.ErroresBitacora.Count,
                    _auditoriaCsvActual.DuplicadosEnCsvDetectados), EsIngles() ? "CSV Audit" : "Auditoría CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void RenderizarPreviewCsv()
        {
            if (_auditoriaCsvActual == null) return;
            bool en = EsIngles();
            var vista = new List<object>(_auditoriaCsvActual.ItemsValidos.Count);
            foreach (ItemCsvReconciliado item in _auditoriaCsvActual.ItemsValidos)
            {
                vista.Add(new
                {
                    SKU = item.CodigoSku,
                    Tipo = TraducirTipoItemTexto(item.Tipo),
                    Nombre = TraducirNombreCatalogo(item.CodigoSku, item.Nombre),
                    PrecioCsv = $"${item.PrecioNuevo:N2}",
                    PrecioBd = item.PrecioAnteriorBd.HasValue ? $"${item.PrecioAnteriorBd.Value:N2}" : (en ? "(New)" : "(Nuevo)"),
                    Stock = item.Stock,
                    Accion = TraducirAccionCsv(item.Accion),
                    Duplicado = item.FusionadoPorDuplicadoCsv ? (en ? "Yes (Merged)" : "Sí (Fusionado)") : "No"
                });
            }
            dgvPreviewCsv.DataSource = vista;
            AplicarEncabezadosTabla(dgvPreviewCsv, _gestorIdioma.EtiquetasActuales.ColumnasPreviewCsv, new[] { 115, 90, 230, 90, 90, 65, 135, 110 });

            var sbLog = new StringBuilder();
            sbLog.AppendLine(en ? $"File: {Path.GetFileName(_rutaUltimoCsvAuditado)}" : $"Archivo: {Path.GetFileName(_rutaUltimoCsvAuditado)}");
            sbLog.AppendLine(en
                ? $"Valid items: {_auditoriaCsvActual.ItemsValidos.Count} | Merged duplicates: {_auditoriaCsvActual.DuplicadosEnCsvDetectados}"
                : $"Válidos: {_auditoriaCsvActual.ItemsValidos.Count} | Duplicados fusionados: {_auditoriaCsvActual.DuplicadosEnCsvDetectados}");
            sbLog.AppendLine(en
                ? $"Errors found: {_auditoriaCsvActual.ErroresBitacora.Count}"
                : $"Errores encontrados: {_auditoriaCsvActual.ErroresBitacora.Count}");
            sbLog.AppendLine("------------------------------------------");
            foreach (ErrorLineaCsv err in _auditoriaCsvActual.ErroresBitacora)
            {
                string motivoLocalizado = TraducirMotivoErrorCsv(err.MotivoError);
                sbLog.AppendLine(en ? $"[Line {err.NumeroLinea}] {motivoLocalizado}" : $"[Línea {err.NumeroLinea}] {motivoLocalizado}");
                sbLog.AppendLine(en ? $"   Raw: {err.ContenidoOriginal}" : $"   Crudo: {err.ContenidoOriginal}");
            }
            rtbBitacoraCsv.Text = sbLog.ToString();
        }

        private void DgvPreviewCsv_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (_auditoriaCsvActual == null || e.RowIndex < 0 || e.RowIndex >= _auditoriaCsvActual.ItemsValidos.Count) return;
            ItemCsvReconciliado item = _auditoriaCsvActual.ItemsValidos[e.RowIndex];
            DataGridViewRow fila = dgvPreviewCsv.Rows[e.RowIndex];

            if (item.FusionadoPorDuplicadoCsv)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
            }
            else if (item.Accion == AccionReconciliacionCsv.InsertarNuevo)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
            }
            else
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
            }
        }

        private void BtnSincronizarCsvSql_Click(object? sender, EventArgs e)
        {
            if (_auditoriaCsvActual == null || _auditoriaCsvActual.ItemsValidos.Count == 0) return;

            (int insertados, int actualizados) = _repoCatalogo.SincronizarCatalogoTransaccional(_auditoriaCsvActual.ItemsValidos);
            RecargarTodosLosDatos();
            MessageBox.Show(string.Format(_gestorIdioma.EtiquetasActuales.MsgCsvSincronizado, insertados, actualizados), "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CargarPanelConfiguracionDesdeObjeto()
        {
            txtConfigNombre.Text = _configuracion.NombreComercial;
            numConfigIva.Value = _configuracion.TasaImpuestoPorcentaje;
            txtConfigApertura.Text = _configuracion.HoraApertura;
            txtConfigCierre.Text = _configuracion.HoraCierre;
            cmbConfigMoneda.SelectedItem = _configuracion.Moneda;
            cmbConfigIdiomaDef.SelectedItem = _configuracion.IdiomaPorDefecto;
            numConfigRecargoExpress.Value = _configuracion.PorcentajeRecargoExpress;
            numConfigCoberturaGarantia.Value = _configuracion.PorcentajeCoberturaGarantiaManoObra;
            txtConfigCadenaSql.Text = _configuracion.CadenaConexionSql;
        }

        private void BtnProbarConexion_Click(object? sender, EventArgs e)
        {
            try
            {
                var provPrueba = new ProveedorConexionSql(txtConfigCadenaSql.Text.Trim());
                string info = provPrueba.ProbarConexion();
                MessageBox.Show(string.Format(_gestorIdioma.EtiquetasActuales.MsgConexionExitosa, info), "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardarConfigJson_Click(object? sender, EventArgs e)
        {
            try
            {
                var nueva = new ConfiguracionNegocio
                {
                    NombreComercial = txtConfigNombre.Text.Trim(),
                    TasaImpuestoPorcentaje = numConfigIva.Value,
                    HoraApertura = txtConfigApertura.Text.Trim(),
                    HoraCierre = txtConfigCierre.Text.Trim(),
                    Moneda = cmbConfigMoneda.SelectedItem?.ToString() ?? "MXN",
                    IdiomaPorDefecto = cmbConfigIdiomaDef.SelectedItem?.ToString() ?? "Español",
                    PorcentajeRecargoExpress = numConfigRecargoExpress.Value,
                    PorcentajeCoberturaGarantiaManoObra = numConfigCoberturaGarantia.Value,
                    CadenaConexionSql = txtConfigCadenaSql.Text.Trim()
                };
                _servicioConfig.Guardar(nueva);
                MessageBox.Show(_gestorIdioma.EtiquetasActuales.MsgConfigGuardada, "JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "JSON", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
