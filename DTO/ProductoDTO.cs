namespace SIGIVE.DTO
{
    /// <summary>
    ///     DTO de producto: transporta los datos de un producto entre las capas.
    ///     Corresponde a la tabla <c>productos</c>.
    /// </summary>
    public class ProductoDTO
    {
        /// <summary>
        ///     Código del producto (ej: "P001"). Es texto, igual que en la base de datos,
        ///     y es la llave primaria: no se puede repetir ni cambiar después de creado.
        /// </summary>
        public string Codigo { get; set; } = "";

        /// <summary>
        ///     Nombre del producto. Es obligatorio.
        /// </summary>
        public string Nombre { get; set; } = "";

        /// <summary>
        ///     Descripción opcional (vacía = NULL en la base de datos).
        /// </summary>
        public string Descripcion { get; set; } = "";

        /// <summary>
        ///     Precio de venta actual. Se usa <c>decimal</c> (y no <c>double</c>) porque es dinero:
        ///     <c>decimal</c> no tiene errores de redondeo con los céntimos.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        ///     Unidades disponibles en bodega. Baja automáticamente al registrar una venta.
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        ///     Id de la categoría del producto. 0 significa "sin categoría" (NULL en la base de datos).
        /// </summary>
        public int CategoriaId { get; set; }

        /// <summary>
        ///     Nombre de la categoría. No es una columna de <c>productos</c>: viene de un JOIN
        ///     y solo se usa para mostrarlo en las tablas.
        /// </summary>
        public string CategoriaNombre { get; set; } = "";

        /// <summary>
        ///     Constructor vacío: crea un producto sin datos para llenarlo después.
        /// </summary>
        public ProductoDTO()
        {
        }
    }
}
