// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles
using System;
using System.Collections.Generic;

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Resultado inmutable emitido por el algoritmo de validación de no-solapamiento de agenda.
    /// </summary>
    /// <param name="EsValido">Indica si el intervalo horario está libre y dentro de jornada laboral.</param>
    /// <param name="CodigoMotivo">Clave técnica del resultado (OK, HORARIO_INVALIDO, FUERA_DE_JORNADA, TRASLAPE).</param>
    /// <param name="MensajeDetalle">Descripción legible para mostrar al usuario o registrar en bitácora.</param>
    /// <param name="HorarioSugeridoInicio">Inicio sugerido automáticamente si hubo traslape.</param>
    /// <param name="HorarioSugeridoFin">Fin sugerido automáticamente si hubo traslape.</param>
    public record ResultadoValidacionAgenda(
        bool EsValido,
        string CodigoMotivo,
        string MensajeDetalle,
        DateTime? HorarioSugeridoInicio,
        DateTime? HorarioSugeridoFin);

    /// <summary>
    /// Registro que documenta una fila corrupta o inválida encontrada durante la auditoría CSV.
    /// </summary>
    /// <param name="NumeroLinea">Número de línea (base 1) dentro del archivo CSV.</param>
    /// <param name="ContenidoOriginal">Texto crudo original de la línea rechazada.</param>
    /// <param name="MotivoError">Razón específica por la cual la fila fue descartada.</param>
    public record ErrorLineaCsv(
        int NumeroLinea,
        string ContenidoOriginal,
        string MotivoError);

    /// <summary>
    /// Registro sanitizado y reconciliado de un insumo o servicio proveniente de un CSV.
    /// </summary>
    /// <param name="CodigoSku">Código único limpio en mayúsculas.</param>
    /// <param name="Tipo">Tipo normalizado (Servicio o Refaccion).</param>
    /// <param name="Nombre">Nombre comercial del concepto.</param>
    /// <param name="Descripcion">Descripción técnica breve.</param>
    /// <param name="PrecioNuevo">Precio unitario validado proveniente del CSV.</param>
    /// <param name="PrecioAnteriorBd">Precio existente en SQL Server si se trata de actualización; nulo si es alta.</param>
    /// <param name="Stock">Cantidad de existencias a registrar o sumar.</param>
    /// <param name="StockMinimo">Umbral mínimo recomendado de inventario.</param>
    /// <param name="Accion">Operación determinada respecto a la base de datos (InsertarNuevo o ActualizarExistente).</param>
    /// <param name="FusionadoPorDuplicadoCsv">Indica si el SKU apareció más de una vez dentro del mismo CSV.</param>
    public record ItemCsvReconciliado(
        string CodigoSku,
        string Tipo,
        string Nombre,
        string Descripcion,
        decimal PrecioNuevo,
        decimal? PrecioAnteriorBd,
        int Stock,
        int StockMinimo,
        AccionReconciliacionCsv Accion,
        bool FusionadoPorDuplicadoCsv);

    /// <summary>
    /// Consolidado completo del análisis de auditoría y sanitización de un archivo CSV.
    /// </summary>
    /// <param name="ItemsValidos">Lista de ítems válidos listos para sincronizar con SQL Server.</param>
    /// <param name="ErroresBitacora">Bitácora detallada de filas corruptas descartadas sin detener el proceso.</param>
    /// <param name="DuplicadosEnCsvDetectados">Cantidad de registros repetidos fusionados en memoria por SKU.</param>
    public record ResultadoAuditoriaCsv(
        IReadOnlyList<ItemCsvReconciliado> ItemsValidos,
        IReadOnlyList<ErrorLineaCsv> ErroresBitacora,
        int DuplicadosEnCsvDetectados);

    /// <summary>
    /// Desglose financiero inmutable calculado por el motor polimórfico de tarifas.
    /// </summary>
    /// <param name="SubtotalManoObra">Suma bruta de servicios técnicos.</param>
    /// <param name="SubtotalInsumos">Suma bruta de refacciones aplicadas.</param>
    /// <param name="RecargoPolimorfico">Recargo express/horario o bonificación negativa si aplica garantía.</param>
    /// <param name="DescuentoEscalonadoInsumos">Descuento por volumen acumulado en refacciones.</param>
    /// <param name="DescuentoMembresiaOGarantia">Descuento adicional por nivel de membresía del cliente.</param>
    /// <param name="BaseGravable">Monto neto antes de impuestos.</param>
    /// <param name="MontoImpuesto">Impuesto calculado según la tasa vigente en appsettings.json.</param>
    /// <param name="TotalFinal">Importe total neto a cobrar al cliente.</param>
    /// <param name="DescripcionRegla">Explicación resumida de las reglas aplicadas.</param>
    public record DesgloseCostoOrden(
        decimal SubtotalManoObra,
        decimal SubtotalInsumos,
        decimal RecargoPolimorfico,
        decimal DescuentoEscalonadoInsumos,
        decimal DescuentoMembresiaOGarantia,
        decimal BaseGravable,
        decimal MontoImpuesto,
        decimal TotalFinal,
        string DescripcionRegla);
}
