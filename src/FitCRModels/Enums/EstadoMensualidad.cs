namespace FitCRModels.Enums
{
    /// <summary>
    /// Estado del cobro mensual de un usuario básico.
    /// </summary>
    public enum EstadoMensualidad
    {
        /// <summary>
        /// Todavía no se registró el pago.
        /// </summary>
        Pendiente = 0,

        /// <summary>
        /// El administrador ya registró el pago.
        /// </summary>
        Pagada = 1
    }
}
