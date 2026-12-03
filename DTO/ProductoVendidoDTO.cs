namespace SIGIVE.DTO
{
    /// <summary>
    ///     Fila del reporte "productos más vendidos": cuánto se vendió de cada producto.
    ///     No es una tabla de la base de datos: lo calcula <c>ReporteBLL</c> sumando los detalles.
    /// </summary>
    public class ProductoVendidoDTO
    {
        /// <summary>
        ///     Código del producto.
        /// </summary>
        public string Codigo { get; set; } = "";

        /// <summary>
        ///     Nombre del producto.
        /// </summary>
        public string Nombre { get; set; } = "";

        /// <summary>
        ///     Suma de las cantidades vendidas en todas las ventas del rango.
        /// </summary>
        public int CantidadVendida { get; set; }

        /// <summary>
        ///     Suma de los subtotales (dinero que generó el producto).
        /// </summary>
        public decimal TotalVendido { get; set; }

        /// <summary>
        ///     Constructor vacío.
        /// </summary>
        public ProductoVendidoDTO()
        {
        }
    }
}
