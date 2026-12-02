// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System.Collections.Generic;

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Modela el diccionario completo de cadenas localizadas para cambio dinámico de idioma (Español / Inglés).
    /// </summary>
    public class EtiquetasIdioma
    {
        private string _idioma = "Español";
        private string _tituloVentana = string.Empty;
        private string _lblIdiomaSelector = string.Empty;
        private string _mnuArchivo = string.Empty;
        private string _mnuSalir = string.Empty;
        private string _mnuModulos = string.Empty;
        private string _mnuRecargarBd = string.Empty;
        private string _mnuExportarCorte = string.Empty;
        private string _mnuAyuda = string.Empty;
        private string _mnuAcercaDe = string.Empty;

        private string _tabTablero = string.Empty;
        private string _tabOrdenes = string.Empty;
        private string _tabClientes = string.Empty;
        private string _tabCatalogo = string.Empty;
        private string _tabConfiguracion = string.Empty;

        // Tablero de Auditoría
        private string _lblKpiPendientes = string.Empty;
        private string _lblKpiEnProceso = string.Empty;
        private string _lblKpiFinalizadas = string.Empty;
        private string _lblKpiIngresos = string.Empty;
        private string _lblFiltroEstatus = string.Empty;
        private string _lblBuscarTablero = string.Empty;
        private string _btnIniciarProceso = string.Empty;
        private string _btnFinalizarOrden = string.Empty;
        private string _btnCancelarOrden = string.Empty;
        private string _btnExportarCorteCsv = string.Empty;
        private string _grpInspeccionDetalle = string.Empty;

        // Órdenes y Agenda
        private string _grpNuevaOrden = string.Empty;
        private string _lblClienteOrden = string.Empty;
        private string _lblEquipoOrden = string.Empty;
        private string _lblTecnicoOrden = string.Empty;
        private string _lblTipoServicioOrden = string.Empty;
        private string _lblFechaAgenda = string.Empty;
        private string _lblHoraInicio = string.Empty;
        private string _lblDuracionMin = string.Empty;
        private string _lblDiagnostico = string.Empty;
        private string _lblPartidaItem = string.Empty;
        private string _lblCantidadPartida = string.Empty;
        private string _btnAgregarPartida = string.Empty;
        private string _btnQuitarPartida = string.Empty;
        private string _btnAgendarOrden = string.Empty;
        private string _btnReprogramarOrden = string.Empty;
        private string _grpAgendaTecnico = string.Empty;
        private string _grpResumenFinanciero = string.Empty;

        // Clientes y Equipos
        private string _grpClientes = string.Empty;
        private string _lblBuscarCliente = string.Empty;
        private string _lblNombreCliente = string.Empty;
        private string _lblRfcCliente = string.Empty;
        private string _lblTelefonoCliente = string.Empty;
        private string _lblCorreoCliente = string.Empty;
        private string _lblMembresiaCliente = string.Empty;
        private string _chkClienteActivo = string.Empty;
        private string _btnGuardarCliente = string.Empty;
        private string _btnActualizarCliente = string.Empty;
        private string _btnEliminarCliente = string.Empty;
        private string _btnLimpiarCliente = string.Empty;
        private string _grpEquipos = string.Empty;
        private string _lblTipoEquipo = string.Empty;
        private string _lblMarcaEquipo = string.Empty;
        private string _lblModeloEquipo = string.Empty;
        private string _lblSerieEquipo = string.Empty;
        private string _lblEspecEquipo = string.Empty;
        private string _btnGuardarEquipo = string.Empty;
        private string _btnActualizarEquipo = string.Empty;
        private string _btnEliminarEquipo = string.Empty;

        // Catálogo CSV
        private string _grpCatalogoSql = string.Empty;
        private string _lblBuscarCatalogo = string.Empty;
        private string _grpImportadorCsv = string.Empty;
        private string _btnCargarCsvMuestra = string.Empty;
        private string _btnSeleccionarCsv = string.Empty;
        private string _btnSincronizarCsvSql = string.Empty;
        private string _lblBitacoraCsv = string.Empty;

        // Configuración JSON
        private string _grpConfigJson = string.Empty;
        private string _lblConfigNombre = string.Empty;
        private string _lblConfigIva = string.Empty;
        private string _lblConfigApertura = string.Empty;
        private string _lblConfigCierre = string.Empty;
        private string _lblConfigMoneda = string.Empty;
        private string _lblConfigIdiomaDef = string.Empty;
        private string _lblConfigRecargoExpress = string.Empty;
        private string _lblConfigCoberturaGarantia = string.Empty;
        private string _lblConfigCadenaSql = string.Empty;
        private string _btnProbarConexion = string.Empty;
        private string _btnGuardarConfigJson = string.Empty;

        // Encabezados de tablas y mensajes emergentes
        private List<string> _columnasTablero = new List<string>();
        private List<string> _columnasClientes = new List<string>();
        private List<string> _columnasEquipos = new List<string>();
        private List<string> _columnasCatalogo = new List<string>();
        private List<string> _columnasPreviewCsv = new List<string>();
        private List<string> _columnasPartidas = new List<string>();

        private string _msgOrdenCreada = string.Empty;
        private string _msgTraslapeDetectado = string.Empty;
        private string _msgCsvAuditado = string.Empty;
        private string _msgCsvSincronizado = string.Empty;
        private string _msgConfigGuardada = string.Empty;
        private string _msgConexionExitosa = string.Empty;
        private string _msgExportacionExitosa = string.Empty;
        private string _msgClienteGuardado = string.Empty;
        private string _msgEquipoGuardado = string.Empty;
        private string _msgConfirmarCancelacion = string.Empty;
        private string _msgConfirmarEliminacion = string.Empty;
        private string _msgSeleccioneOrden = string.Empty;
        private string _msgSinPartidas = string.Empty;
        private string _msgValidacionCampos = string.Empty;
        private string _msgAcercaDe = string.Empty;

        /// <summary>Nombre visible del idioma en el selector.</summary>
        public string Idioma { get => _idioma; set => _idioma = value ?? string.Empty; }
        /// <summary>Título base de la ventana principal.</summary>
        public string TituloVentana { get => _tituloVentana; set => _tituloVentana = value ?? string.Empty; }
        /// <summary>Etiqueta del selector de idioma.</summary>
        public string LblIdiomaSelector { get => _lblIdiomaSelector; set => _lblIdiomaSelector = value ?? string.Empty; }
        /// <summary>Menú Archivo.</summary>
        public string MnuArchivo { get => _mnuArchivo; set => _mnuArchivo = value ?? string.Empty; }
        /// <summary>Submenú Salir.</summary>
        public string MnuSalir { get => _mnuSalir; set => _mnuSalir = value ?? string.Empty; }
        /// <summary>Menú Módulos/Operaciones.</summary>
        public string MnuModulos { get => _mnuModulos; set => _mnuModulos = value ?? string.Empty; }
        /// <summary>Submenú Recargar Base de Datos.</summary>
        public string MnuRecargarBd { get => _mnuRecargarBd; set => _mnuRecargarBd = value ?? string.Empty; }
        /// <summary>Submenú Exportar Corte de Caja.</summary>
        public string MnuExportarCorte { get => _mnuExportarCorte; set => _mnuExportarCorte = value ?? string.Empty; }
        /// <summary>Menú Ayuda.</summary>
        public string MnuAyuda { get => _mnuAyuda; set => _mnuAyuda = value ?? string.Empty; }
        /// <summary>Submenú Acerca de.</summary>
        public string MnuAcercaDe { get => _mnuAcercaDe; set => _mnuAcercaDe = value ?? string.Empty; }

        /// <summary>Título pestaña Tablero.</summary>
        public string TabTablero { get => _tabTablero; set => _tabTablero = value ?? string.Empty; }
        /// <summary>Título pestaña Órdenes y Agenda.</summary>
        public string TabOrdenes { get => _tabOrdenes; set => _tabOrdenes = value ?? string.Empty; }
        /// <summary>Título pestaña Clientes y Equipos.</summary>
        public string TabClientes { get => _tabClientes; set => _tabClientes = value ?? string.Empty; }
        /// <summary>Título pestaña Catálogo CSV.</summary>
        public string TabCatalogo { get => _tabCatalogo; set => _tabCatalogo = value ?? string.Empty; }
        /// <summary>Título pestaña Configuración JSON.</summary>
        public string TabConfiguracion { get => _tabConfiguracion; set => _tabConfiguracion = value ?? string.Empty; }

        /// <summary>KPI órdenes pendientes.</summary>
        public string LblKpiPendientes { get => _lblKpiPendientes; set => _lblKpiPendientes = value ?? string.Empty; }
        /// <summary>KPI órdenes en proceso.</summary>
        public string LblKpiEnProceso { get => _lblKpiEnProceso; set => _lblKpiEnProceso = value ?? string.Empty; }
        /// <summary>KPI órdenes finalizadas.</summary>
        public string LblKpiFinalizadas { get => _lblKpiFinalizadas; set => _lblKpiFinalizadas = value ?? string.Empty; }
        /// <summary>KPI ingresos totales.</summary>
        public string LblKpiIngresos { get => _lblKpiIngresos; set => _lblKpiIngresos = value ?? string.Empty; }
        /// <summary>Etiqueta filtro de estatus.</summary>
        public string LblFiltroEstatus { get => _lblFiltroEstatus; set => _lblFiltroEstatus = value ?? string.Empty; }
        /// <summary>Etiqueta buscador del tablero.</summary>
        public string LblBuscarTablero { get => _lblBuscarTablero; set => _lblBuscarTablero = value ?? string.Empty; }
        /// <summary>Botón pasar orden a En Proceso.</summary>
        public string BtnIniciarProceso { get => _btnIniciarProceso; set => _btnIniciarProceso = value ?? string.Empty; }
        /// <summary>Botón finalizar orden.</summary>
        public string BtnFinalizarOrden { get => _btnFinalizarOrden; set => _btnFinalizarOrden = value ?? string.Empty; }
        /// <summary>Botón cancelar orden.</summary>
        public string BtnCancelarOrden { get => _btnCancelarOrden; set => _btnCancelarOrden = value ?? string.Empty; }
        /// <summary>Botón exportar corte CSV.</summary>
        public string BtnExportarCorteCsv { get => _btnExportarCorteCsv; set => _btnExportarCorteCsv = value ?? string.Empty; }
        /// <summary>Título panel lateral de inspección.</summary>
        public string GrpInspeccionDetalle { get => _grpInspeccionDetalle; set => _grpInspeccionDetalle = value ?? string.Empty; }

        /// <summary>Grupo creación de orden.</summary>
        public string GrpNuevaOrden { get => _grpNuevaOrden; set => _grpNuevaOrden = value ?? string.Empty; }
        /// <summary>Etiqueta cliente en orden.</summary>
        public string LblClienteOrden { get => _lblClienteOrden; set => _lblClienteOrden = value ?? string.Empty; }
        /// <summary>Etiqueta equipo en orden.</summary>
        public string LblEquipoOrden { get => _lblEquipoOrden; set => _lblEquipoOrden = value ?? string.Empty; }
        /// <summary>Etiqueta técnico en orden.</summary>
        public string LblTecnicoOrden { get => _lblTecnicoOrden; set => _lblTecnicoOrden = value ?? string.Empty; }
        /// <summary>Etiqueta modalidad de servicio.</summary>
        public string LblTipoServicioOrden { get => _lblTipoServicioOrden; set => _lblTipoServicioOrden = value ?? string.Empty; }
        /// <summary>Etiqueta fecha programada.</summary>
        public string LblFechaAgenda { get => _lblFechaAgenda; set => _lblFechaAgenda = value ?? string.Empty; }
        /// <summary>Etiqueta hora inicio.</summary>
        public string LblHoraInicio { get => _lblHoraInicio; set => _lblHoraInicio = value ?? string.Empty; }
        /// <summary>Etiqueta duración en minutos.</summary>
        public string LblDuracionMin { get => _lblDuracionMin; set => _lblDuracionMin = value ?? string.Empty; }
        /// <summary>Etiqueta diagnóstico.</summary>
        public string LblDiagnostico { get => _lblDiagnostico; set => _lblDiagnostico = value ?? string.Empty; }
        /// <summary>Etiqueta selector de servicio o refacción.</summary>
        public string LblPartidaItem { get => _lblPartidaItem; set => _lblPartidaItem = value ?? string.Empty; }
        /// <summary>Etiqueta cantidad de partida.</summary>
        public string LblCantidadPartida { get => _lblCantidadPartida; set => _lblCantidadPartida = value ?? string.Empty; }
        /// <summary>Botón agregar partida.</summary>
        public string BtnAgregarPartida { get => _btnAgregarPartida; set => _btnAgregarPartida = value ?? string.Empty; }
        /// <summary>Botón quitar partida.</summary>
        public string BtnQuitarPartida { get => _btnQuitarPartida; set => _btnQuitarPartida = value ?? string.Empty; }
        /// <summary>Botón agendar orden.</summary>
        public string BtnAgendarOrden { get => _btnAgendarOrden; set => _btnAgendarOrden = value ?? string.Empty; }
        /// <summary>Botón reprogramar orden.</summary>
        public string BtnReprogramarOrden { get => _btnReprogramarOrden; set => _btnReprogramarOrden = value ?? string.Empty; }
        /// <summary>Grupo agenda diaria del técnico.</summary>
        public string GrpAgendaTecnico { get => _grpAgendaTecnico; set => _grpAgendaTecnico = value ?? string.Empty; }
        /// <summary>Grupo resumen financiero polimórfico.</summary>
        public string GrpResumenFinanciero { get => _grpResumenFinanciero; set => _grpResumenFinanciero = value ?? string.Empty; }

        /// <summary>Grupo clientes.</summary>
        public string GrpClientes { get => _grpClientes; set => _grpClientes = value ?? string.Empty; }
        /// <summary>Etiqueta buscar cliente.</summary>
        public string LblBuscarCliente { get => _lblBuscarCliente; set => _lblBuscarCliente = value ?? string.Empty; }
        /// <summary>Etiqueta nombre cliente.</summary>
        public string LblNombreCliente { get => _lblNombreCliente; set => _lblNombreCliente = value ?? string.Empty; }
        /// <summary>Etiqueta RFC.</summary>
        public string LblRfcCliente { get => _lblRfcCliente; set => _lblRfcCliente = value ?? string.Empty; }
        /// <summary>Etiqueta teléfono.</summary>
        public string LblTelefonoCliente { get => _lblTelefonoCliente; set => _lblTelefonoCliente = value ?? string.Empty; }
        /// <summary>Etiqueta correo.</summary>
        public string LblCorreoCliente { get => _lblCorreoCliente; set => _lblCorreoCliente = value ?? string.Empty; }
        /// <summary>Etiqueta membresía.</summary>
        public string LblMembresiaCliente { get => _lblMembresiaCliente; set => _lblMembresiaCliente = value ?? string.Empty; }
        /// <summary>CheckBox cliente activo.</summary>
        public string ChkClienteActivo { get => _chkClienteActivo; set => _chkClienteActivo = value ?? string.Empty; }
        /// <summary>Botón guardar cliente.</summary>
        public string BtnGuardarCliente { get => _btnGuardarCliente; set => _btnGuardarCliente = value ?? string.Empty; }
        /// <summary>Botón actualizar cliente.</summary>
        public string BtnActualizarCliente { get => _btnActualizarCliente; set => _btnActualizarCliente = value ?? string.Empty; }
        /// <summary>Botón eliminar cliente.</summary>
        public string BtnEliminarCliente { get => _btnEliminarCliente; set => _btnEliminarCliente = value ?? string.Empty; }
        /// <summary>Botón limpiar cliente.</summary>
        public string BtnLimpiarCliente { get => _btnLimpiarCliente; set => _btnLimpiarCliente = value ?? string.Empty; }
        /// <summary>Grupo equipos de cómputo.</summary>
        public string GrpEquipos { get => _grpEquipos; set => _grpEquipos = value ?? string.Empty; }
        /// <summary>Etiqueta tipo equipo.</summary>
        public string LblTipoEquipo { get => _lblTipoEquipo; set => _lblTipoEquipo = value ?? string.Empty; }
        /// <summary>Etiqueta marca.</summary>
        public string LblMarcaEquipo { get => _lblMarcaEquipo; set => _lblMarcaEquipo = value ?? string.Empty; }
        /// <summary>Etiqueta modelo.</summary>
        public string LblModeloEquipo { get => _lblModeloEquipo; set => _lblModeloEquipo = value ?? string.Empty; }
        /// <summary>Etiqueta serie.</summary>
        public string LblSerieEquipo { get => _lblSerieEquipo; set => _lblSerieEquipo = value ?? string.Empty; }
        /// <summary>Etiqueta especificaciones.</summary>
        public string LblEspecEquipo { get => _lblEspecEquipo; set => _lblEspecEquipo = value ?? string.Empty; }
        /// <summary>Botón guardar equipo.</summary>
        public string BtnGuardarEquipo { get => _btnGuardarEquipo; set => _btnGuardarEquipo = value ?? string.Empty; }
        /// <summary>Botón actualizar equipo.</summary>
        public string BtnActualizarEquipo { get => _btnActualizarEquipo; set => _btnActualizarEquipo = value ?? string.Empty; }
        /// <summary>Botón eliminar equipo.</summary>
        public string BtnEliminarEquipo { get => _btnEliminarEquipo; set => _btnEliminarEquipo = value ?? string.Empty; }

        /// <summary>Grupo catálogo SQL.</summary>
        public string GrpCatalogoSql { get => _grpCatalogoSql; set => _grpCatalogoSql = value ?? string.Empty; }
        /// <summary>Etiqueta buscar catálogo.</summary>
        public string LblBuscarCatalogo { get => _lblBuscarCatalogo; set => _lblBuscarCatalogo = value ?? string.Empty; }
        /// <summary>Grupo importador CSV.</summary>
        public string GrpImportadorCsv { get => _grpImportadorCsv; set => _grpImportadorCsv = value ?? string.Empty; }
        /// <summary>Botón cargar lote CSV de muestra.</summary>
        public string BtnCargarCsvMuestra { get => _btnCargarCsvMuestra; set => _btnCargarCsvMuestra = value ?? string.Empty; }
        /// <summary>Botón examinar archivo CSV.</summary>
        public string BtnSeleccionarCsv { get => _btnSeleccionarCsv; set => _btnSeleccionarCsv = value ?? string.Empty; }
        /// <summary>Botón sincronizar lote auditado con SQL Server.</summary>
        public string BtnSincronizarCsvSql { get => _btnSincronizarCsvSql; set => _btnSincronizarCsvSql = value ?? string.Empty; }
        /// <summary>Etiqueta bitácora de errores CSV.</summary>
        public string LblBitacoraCsv { get => _lblBitacoraCsv; set => _lblBitacoraCsv = value ?? string.Empty; }

        /// <summary>Grupo configuración JSON.</summary>
        public string GrpConfigJson { get => _grpConfigJson; set => _grpConfigJson = value ?? string.Empty; }
        /// <summary>Etiqueta nombre comercial.</summary>
        public string LblConfigNombre { get => _lblConfigNombre; set => _lblConfigNombre = value ?? string.Empty; }
        /// <summary>Etiqueta tasa IVA.</summary>
        public string LblConfigIva { get => _lblConfigIva; set => _lblConfigIva = value ?? string.Empty; }
        /// <summary>Etiqueta hora apertura.</summary>
        public string LblConfigApertura { get => _lblConfigApertura; set => _lblConfigApertura = value ?? string.Empty; }
        /// <summary>Etiqueta hora cierre.</summary>
        public string LblConfigCierre { get => _lblConfigCierre; set => _lblConfigCierre = value ?? string.Empty; }
        /// <summary>Etiqueta moneda.</summary>
        public string LblConfigMoneda { get => _lblConfigMoneda; set => _lblConfigMoneda = value ?? string.Empty; }
        /// <summary>Etiqueta idioma por defecto.</summary>
        public string LblConfigIdiomaDef { get => _lblConfigIdiomaDef; set => _lblConfigIdiomaDef = value ?? string.Empty; }
        /// <summary>Etiqueta recargo express.</summary>
        public string LblConfigRecargoExpress { get => _lblConfigRecargoExpress; set => _lblConfigRecargoExpress = value ?? string.Empty; }
        /// <summary>Etiqueta cobertura garantía.</summary>
        public string LblConfigCoberturaGarantia { get => _lblConfigCoberturaGarantia; set => _lblConfigCoberturaGarantia = value ?? string.Empty; }
        /// <summary>Etiqueta cadena SQL.</summary>
        public string LblConfigCadenaSql { get => _lblConfigCadenaSql; set => _lblConfigCadenaSql = value ?? string.Empty; }
        /// <summary>Botón probar conexión.</summary>
        public string BtnProbarConexion { get => _btnProbarConexion; set => _btnProbarConexion = value ?? string.Empty; }
        /// <summary>Botón guardar configuración JSON.</summary>
        public string BtnGuardarConfigJson { get => _btnGuardarConfigJson; set => _btnGuardarConfigJson = value ?? string.Empty; }

        /// <summary>Encabezados localizados del tablero.</summary>
        public List<string> ColumnasTablero { get => _columnasTablero; set => _columnasTablero = value ?? new List<string>(); }
        /// <summary>Encabezados localizados de clientes.</summary>
        public List<string> ColumnasClientes { get => _columnasClientes; set => _columnasClientes = value ?? new List<string>(); }
        /// <summary>Encabezados localizados de equipos.</summary>
        public List<string> ColumnasEquipos { get => _columnasEquipos; set => _columnasEquipos = value ?? new List<string>(); }
        /// <summary>Encabezados localizados del catálogo.</summary>
        public List<string> ColumnasCatalogo { get => _columnasCatalogo; set => _columnasCatalogo = value ?? new List<string>(); }
        /// <summary>Encabezados localizados de previsualización CSV.</summary>
        public List<string> ColumnasPreviewCsv { get => _columnasPreviewCsv; set => _columnasPreviewCsv = value ?? new List<string>(); }
        /// <summary>Encabezados localizados de partidas de orden.</summary>
        public List<string> ColumnasPartidas { get => _columnasPartidas; set => _columnasPartidas = value ?? new List<string>(); }

        /// <summary>Plantilla de mensaje orden creada.</summary>
        public string MsgOrdenCreada { get => _msgOrdenCreada; set => _msgOrdenCreada = value ?? string.Empty; }
        /// <summary>Plantilla de mensaje traslape de horario.</summary>
        public string MsgTraslapeDetectado { get => _msgTraslapeDetectado; set => _msgTraslapeDetectado = value ?? string.Empty; }
        /// <summary>Plantilla de mensaje auditoría CSV.</summary>
        public string MsgCsvAuditado { get => _msgCsvAuditado; set => _msgCsvAuditado = value ?? string.Empty; }
        /// <summary>Plantilla de mensaje sincronización CSV a SQL.</summary>
        public string MsgCsvSincronizado { get => _msgCsvSincronizado; set => _msgCsvSincronizado = value ?? string.Empty; }
        /// <summary>Mensaje configuración JSON guardada.</summary>
        public string MsgConfigGuardada { get => _msgConfigGuardada; set => _msgConfigGuardada = value ?? string.Empty; }
        /// <summary>Mensaje prueba de conexión exitosa.</summary>
        public string MsgConexionExitosa { get => _msgConexionExitosa; set => _msgConexionExitosa = value ?? string.Empty; }
        /// <summary>Mensaje exportación CSV exitosa.</summary>
        public string MsgExportacionExitosa { get => _msgExportacionExitosa; set => _msgExportacionExitosa = value ?? string.Empty; }
        /// <summary>Mensaje cliente guardado/actualizado.</summary>
        public string MsgClienteGuardado { get => _msgClienteGuardado; set => _msgClienteGuardado = value ?? string.Empty; }
        /// <summary>Mensaje equipo guardado/actualizado.</summary>
        public string MsgEquipoGuardado { get => _msgEquipoGuardado; set => _msgEquipoGuardado = value ?? string.Empty; }
        /// <summary>Mensaje confirmación al cancelar orden.</summary>
        public string MsgConfirmarCancelacion { get => _msgConfirmarCancelacion; set => _msgConfirmarCancelacion = value ?? string.Empty; }
        /// <summary>Mensaje confirmación al dar de baja registro.</summary>
        public string MsgConfirmarEliminacion { get => _msgConfirmarEliminacion; set => _msgConfirmarEliminacion = value ?? string.Empty; }
        /// <summary>Mensaje advertencia sin orden seleccionada.</summary>
        public string MsgSeleccioneOrden { get => _msgSeleccioneOrden; set => _msgSeleccioneOrden = value ?? string.Empty; }
        /// <summary>Mensaje advertencia sin partidas en orden.</summary>
        public string MsgSinPartidas { get => _msgSinPartidas; set => _msgSinPartidas = value ?? string.Empty; }
        /// <summary>Mensaje campos obligatorios incompletos.</summary>
        public string MsgValidacionCampos { get => _msgValidacionCampos; set => _msgValidacionCampos = value ?? string.Empty; }
        /// <summary>Mensaje diálogo Acerca de.</summary>
        public string MsgAcercaDe { get => _msgAcercaDe; set => _msgAcercaDe = value ?? string.Empty; }
    }
}
