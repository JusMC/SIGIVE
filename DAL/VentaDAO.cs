using MySql.Data.MySqlClient;
using SIGIVE.DAL.Interfaces;
using SIGIVE.DTO;
using SIGIVE.Excepciones;

namespace SIGIVE.DAL
{
    /// <summary>
    ///     DAO de ventas: guarda la venta (cabecera + detalles) y descuenta el stock.
    /// </summary>
    public class VentaDAO : IVentaRepositorio
    {
        // Consulta base de los detalles: trae también el nombre del producto
        private const string SelectDetalle =
            "SELECT d.id, d.venta_id, d.producto_codigo, p.nombre AS producto_nombre, " +
            "d.cantidad, d.precio_unitario, d.subtotal " +
            "FROM detalle_venta d INNER JOIN productos p ON p.codigo = d.producto_codigo ";

        /// <summary>
        ///     Guarda la venta completa. Usa una transacción: o se guarda TODO
        ///     (venta, detalles y stock) o no se guarda NADA si algo falla.
        /// </summary>
        public void Registrar(VentaDTO venta)
        {
            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                MySqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    // 1. Guardar la cabecera de la venta
                    string queryVenta = "INSERT INTO ventas (fecha, cliente_id, total) VALUES (@fecha, @cliente, @total)";
                    using (MySqlCommand cmd = new MySqlCommand(queryVenta, conn, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@fecha", venta.Fecha);
                        cmd.Parameters.AddWithValue("@cliente", venta.ClienteId);
                        cmd.Parameters.AddWithValue("@total", venta.Total);
                        cmd.ExecuteNonQuery();
                        venta.Id = (int)cmd.LastInsertedId;
                    }

                    // 2. Por cada producto: descontar stock y guardar el detalle
                    foreach (DetalleVentaDTO detalle in venta.Detalles)
                    {
                        // Solo descuenta si todavía hay stock suficiente.
                        // Por qué se revisa aquí y no solo en la BLL: si dos personas venden el último
                        // producto al mismo tiempo, las dos pasarían la validación de la BLL. Con el
                        // "AND stock >= @cantidad" MySQL solo deja ganar a una; la otra afecta 0 filas,
                        // se lanza la excepción y la transacción deshace toda esa venta.
                        string queryStock = "UPDATE productos SET stock = stock - @cantidad WHERE codigo = @codigo AND stock >= @cantidad";
                        using (MySqlCommand cmd = new MySqlCommand(queryStock, conn, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                            cmd.Parameters.AddWithValue("@codigo", detalle.ProductoCodigo);

                            int filasAfectadas = cmd.ExecuteNonQuery();
                            if (filasAfectadas == 0)
                            {
                                throw new StockInsuficienteException("No hay stock suficiente de " + detalle.ProductoNombre + ".");
                            }
                        }

                        string queryDetalle = "INSERT INTO detalle_venta (venta_id, producto_codigo, cantidad, precio_unitario) " +
                                              "VALUES (@venta, @codigo, @cantidad, @precio)";
                        using (MySqlCommand cmd = new MySqlCommand(queryDetalle, conn, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@venta", venta.Id);
                            cmd.Parameters.AddWithValue("@codigo", detalle.ProductoCodigo);
                            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                            cmd.Parameters.AddWithValue("@precio", detalle.PrecioUnitario);
                            cmd.ExecuteNonQuery();
                            detalle.VentaId = venta.Id;
                        }
                    }

                    // 3. Todo salió bien: confirmar los cambios
                    transaccion.Commit();
                }
                catch
                {
                    // Algo falló: deshacer todo y avisar a la capa de negocio
                    transaccion.Rollback();
                    venta.Id = 0;
                    throw;
                }
            }
        }

        /// <summary>
        ///     SELECT: devuelve todas las ventas (sin detalles), de la más nueva a la más vieja.
        /// </summary>
        public List<VentaDTO> ObtenerTodas()
        {
            List<VentaDTO> lista = new List<VentaDTO>();

            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                string query = "SELECT v.id, v.fecha, v.cliente_id, c.nombre AS cliente_nombre, v.total " +
                               "FROM ventas v INNER JOIN clientes c ON c.id = v.cliente_id " +
                               "ORDER BY v.fecha DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        VentaDTO venta = new VentaDTO();
                        venta.Id = Convert.ToInt32(dr["id"]);
                        venta.Fecha = Convert.ToDateTime(dr["fecha"]);
                        venta.ClienteId = Convert.ToInt32(dr["cliente_id"]);
                        venta.ClienteNombre = dr["cliente_nombre"].ToString() ?? "";
                        venta.Total = Convert.ToDecimal(dr["total"]);
                        lista.Add(venta);
                    }
                }
            }

            return lista;
        }

        /// <summary>
        ///     SELECT: devuelve los productos vendidos en una venta (para ver el detalle o hacer reportes).
        /// </summary>
        public List<DetalleVentaDTO> ObtenerDetalles(int ventaId)
        {
            List<DetalleVentaDTO> lista = new List<DetalleVentaDTO>();

            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                string query = SelectDetalle + "WHERE d.venta_id = @venta";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@venta", ventaId);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(LeerDetalle(dr));
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        ///     SELECT: devuelve los detalles de TODAS las ventas en una sola consulta
        ///     (para los reportes; así no se hace una consulta por cada venta).
        /// </summary>
        public List<DetalleVentaDTO> ObtenerTodosLosDetalles()
        {
            List<DetalleVentaDTO> lista = new List<DetalleVentaDTO>();

            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                string query = SelectDetalle + "ORDER BY d.venta_id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(LeerDetalle(dr));
                    }
                }
            }

            return lista;
        }

        /// <summary>
        ///     Elimina (deshace) una venta y DEVUELVE el stock de sus productos.
        ///     Usa una transacción, igual que <see cref="Registrar"/>: o se hace TODO
        ///     (devolver stock, borrar detalles y borrar la venta) o no se hace NADA.
        /// </summary>
        /// <param name="ventaId">Número de la venta a eliminar.</param>
        /// <returns>true si la eliminó; false si la venta no existe (por ejemplo, otra persona ya la borró).</returns>
        public bool Eliminar(int ventaId)
        {
            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                MySqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    // 1. Revisar que la venta exista y BLOQUEARLA (FOR UPDATE).
                    //    Por qué bloquear: si dos personas eliminan la misma venta al mismo tiempo,
                    //    la segunda espera aquí hasta que la primera termine; después ya no la encuentra
                    //    y así el stock no se devuelve dos veces.
                    string queryVenta = "SELECT id FROM ventas WHERE id = @venta FOR UPDATE";
                    using (MySqlCommand cmd = new MySqlCommand(queryVenta, conn, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@venta", ventaId);
                        if (cmd.ExecuteScalar() == null)
                        {
                            transaccion.Rollback();
                            return false;
                        }
                    }

                    // 2. Leer los productos y cantidades DESDE LA BASE DE DATOS
                    //    (no desde la pantalla, que podría estar desactualizada)
                    List<DetalleVentaDTO> detalles = new List<DetalleVentaDTO>();
                    string queryDetalles = "SELECT producto_codigo, cantidad FROM detalle_venta WHERE venta_id = @venta";
                    using (MySqlCommand cmd = new MySqlCommand(queryDetalles, conn, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@venta", ventaId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                DetalleVentaDTO detalle = new DetalleVentaDTO();
                                detalle.ProductoCodigo = dr["producto_codigo"].ToString() ?? "";
                                detalle.Cantidad = Convert.ToInt32(dr["cantidad"]);
                                detalles.Add(detalle);
                            }
                        }
                        // El reader se cierra aquí: MySQL no deja ejecutar otro comando con un reader abierto
                    }

                    // 3. Devolver el stock de cada producto (lo contrario de Registrar)
                    foreach (DetalleVentaDTO detalle in detalles)
                    {
                        string queryStock = "UPDATE productos SET stock = stock + @cantidad WHERE codigo = @codigo";
                        using (MySqlCommand cmd = new MySqlCommand(queryStock, conn, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                            cmd.Parameters.AddWithValue("@codigo", detalle.ProductoCodigo);

                            // No debería pasar (la llave foránea no deja borrar productos vendidos),
                            // pero si el producto no existe, mejor cancelar todo que perder ese stock
                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new InvalidOperationException("No se encontró el producto " + detalle.ProductoCodigo +
                                                                    " para devolverle el stock.");
                            }
                        }
                    }

                    // 4. Borrar los detalles y después la cabecera.
                    //    (detalle_venta tiene ON DELETE CASCADE, pero se borran a propósito para que quede claro)
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM detalle_venta WHERE venta_id = @venta", conn, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@venta", ventaId);
                        cmd.ExecuteNonQuery();
                    }

                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM ventas WHERE id = @venta", conn, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@venta", ventaId);
                        cmd.ExecuteNonQuery();
                    }

                    // 5. Todo salió bien: confirmar los cambios
                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    // Algo falló: deshacer todo (el stock y la venta quedan como estaban)
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        ///     Convierte la fila actual del reader en un DetalleVentaDTO.
        /// </summary>
        private DetalleVentaDTO LeerDetalle(MySqlDataReader dr)
        {
            DetalleVentaDTO detalle = new DetalleVentaDTO();
            detalle.Id = Convert.ToInt32(dr["id"]);
            detalle.VentaId = Convert.ToInt32(dr["venta_id"]);
            detalle.ProductoCodigo = dr["producto_codigo"].ToString() ?? "";
            detalle.ProductoNombre = dr["producto_nombre"].ToString() ?? "";
            detalle.Cantidad = Convert.ToInt32(dr["cantidad"]);
            detalle.PrecioUnitario = Convert.ToDecimal(dr["precio_unitario"]);
            detalle.Subtotal = Convert.ToDecimal(dr["subtotal"]);
            return detalle;
        }
    }
}
