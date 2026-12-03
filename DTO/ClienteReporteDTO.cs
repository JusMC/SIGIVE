namespace SIGIVE.DTO
{
    /// <summary>
    ///     Fila del reporte de clientes: datos del cliente y cuánto ha comprado.
    ///     No es una tabla de la base de datos: lo calcula <c>ReporteBLL</c>.
    /// </summary>
    public class ClienteReporteDTO
    {
        /// <summary>
        ///     Identificador del cliente.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Nombre del cliente.
        /// </summary>
        public string Nombre { get; set; } = "";

        /// <summary>
        ///     Teléfono del cliente.
        /// </summary>
        public string Telefono { get; set; } = "";

        /// <summary>
        ///     Correo del cliente.
        /// </summary>
        public string Correo { get; set; } = "";

        /// <summary>
        ///     Cantidad de ventas hechas al cliente en el rango de fechas.
        /// </summary>
        public int CantidadCompras { get; set; }

        /// <summary>
        ///     Suma de los totales de sus ventas en el rango de fechas.
        /// </summary>
        public decimal TotalComprado { get; set; }

        /// <summary>
        ///     Constructor vacío.
        /// </summary>
        public ClienteReporteDTO()
        {
        }
    }
}
