using SIGIVE.DAL;

namespace SIGIVE.Views
{
    /// <summary>
    ///     Formulario principal: menú que abre cada módulo del sistema.
    /// </summary>
    public partial class FormPrincipal : Form
    {
        /// <summary>
        ///     Crea el menú principal. La prueba de conexión a MySQL se hace en el evento Load.
        /// </summary>
        public FormPrincipal()
        {
            InitializeComponent();
        }

        // Al abrir el programa se revisa si hay conexión con MySQL
        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            if (ConexionBD.ProbarConexion() == false)
            {
                Mensajes.Advertencia("No se pudo conectar a la base de datos.\n" +
                                     "Revise que MySQL esté encendido y la cadena de conexión en DAL/ConexionBD.cs.");
            }
        }

        // Abre el módulo de clientes. ShowDialog bloquea el menú hasta que se cierre
        private void btnClientes_Click(object sender, EventArgs e)
        {
            // using: libera el formulario cuando se cierra
            using (FormClientes form = new FormClientes())
            {
                form.ShowDialog();
            }
        }

        // Abre el módulo de productos
        private void btnProductos_Click(object sender, EventArgs e)
        {
            using (FormProductos form = new FormProductos())
            {
                form.ShowDialog();
            }
        }

        // Abre el módulo de ventas
        private void btnVentas_Click(object sender, EventArgs e)
        {
            using (FormVentas form = new FormVentas())
            {
                form.ShowDialog();
            }
        }

        // Abre el módulo de reportes
        private void btnReportes_Click(object sender, EventArgs e)
        {
            using (FormReportes form = new FormReportes())
            {
                form.ShowDialog();
            }
        }

        // Cierra el programa
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
