// Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández y Ervin Axel Rocha Mireles

namespace SistemaSoporteTI.Dominio
{
    /// <summary>
    /// Representa los posibles estados del ciclo de vida de una orden de servicio.
    /// </summary>
    public enum EstatusOrden
    {
        /// <summary>Orden registrada y agendada, pendiente de iniciar diagnóstico o reparación.</summary>
        Pendiente = 0,
        /// <summary>Orden actualmente asignada e intervenida por el especialista técnico.</summary>
        EnProceso = 1,
        /// <summary>Orden concluida y lista para entrega o facturación.</summary>
        Finalizada = 2,
        /// <summary>Orden anulada; las refacciones reservadas se reintegran al inventario.</summary>
        Cancelada = 3
    }

    /// <summary>
    /// Define las modalidades polimórficas de atención técnica disponibles.
    /// </summary>
    public enum TipoServicioOrden
    {
        /// <summary>Servicio técnico regular dentro de tarifa estándar.</summary>
        Estandar = 0,
        /// <summary>Servicio prioritario express con recargo por atención inmediata o cierre de jornada.</summary>
        UrgenteExpress = 1,
        /// <summary>Servicio cubierto por garantía previa del centro técnico.</summary>
        ConGarantia = 2
    }

    /// <summary>
    /// Clasifica la categoría de membresía o fidelidad del cliente.
    /// </summary>
    public enum NivelMembresiaCliente
    {
        /// <summary>Cliente ocasional sin descuento especial de membresía.</summary>
        General = 0,
        /// <summary>Cliente frecuente con 5% de descuento en mano de obra.</summary>
        Frecuente = 1,
        /// <summary>Cliente empresarial VIP con 10% de descuento en mano de obra.</summary>
        CorporativoVip = 2
    }

    /// <summary>
    /// Indica si un elemento del catálogo corresponde a mano de obra o a una refacción física.
    /// </summary>
    public enum TipoItemCatalogo
    {
        /// <summary>Servicio o mano de obra técnica sin consumo físico de almacén.</summary>
        Servicio = 0,
        /// <summary>Componente o refacción física sujeta a control de existencias.</summary>
        Refaccion = 1
    }

    /// <summary>
    /// Acción determinada durante la conciliación CSV contra la base de datos SQL Server.
    /// </summary>
    public enum AccionReconciliacionCsv
    {
        /// <summary>El SKU no existe en SQL Server y debe insertarse como nuevo registro.</summary>
        InsertarNuevo = 0,
        /// <summary>El SKU ya existe en SQL Server y debe actualizar su precio y existencias.</summary>
        ActualizarExistente = 1
    }
}
