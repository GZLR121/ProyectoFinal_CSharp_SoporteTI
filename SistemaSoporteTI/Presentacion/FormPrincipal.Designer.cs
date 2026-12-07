// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaSoporteTI.Presentacion
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer? components = null;

        private MenuStrip mnuPrincipal = null!;
        private ToolStripMenuItem mnuArchivo = null!;
        private ToolStripMenuItem mnuSalir = null!;
        private ToolStripMenuItem mnuModulos = null!;
        private ToolStripMenuItem mnuRecargarBd = null!;
        private ToolStripMenuItem mnuExportarCorte = null!;
        private ToolStripMenuItem mnuAyuda = null!;
        private ToolStripMenuItem mnuAcercaDe = null!;

        private Panel pnlBannerSuperior = null!;
        private Label lblTituloNegocio = null!;
        private Label lblInfoOperativa = null!;
        private Label lblIdiomaSelector = null!;
        private ComboBox cmbIdioma = null!;

        private TabControl tabPrincipal = null!;
        private TabPage tabTablero = null!;
        private TabPage tabOrdenes = null!;
        private TabPage tabClientes = null!;
        private TabPage tabCatalogo = null!;
        private TabPage tabConfiguracion = null!;

        // Tablero de Auditoría
        private Label lblKpiPendientesTitulo = null!;
        private Label lblKpiPendientesValor = null!;
        private Label lblKpiEnProcesoTitulo = null!;
        private Label lblKpiEnProcesoValor = null!;
        private Label lblKpiFinalizadasTitulo = null!;
        private Label lblKpiFinalizadasValor = null!;
        private Label lblKpiIngresosTitulo = null!;
        private Label lblKpiIngresosValor = null!;
        private Label lblFiltroEstatus = null!;
        private ComboBox cmbFiltroEstatus = null!;
        private Label lblBuscarTablero = null!;
        private TextBox txtBuscarTablero = null!;
        private DataGridView dgvTableroOrdenes = null!;
        private Button btnIniciarProceso = null!;
        private Button btnFinalizarOrden = null!;
        private Button btnCancelarOrden = null!;
        private Button btnExportarCorteCsv = null!;
        private GroupBox grpInspeccionDetalle = null!;
        private RichTextBox rtbFichaInspeccion = null!;

        // Órdenes y Agenda
        private GroupBox grpNuevaOrden = null!;
        private Label lblClienteOrden = null!;
        private ComboBox cmbClienteOrden = null!;
        private Label lblEquipoOrden = null!;
        private ComboBox cmbEquipoOrden = null!;
        private Label lblTecnicoOrden = null!;
        private ComboBox cmbTecnicoOrden = null!;
        private Label lblTipoServicioOrden = null!;
        private ComboBox cmbTipoServicioOrden = null!;
        private Label lblFechaAgenda = null!;
        private DateTimePicker dtpFechaAgenda = null!;
        private Label lblHoraInicio = null!;
        private DateTimePicker dtpHoraInicio = null!;
        private Label lblDuracionMin = null!;
        private NumericUpDown numDuracionMin = null!;
        private Label lblDiagnostico = null!;
        private TextBox txtDiagnostico = null!;
        private Label lblPartidaItem = null!;
        private ComboBox cmbPartidaItem = null!;
        private Label lblCantidadPartida = null!;
        private NumericUpDown numCantidadPartida = null!;
        private Button btnAgregarPartida = null!;
        private Button btnQuitarPartida = null!;
        private DataGridView dgvPartidasOrden = null!;
        private Button btnAgendarOrden = null!;
        private Button btnReprogramarOrden = null!;
        private GroupBox grpAgendaTecnico = null!;
        private DataGridView dgvAgendaTecnico = null!;
        private Label lblEstadoAgenda = null!;
        private GroupBox grpResumenFinanciero = null!;
        private RichTextBox rtbResumenFinanciero = null!;

        // Clientes y Equipos
        private GroupBox grpClientes = null!;
        private Label lblBuscarCliente = null!;
        private TextBox txtBuscarCliente = null!;
        private DataGridView dgvClientes = null!;
        private Label lblNombreCliente = null!;
        private TextBox txtNombreCliente = null!;
        private Label lblRfcCliente = null!;
        private TextBox txtRfcCliente = null!;
        private Label lblTelefonoCliente = null!;
        private TextBox txtTelefonoCliente = null!;
        private Label lblCorreoCliente = null!;
        private TextBox txtCorreoCliente = null!;
        private Label lblMembresiaCliente = null!;
        private ComboBox cmbMembresiaCliente = null!;
        private CheckBox chkClienteActivo = null!;
        private Button btnGuardarCliente = null!;
        private Button btnActualizarCliente = null!;
        private Button btnEliminarCliente = null!;
        private Button btnLimpiarCliente = null!;
        private GroupBox grpEquipos = null!;
        private DataGridView dgvEquipos = null!;
        private Label lblTipoEquipo = null!;
        private ComboBox cmbTipoEquipo = null!;
        private Label lblMarcaEquipo = null!;
        private TextBox txtMarcaEquipo = null!;
        private Label lblModeloEquipo = null!;
        private TextBox txtModeloEquipo = null!;
        private Label lblSerieEquipo = null!;
        private TextBox txtSerieEquipo = null!;
        private Label lblEspecEquipo = null!;
        private TextBox txtEspecEquipo = null!;
        private Button btnGuardarEquipo = null!;
        private Button btnActualizarEquipo = null!;
        private Button btnEliminarEquipo = null!;
        private ErrorProvider errValidacion = null!;

        // Catálogo CSV
        private GroupBox grpCatalogoSql = null!;
        private Label lblBuscarCatalogo = null!;
        private TextBox txtBuscarCatalogo = null!;
        private DataGridView dgvCatalogoSql = null!;
        private GroupBox grpImportadorCsv = null!;
        private Button btnCargarCsvMuestra = null!;
        private Button btnSeleccionarCsv = null!;
        private Button btnSincronizarCsvSql = null!;
        private DataGridView dgvPreviewCsv = null!;
        private Label lblBitacoraCsv = null!;
        private RichTextBox rtbBitacoraCsv = null!;

        // Configuración JSON
        private GroupBox grpConfigJson = null!;
        private Label lblConfigNombre = null!;
        private TextBox txtConfigNombre = null!;
        private Label lblConfigIva = null!;
        private NumericUpDown numConfigIva = null!;
        private Label lblConfigApertura = null!;
        private TextBox txtConfigApertura = null!;
        private Label lblConfigCierre = null!;
        private TextBox txtConfigCierre = null!;
        private Label lblConfigMoneda = null!;
        private ComboBox cmbConfigMoneda = null!;
        private Label lblConfigIdiomaDef = null!;
        private ComboBox cmbConfigIdiomaDef = null!;
        private Label lblConfigRecargoExpress = null!;
        private NumericUpDown numConfigRecargoExpress = null!;
        private Label lblConfigCoberturaGarantia = null!;
        private NumericUpDown numConfigCoberturaGarantia = null!;
        private Label lblConfigCadenaSql = null!;
        private TextBox txtConfigCadenaSql = null!;
        private Button btnProbarConexion = null!;
        private Button btnGuardarConfigJson = null!;

        /// <summary>Libera los recursos administrados del formulario.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errValidacion = new ErrorProvider(components) { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            SuspendLayout();
            Text = "TechCore TI";
            Size = new Size(1260, 760);
            MinimumSize = new Size(960, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.2f);

            // Menú superior
            mnuPrincipal = new MenuStrip();
            mnuArchivo = new ToolStripMenuItem("Archivo");
            mnuSalir = new ToolStripMenuItem("Salir");
            mnuArchivo.DropDownItems.Add(mnuSalir);

            mnuModulos = new ToolStripMenuItem("Operaciones");
            mnuRecargarBd = new ToolStripMenuItem("Sincronizar desde SQL Server");
            mnuExportarCorte = new ToolStripMenuItem("Exportar Corte (.csv)");
            mnuModulos.DropDownItems.AddRange(new ToolStripItem[] { mnuRecargarBd, mnuExportarCorte });

            mnuAyuda = new ToolStripMenuItem("Ayuda");
            mnuAcercaDe = new ToolStripMenuItem("Acerca del Sistema");
            mnuAyuda.DropDownItems.Add(mnuAcercaDe);

            mnuPrincipal.Items.AddRange(new ToolStripItem[] { mnuArchivo, mnuModulos, mnuAyuda });
            MainMenuStrip = mnuPrincipal;

            // Banner superior institucional
            pnlBannerSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            lblTituloNegocio = new Label
            {
                Text = "TechCore TI",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 8)
            };

            lblInfoOperativa = new Label
            {
                Text = "IVA: 16% | Horario: 08:00 - 19:00 | Moneda: MXN",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.8f),
                AutoSize = true,
                Location = new Point(18, 35)
            };

            var pnlIdiomaBar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 335,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            lblIdiomaSelector = new Label
            {
                Text = "Idioma / Language:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(8, 21)
            };

            cmbIdioma = new ComboBox
            {
                Location = new Point(165, 17),
                Width = 155,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            pnlIdiomaBar.Controls.AddRange(new Control[] { lblIdiomaSelector, cmbIdioma });
            pnlBannerSuperior.Controls.AddRange(new Control[] { lblTituloNegocio, lblInfoOperativa, pnlIdiomaBar });

            // TabControl Principal
            tabPrincipal = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Point(14, 6)
            };

            tabTablero = new TabPage("1. Tablero de Auditoría") { BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(8), AutoScroll = true };
            tabOrdenes = new TabPage("2. Órdenes y Agenda Técnica") { BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(8), AutoScroll = true };
            tabClientes = new TabPage("3. Clientes y Equipos (SQL)") { BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(8), AutoScroll = true };
            tabCatalogo = new TabPage("4. Catálogo e Importador CSV") { BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(8), AutoScroll = true };
            tabConfiguracion = new TabPage("5. Configuración (JSON)") { BackColor = Color.FromArgb(241, 245, 249), Padding = new Padding(8), AutoScroll = true };

            ConstruirTabTablero();
            ConstruirTabOrdenes();
            ConstruirTabClientes();
            ConstruirTabCatalogo();
            ConstruirTabConfiguracion();

            tabPrincipal.TabPages.AddRange(new[] { tabTablero, tabOrdenes, tabClientes, tabCatalogo, tabConfiguracion });

            Controls.Add(tabPrincipal);
            Controls.Add(pnlBannerSuperior);
            Controls.Add(mnuPrincipal);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel CrearTarjetaKpi(int x, Color colorBorde, out Label lblTitulo, out Label lblValor)
        {
            var card = new Panel
            {
                Location = new Point(x, 10),
                Size = new Size(195, 62),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            var barra = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = colorBorde };
            lblTitulo = new Label { Text = "KPI", Location = new Point(14, 8), AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(100, 116, 139) };
            lblValor = new Label { Text = "0", Location = new Point(14, 27), AutoSize = true, Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            card.Controls.AddRange(new Control[] { lblTitulo, lblValor, barra });
            return card;
        }

        private DataGridView CrearGridBase(Point loc, Size size)
        {
            return new DataGridView
            {
                Location = loc,
                Size = size,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                AllowUserToResizeColumns = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 8.8f)
            };
        }

        private void ConstruirTabTablero()
        {
            var card1 = CrearTarjetaKpi(12, Color.FromArgb(245, 158, 11), out lblKpiPendientesTitulo, out lblKpiPendientesValor);
            var card2 = CrearTarjetaKpi(218, Color.FromArgb(37, 99, 235), out lblKpiEnProcesoTitulo, out lblKpiEnProcesoValor);
            var card3 = CrearTarjetaKpi(424, Color.FromArgb(22, 163, 74), out lblKpiFinalizadasTitulo, out lblKpiFinalizadasValor);
            var card4 = CrearTarjetaKpi(630, Color.FromArgb(15, 118, 110), out lblKpiIngresosTitulo, out lblKpiIngresosValor);

            lblFiltroEstatus = new Label { Text = "Estatus:", Location = new Point(12, 86), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbFiltroEstatus = new ComboBox { Location = new Point(108, 82), Width = 145, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };
            cmbFiltroEstatus.Items.AddRange(new object[] { "TODOS", "Pendiente", "EnProceso", "Finalizada", "Cancelada" });
            cmbFiltroEstatus.SelectedIndex = 0;

            lblBuscarTablero = new Label { Text = "Buscar:", Location = new Point(268, 86), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtBuscarTablero = new TextBox { Location = new Point(450, 82), Width = 375, Font = new Font("Segoe UI", 9f) };

            dgvTableroOrdenes = CrearGridBase(new Point(12, 114), new Size(813, 425));

            btnIniciarProceso = new Button { Text = "Iniciar Atención", Location = new Point(12, 550), Size = new Size(165, 34), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnFinalizarOrden = new Button { Text = "Finalizar Orden", Location = new Point(188, 550), Size = new Size(165, 34), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnCancelarOrden = new Button { Text = "Cancelar Orden", Location = new Point(364, 550), Size = new Size(235, 34), BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnExportarCorteCsv = new Button { Text = "Exportar Corte (.csv)", Location = new Point(610, 550), Size = new Size(215, 34), BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

            grpInspeccionDetalle = new GroupBox
            {
                Text = "Panel de Inspección Técnica",
                Location = new Point(840, 10),
                Size = new Size(380, 574),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };

            rtbFichaInspeccion = new RichTextBox
            {
                Location = new Point(12, 24),
                Size = new Size(356, 536),
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9f)
            };
            grpInspeccionDetalle.Controls.Add(rtbFichaInspeccion);

            tabTablero.Controls.AddRange(new Control[]
            {
                card1, card2, card3, card4,
                lblFiltroEstatus, cmbFiltroEstatus, lblBuscarTablero, txtBuscarTablero,
                dgvTableroOrdenes, btnIniciarProceso, btnFinalizarOrden, btnCancelarOrden, btnExportarCorteCsv,
                grpInspeccionDetalle
            });
        }

        private void ConstruirTabOrdenes()
        {
            grpNuevaOrden = new GroupBox
            {
                Text = "Registro / Reprogramación de Orden de Servicio",
                Location = new Point(12, 10),
                Size = new Size(715, 580),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };

            lblClienteOrden = new Label { Text = "Cliente:", Location = new Point(14, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbClienteOrden = new ComboBox { Location = new Point(165, 25), Width = 240, DropDownWidth = 380, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };

            lblEquipoOrden = new Label { Text = "Equipo:", Location = new Point(14, 58), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbEquipoOrden = new ComboBox { Location = new Point(165, 55), Width = 240, DropDownWidth = 380, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };

            lblTecnicoOrden = new Label { Text = "Técnico:", Location = new Point(14, 88), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbTecnicoOrden = new ComboBox { Location = new Point(165, 85), Width = 240, DropDownWidth = 380, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };

            lblTipoServicioOrden = new Label { Text = "Modalidad:", Location = new Point(14, 118), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbTipoServicioOrden = new ComboBox { Location = new Point(165, 115), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };

            lblFechaAgenda = new Label { Text = "Fecha:", Location = new Point(425, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            dtpFechaAgenda = new DateTimePicker { Location = new Point(535, 25), Width = 160, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9f) };

            lblHoraInicio = new Label { Text = "Hora Inicio:", Location = new Point(425, 58), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            dtpHoraInicio = new DateTimePicker { Location = new Point(535, 55), Width = 160, Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = new Font("Segoe UI", 9f) };

            lblDuracionMin = new Label { Text = "Duración (min):", Location = new Point(425, 88), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            numDuracionMin = new NumericUpDown { Location = new Point(535, 85), Width = 160, Minimum = 30, Maximum = 480, Increment = 30, Value = 60, Font = new Font("Segoe UI", 9f) };

            lblDiagnostico = new Label { Text = "Diagnóstico Inicial:", Location = new Point(14, 150), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtDiagnostico = new TextBox { Location = new Point(165, 146), Width = 530, Font = new Font("Segoe UI", 9f) };

            lblPartidaItem = new Label { Text = "Servicio / Refacción:", Location = new Point(14, 184), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbPartidaItem = new ComboBox { Location = new Point(165, 180), Width = 285, DropDownWidth = 380, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };

            lblCantidadPartida = new Label { Text = "Cant.:", Location = new Point(458, 184), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            numCantidadPartida = new NumericUpDown { Location = new Point(502, 181), Width = 55, Minimum = 1, Maximum = 50, Value = 1, Font = new Font("Segoe UI", 9f) };

            btnAgregarPartida = new Button { Text = "Agregar", Location = new Point(564, 178), Size = new Size(131, 28), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };

            dgvPartidasOrden = CrearGridBase(new Point(14, 215), new Size(681, 275));

            btnQuitarPartida = new Button { Text = "Quitar Partida", Location = new Point(14, 502), Size = new Size(145, 36), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnReprogramarOrden = new Button { Text = "Reprogramar Orden", Location = new Point(170, 502), Size = new Size(235, 36), BackColor = Color.FromArgb(217, 119, 6), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnAgendarOrden = new Button { Text = "Validar Agenda y Guardar Orden", Location = new Point(415, 502), Size = new Size(280, 36), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

            grpNuevaOrden.Controls.AddRange(new Control[]
            {
                lblClienteOrden, cmbClienteOrden, lblEquipoOrden, cmbEquipoOrden,
                lblTecnicoOrden, cmbTecnicoOrden, lblTipoServicioOrden, cmbTipoServicioOrden,
                lblFechaAgenda, dtpFechaAgenda, lblHoraInicio, dtpHoraInicio, lblDuracionMin, numDuracionMin,
                lblDiagnostico, txtDiagnostico, lblPartidaItem, cmbPartidaItem, lblCantidadPartida, numCantidadPartida,
                btnAgregarPartida, dgvPartidasOrden, btnQuitarPartida, btnReprogramarOrden, btnAgendarOrden
            });

            grpAgendaTecnico = new GroupBox
            {
                Text = "Bloques Ocupados del Técnico",
                Location = new Point(738, 10),
                Size = new Size(482, 275),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            dgvAgendaTecnico = CrearGridBase(new Point(12, 24), new Size(458, 184));
            lblEstadoAgenda = new Label { Text = "Seleccione horario para validar no-solapamiento.", Location = new Point(12, 214), Size = new Size(458, 54), Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };
            grpAgendaTecnico.Controls.AddRange(new Control[] { dgvAgendaTecnico, lblEstadoAgenda });

            grpResumenFinanciero = new GroupBox
            {
                Text = "Motor Polimórfico de Costos",
                Location = new Point(738, 295),
                Size = new Size(482, 295),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            rtbResumenFinanciero = new RichTextBox
            {
                Location = new Point(12, 24),
                Size = new Size(458, 258),
                ReadOnly = true,
                BackColor = Color.White,
                Font = new Font("Consolas", 9.2f)
            };
            grpResumenFinanciero.Controls.Add(rtbResumenFinanciero);

            tabOrdenes.Controls.AddRange(new Control[] { grpNuevaOrden, grpAgendaTecnico, grpResumenFinanciero });
        }

        private void ConstruirTabClientes()
        {
            grpClientes = new GroupBox
            {
                Text = "Maestro de Clientes (SQL Server)",
                Location = new Point(12, 10),
                Size = new Size(1208, 305),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };

            lblBuscarCliente = new Label { Text = "Buscar Cliente:", Location = new Point(14, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtBuscarCliente = new TextBox { Location = new Point(210, 24), Width = 475, Font = new Font("Segoe UI", 9f) };
            dgvClientes = CrearGridBase(new Point(14, 54), new Size(671, 238));

            lblNombreCliente = new Label { Text = "Nombre:", Location = new Point(705, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtNombreCliente = new TextBox { Location = new Point(865, 24), Width = 325, Font = new Font("Segoe UI", 9f) };

            lblRfcCliente = new Label { Text = "RFC:", Location = new Point(705, 60), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtRfcCliente = new TextBox { Location = new Point(865, 56), Width = 165, MaxLength = 13, Font = new Font("Segoe UI", 9f) };

            lblTelefonoCliente = new Label { Text = "Teléfono:", Location = new Point(705, 92), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtTelefonoCliente = new TextBox { Location = new Point(865, 88), Width = 165, MaxLength = 25, Font = new Font("Segoe UI", 9f) };

            lblCorreoCliente = new Label { Text = "Correo:", Location = new Point(705, 124), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtCorreoCliente = new TextBox { Location = new Point(865, 120), Width = 325, Font = new Font("Segoe UI", 9f) };

            lblMembresiaCliente = new Label { Text = "Membresía:", Location = new Point(705, 156), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbMembresiaCliente = new ComboBox { Location = new Point(865, 152), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };
            chkClienteActivo = new CheckBox { Text = "Activo", Location = new Point(1055, 155), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f) };

            btnGuardarCliente = new Button { Text = "Nuevo Cliente", Location = new Point(705, 200), Size = new Size(125, 34), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            btnActualizarCliente = new Button { Text = "Actualizar", Location = new Point(838, 200), Size = new Size(125, 34), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            btnEliminarCliente = new Button { Text = "Baja", Location = new Point(971, 200), Size = new Size(110, 34), BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            btnLimpiarCliente = new Button { Text = "Limpiar", Location = new Point(1089, 200), Size = new Size(100, 34), BackColor = Color.FromArgb(100, 116, 139), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };

            grpClientes.Controls.AddRange(new Control[]
            {
                lblBuscarCliente, txtBuscarCliente, dgvClientes,
                lblNombreCliente, txtNombreCliente, lblRfcCliente, txtRfcCliente,
                lblTelefonoCliente, txtTelefonoCliente, lblCorreoCliente, txtCorreoCliente,
                lblMembresiaCliente, cmbMembresiaCliente, chkClienteActivo,
                btnGuardarCliente, btnActualizarCliente, btnEliminarCliente, btnLimpiarCliente
            });

            grpEquipos = new GroupBox
            {
                Text = "Equipos de Cómputo Asociados",
                Location = new Point(12, 322),
                Size = new Size(1208, 268),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };

            dgvEquipos = CrearGridBase(new Point(14, 26), new Size(671, 228));

            lblTipoEquipo = new Label { Text = "Tipo:", Location = new Point(705, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            cmbTipoEquipo = new ComboBox { Location = new Point(865, 24), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };
            cmbTipoEquipo.Items.AddRange(new object[] { "Laptop", "Desktop", "Workstation", "Servidor", "All-in-One", "Impresora Red" });
            cmbTipoEquipo.SelectedIndex = 0;

            lblMarcaEquipo = new Label { Text = "Marca:", Location = new Point(705, 60), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtMarcaEquipo = new TextBox { Location = new Point(865, 56), Width = 165, Font = new Font("Segoe UI", 9f) };

            lblModeloEquipo = new Label { Text = "Modelo:", Location = new Point(705, 92), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtModeloEquipo = new TextBox { Location = new Point(865, 88), Width = 325, Font = new Font("Segoe UI", 9f) };

            lblSerieEquipo = new Label { Text = "Núm. Serie:", Location = new Point(705, 124), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtSerieEquipo = new TextBox { Location = new Point(865, 120), Width = 325, Font = new Font("Segoe UI", 9f) };

            lblEspecEquipo = new Label { Text = "Especificaciones:", Location = new Point(705, 156), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtEspecEquipo = new TextBox { Location = new Point(865, 152), Width = 325, Font = new Font("Segoe UI", 9f) };

            btnGuardarEquipo = new Button { Text = "Agregar Equipo", Location = new Point(705, 198), Size = new Size(155, 34), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            btnActualizarEquipo = new Button { Text = "Actualizar Equipo", Location = new Point(868, 198), Size = new Size(160, 34), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            btnEliminarEquipo = new Button { Text = "Baja Equipo", Location = new Point(1036, 198), Size = new Size(154, 34), BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };

            grpEquipos.Controls.AddRange(new Control[]
            {
                dgvEquipos, lblTipoEquipo, cmbTipoEquipo, lblMarcaEquipo, txtMarcaEquipo,
                lblModeloEquipo, txtModeloEquipo, lblSerieEquipo, txtSerieEquipo, lblEspecEquipo, txtEspecEquipo,
                btnGuardarEquipo, btnActualizarEquipo, btnEliminarEquipo
            });

            tabClientes.Controls.AddRange(new Control[] { grpClientes, grpEquipos });
        }

        private void ConstruirTabCatalogo()
        {
            grpCatalogoSql = new GroupBox
            {
                Text = "Catálogo Vigente en SQL Server",
                Location = new Point(12, 10),
                Size = new Size(1208, 255),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };

            lblBuscarCatalogo = new Label { Text = "Filtrar SKU / Nombre:", Location = new Point(14, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtBuscarCatalogo = new TextBox { Location = new Point(175, 24), Width = 340, Font = new Font("Segoe UI", 9f) };
            dgvCatalogoSql = CrearGridBase(new Point(14, 56), new Size(1180, 186));
            grpCatalogoSql.Controls.AddRange(new Control[] { lblBuscarCatalogo, txtBuscarCatalogo, dgvCatalogoSql });

            grpImportadorCsv = new GroupBox
            {
                Text = "Auditoría y Reconciliación CSV -> SQL Server",
                Location = new Point(12, 272),
                Size = new Size(1208, 318),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };

            btnCargarCsvMuestra = new Button { Text = "Auditar CSV Muestra", Location = new Point(14, 24), Size = new Size(185, 32), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnSeleccionarCsv = new Button { Text = "Abrir otro CSV...", Location = new Point(210, 24), Size = new Size(175, 32), BackColor = Color.FromArgb(71, 85, 105), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnSincronizarCsvSql = new Button { Text = "Sincronizar con SQL Server", Location = new Point(396, 24), Size = new Size(255, 32), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

            dgvPreviewCsv = CrearGridBase(new Point(14, 66), new Size(760, 238));
            lblBitacoraCsv = new Label { Text = "Bitácora de Filas Corruptas y Duplicados:", Location = new Point(786, 30), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(153, 27, 27) };
            rtbBitacoraCsv = new RichTextBox
            {
                Location = new Point(786, 66),
                Size = new Size(408, 238),
                ReadOnly = true,
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(127, 29, 29),
                Font = new Font("Consolas", 8.8f)
            };

            grpImportadorCsv.Controls.AddRange(new Control[]
            {
                btnCargarCsvMuestra, btnSeleccionarCsv, btnSincronizarCsvSql,
                dgvPreviewCsv, lblBitacoraCsv, rtbBitacoraCsv
            });

            tabCatalogo.Controls.AddRange(new Control[] { grpCatalogoSql, grpImportadorCsv });
        }

        private void ConstruirTabConfiguracion()
        {
            grpConfigJson = new GroupBox
            {
                Text = "Parámetros Operativos del Negocio (appsettings.json)",
                Location = new Point(18, 18),
                Size = new Size(880, 480),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            lblConfigNombre = new Label { Text = "Nombre Comercial:", Location = new Point(24, 42), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtConfigNombre = new TextBox { Location = new Point(270, 38), Width = 570, Font = new Font("Segoe UI", 9.5f) };

            lblConfigIva = new Label { Text = "Tasa de Impuesto (%):", Location = new Point(24, 84), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            numConfigIva = new NumericUpDown { Location = new Point(270, 80), Width = 140, DecimalPlaces = 2, Minimum = 0, Maximum = 50, Value = 16, Font = new Font("Segoe UI", 9.5f) };

            lblConfigApertura = new Label { Text = "Hora Apertura (HH:mm):", Location = new Point(24, 126), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtConfigApertura = new TextBox { Location = new Point(270, 122), Width = 140, Font = new Font("Segoe UI", 9.5f) };

            lblConfigCierre = new Label { Text = "Hora Cierre (HH:mm):", Location = new Point(450, 126), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtConfigCierre = new TextBox { Location = new Point(660, 122), Width = 180, Font = new Font("Segoe UI", 9.5f) };

            lblConfigMoneda = new Label { Text = "Moneda:", Location = new Point(24, 168), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbConfigMoneda = new ComboBox { Location = new Point(270, 164), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbConfigMoneda.Items.AddRange(new object[] { "MXN", "USD", "EUR" });

            lblConfigIdiomaDef = new Label { Text = "Idioma por Defecto:", Location = new Point(450, 168), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbConfigIdiomaDef = new ComboBox { Location = new Point(660, 164), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbConfigIdiomaDef.Items.AddRange(new object[] { "Español", "English" });

            lblConfigRecargoExpress = new Label { Text = "Recargo Express (% M.O.):", Location = new Point(24, 210), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            numConfigRecargoExpress = new NumericUpDown { Location = new Point(270, 206), Width = 140, DecimalPlaces = 2, Minimum = 0, Maximum = 100, Value = 25, Font = new Font("Segoe UI", 9.5f) };

            lblConfigCoberturaGarantia = new Label { Text = "Cobertura Garantía (% M.O.):", Location = new Point(450, 210), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            numConfigCoberturaGarantia = new NumericUpDown { Location = new Point(660, 206), Width = 180, DecimalPlaces = 2, Minimum = 0, Maximum = 100, Value = 100, Font = new Font("Segoe UI", 9.5f) };

            lblConfigCadenaSql = new Label { Text = "Cadena de Conexión SQL:", Location = new Point(24, 256), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtConfigCadenaSql = new TextBox { Location = new Point(270, 252), Width = 570, Height = 58, Multiline = true, Font = new Font("Consolas", 9f) };

            btnProbarConexion = new Button { Text = "Probar Conexión SQL", Location = new Point(270, 340), Size = new Size(210, 38), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnGuardarConfigJson = new Button { Text = "Guardar en appsettings.json", Location = new Point(495, 340), Size = new Size(255, 38), BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };

            grpConfigJson.Controls.AddRange(new Control[]
            {
                lblConfigNombre, txtConfigNombre, lblConfigIva, numConfigIva,
                lblConfigApertura, txtConfigApertura, lblConfigCierre, txtConfigCierre,
                lblConfigMoneda, cmbConfigMoneda, lblConfigIdiomaDef, cmbConfigIdiomaDef,
                lblConfigRecargoExpress, numConfigRecargoExpress, lblConfigCoberturaGarantia, numConfigCoberturaGarantia,
                lblConfigCadenaSql, txtConfigCadenaSql, btnProbarConexion, btnGuardarConfigJson
            });

            tabConfiguracion.Controls.Add(grpConfigJson);
        }
    }
}
