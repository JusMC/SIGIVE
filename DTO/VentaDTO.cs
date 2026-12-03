namespace SIGIVE.DTO
{
    /// <summary>
    ///     DTO de una venta (la "cabecera") con su lista de detalles.
    ///     Corresponde a la tabla <c>ventas</c>; los detalles están en <c>detalle_venta</c>.
    /// </summary>
    public class VentaDTO
    {
        /// <summary>
        ///     Número de la venta (AUTO_INCREMENT en MySQL). Es 0 mientras la venta no se ha guardado.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Fecha y hora de la venta. La pone la capa de negocio al registrarla.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        ///     Id del cliente que compró.
        /// </summary>
        public int ClienteId { get; set; }

        /// <summary>
        ///     Nombre del cliente. Viene de un JOIN y solo se usa para mostrarlo en las tablas.
        /// </summary>
        public string ClienteNombre { get; set; } = "";

        /// <summary>
        ///     Total de la venta: suma de los subtotales de los detalles.
        /// </summary>
        public decimal Total { get; set; }

        /// <summary>
        ///     Productos vendidos en esta venta (una línea por producto).
        /// </summary>
        public List<DetalleVentaDTO> Detalles { get; set; } = new List<DetalleVentaDTO>();

        /// <summary>
        ///     Constructor vacío: crea una venta nueva, sin productos.
        /// </summary>
        public VentaDTO()
        {
        }
    }
}
