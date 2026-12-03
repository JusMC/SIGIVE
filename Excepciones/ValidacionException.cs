namespace SIGIVE.Excepciones
{
    /// <summary>
    ///     Excepción personalizada: se lanza cuando un dato que escribió el usuario no es válido
    ///     (nombre vacío, correo sin @, precio negativo, etc.).
    /// </summary>
    /// <remarks>
    ///     Por qué una excepción propia: separa los errores del USUARIO (se muestra un aviso con
    ///     el mensaje) de los errores del PROGRAMA (se guardan en errores.log y se muestra
    ///     un mensaje genérico). Las reglas viven en la BLL; el formulario solo atrapa y muestra.
    /// </remarks>
    public class ValidacionException : Exception
    {
        /// <summary>
        ///     Crea la excepción con el mensaje que verá el usuario.
        /// </summary>
        /// <param name="mensaje">Texto del aviso (ej: "El nombre es obligatorio.").</param>
        public ValidacionException(string mensaje)
            : base(mensaje)
        {
        }
    }
}
