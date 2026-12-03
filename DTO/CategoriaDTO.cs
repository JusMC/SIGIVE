namespace SIGIVE.DTO
{
    /// <summary>
    ///     DTO de categoría: sirve para agrupar productos (Bebidas, Snacks, Limpieza...).
    ///     Corresponde a la tabla <c>categorias</c>.
    /// </summary>
    public class CategoriaDTO
    {
        /// <summary>
        ///     Identificador de la categoría (AUTO_INCREMENT en MySQL).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Nombre de la categoría. Es obligatorio y no se puede repetir.
        /// </summary>
        public string Nombre { get; set; } = "";

        /// <summary>
        ///     Descripción opcional. Si está vacía se guarda como NULL.
        /// </summary>
        public string Descripcion { get; set; } = "";

        /// <summary>
        ///     Constructor vacío: crea una categoría sin datos para llenarla después.
        /// </summary>
        public CategoriaDTO()
        {
        }

        /// <summary>
        ///     Constructor con datos: crea la categoría ya llena (lo usa el DAO al leer de MySQL).
        /// </summary>
        /// <param name="id">Identificador de la categoría.</param>
        /// <param name="nombre">Nombre de la categoría.</param>
        /// <param name="descripcion">Descripción (puede ir vacía).</param>
        public CategoriaDTO(int id, string nombre, string descripcion)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
        }
    }
}
