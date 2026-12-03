namespace SIGIVE.DTO
{
    /// <summary>
    ///     DTO de una línea de la venta: qué producto, cuántos y a qué precio.
    ///     Corresponde a la tabla <c>detalle_venta</c>.
    /// </summary>
    public class DetalleVentaDTO
    {
        /// <summary>
        ///     Identificador de la línea (AUTO_INCREMENT en MySQL).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Id de la venta a la que pertenece esta línea.
        /// </summary>
        public int VentaId { get; set; }

        /// <summary>
        ///     Código del producto vendido.
        /// </summary>
        public string ProductoCodigo { get; set; } = "";

        /// <summary>
        ///     Nombre del producto. Viene de un JOIN y solo se usa para mostrarlo.
        /// </summary>
        public string ProductoNombre { get; set; } = "";

        /// <summary>
        ///     Unidades vendidas. Debe ser mayor a 0.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        ///     Precio del producto EN EL MOMENTO de la venta. Se guarda aparte porque el precio
        ///     del producto puede cambiar después, y las ventas viejas deben mantener su precio.
        /// </summary>
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        ///     Cantidad * PrecioUnitario. Lo calcula la capa de negocio; en MySQL es una columna calculada.
        /// </summary>
        public decimal Subtotal { get; set; }

        /// <summary>
        ///     Constructor vacío: crea una línea sin datos para llenarla después.
        /// </summary>
        public DetalleVentaDTO()
        {
        }
    }
}
