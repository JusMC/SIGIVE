namespace SIGIVE.DTO
{
    /// <summary>
    ///     DTO de cliente: transporta los datos de un cliente entre las capas.
    ///     Hereda de <see cref="Persona"/> (Id, Nombre, Telefono, Correo).
    ///     Corresponde a la tabla <c>clientes</c>.
    /// </summary>
    public class ClienteDTO : Persona
    {
        /// <summary>
        ///     Constructor vacío: crea un cliente sin datos para llenarlo después.
        /// </summary>
        public ClienteDTO()
        {
        }

        /// <summary>
        ///     Constructor con datos: se los pasa a la clase base <see cref="Persona"/>.
        /// </summary>
        /// <param name="id">Identificador del cliente.</param>
        /// <param name="nombre">Nombre completo.</param>
        /// <param name="telefono">Teléfono (puede ir vacío).</param>
        /// <param name="correo">Correo (puede ir vacío).</param>
        public ClienteDTO(int id, string nombre, string telefono, string correo)
            : base(id, nombre, telefono, correo)
        {
        }

        /// <summary>
        ///     Devuelve la información completa del cliente (se muestra con el botón "Ver información").
        /// </summary>
        /// <returns>Texto de varias líneas con los datos del cliente.</returns>
        public override string ObtenerInformacion()
        {
            return "Cliente #" + Id + "\nNombre: " + Nombre + "\nTeléfono: " + Telefono + "\nCorreo: " + Correo;
        }

        /// <summary>
        ///     Texto que se muestra cuando el cliente aparece en un ComboBox.
        /// </summary>
        /// <returns>El nombre del cliente.</returns>
        public override string ToString()
        {
            return Nombre;
        }
    }
}
