namespace SIGIVE.Excepciones
{
    /// <summary>
    ///     Excepción personalizada: se lanza cuando se quiere vender más unidades de las que hay en stock.
    /// </summary>
    /// <remarks>
    ///     Por qué una excepción propia: así el formulario puede atraparla aparte
    ///     (<c>catch (StockInsuficienteException)</c>) y mostrar un aviso amigable,
    ///     sin confundirla con un error inesperado del programa.
    /// </remarks>
    public class StockInsuficienteException : Exception
    {
        /// <summary>
        ///     Crea la excepción con el mensaje que verá el usuario.
        /// </summary>
        /// <param name="mensaje">Texto del aviso (ej: "Solo hay 3 unidades de Agua 600ml.").</param>
        public StockInsuficienteException(string mensaje)
            : base(mensaje)
        {
        }
    }
}
