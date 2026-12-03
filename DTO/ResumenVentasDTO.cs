namespace SIGIVE.DTO
{
    /// <summary>
    ///     Números generales que se muestran en las tarjetas del dashboard.
    ///     No es una tabla de la base de datos: lo calcula <c>ReporteBLL</c>.
    /// </summary>
    public class ResumenVentasDTO
    {
        /// <summary>
        ///     Cuántas ventas hubo en el rango de fechas.
        /// </summary>
        public int CantidadVentas { get; set; }

        /// <summary>
        ///     Suma de los totales de esas ventas.
        /// </summary>
        public decimal TotalVendido { get; set; }

        /// <summary>
        ///     Promedio por venta (TotalVendido / CantidadVentas). Es 0 si no hubo ventas.
        /// </summary>
        public decimal TicketPromedio { get; set; }

        /// <summary>
        ///     Cuántos productos tienen stock menor o igual al límite elegido.
        /// </summary>
        public int ProductosBajoStock { get; set; }

        /// <summary>
        ///     Constructor vacío.
        /// </summary>
        public ResumenVentasDTO()
        {
        }
    }
}
