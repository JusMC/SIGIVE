namespace SIGIVE.DTO
{
    /// <summary>
    ///     Clase base abstracta para las personas del sistema (por ahora solo clientes).
    ///     No se puede crear un objeto Persona directamente, solo de sus clases hijas.
    /// </summary>
    /// <remarks>
    ///     Por qué existe: los datos de contacto (nombre, teléfono, correo) son comunes a cualquier
    ///     persona. Si más adelante se agregan Empleados o Proveedores, heredan de aquí y no se
    ///     repite el código (herencia). Cada hija decide cómo mostrar su información (polimorfismo).
    /// </remarks>
    public abstract class Persona
    {
        /// <summary>
        ///     Identificador de la persona (AUTO_INCREMENT en MySQL).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Nombre completo. Es obligatorio.
        /// </summary>
        public string Nombre { get; set; } = "";

        /// <summary>
        ///     Teléfono de contacto. Es opcional (vacío = NULL en la base de datos).
        /// </summary>
        public string Telefono { get; set; } = "";

        /// <summary>
        ///     Correo electrónico. Es opcional, pero si se escribe debe ser válido y único.
        /// </summary>
        public string Correo { get; set; } = "";

        /// <summary>
        ///     Constructor vacío. Es <c>protected</c>: solo lo pueden usar las clases hijas.
        /// </summary>
        protected Persona()
        {
        }

        /// <summary>
        ///     Constructor con datos. Las clases hijas lo llaman con <c>: base(...)</c>.
        /// </summary>
        /// <param name="id">Identificador.</param>
        /// <param name="nombre">Nombre completo.</param>
        /// <param name="telefono">Teléfono (puede ir vacío).</param>
        /// <param name="correo">Correo (puede ir vacío).</param>
        protected Persona(int id, string nombre, string telefono, string correo)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        /// <summary>
        ///     Devuelve la información de la persona. Cada clase hija lo hace a su manera (polimorfismo).
        /// </summary>
        /// <returns>Texto con los datos de la persona, listo para mostrar.</returns>
        public abstract string ObtenerInformacion();
    }
}
