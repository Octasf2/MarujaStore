using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarVenta : Form
    {
        private SqlConnection conn;
        private string idFactura; // Asignar desde la ventana anterior

        public VentanaConfirmarVenta(string idFactura)
        {
            InitializeComponent();
            conn = DataAccess.getConn();
            this.idFactura = idFactura;
        }

        private void VentanaConfirmarVenta_Load(object sender, EventArgs e)
        {
            CargarDatosFactura();
        }

        private void CargarDatosFactura()
        {
            try
            {
                // Obtener detalles de la factura
                string queryFactura = "sp_GetFacturaDetails";
                using (SqlCommand cmd = new SqlCommand(queryFactura, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdFactura", idFactura);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtIdFactura.Text = reader["id_factura"].ToString();
                            txtNumFactura.Text = reader["num_factura"].ToString();
                            txtIdEmpleado.Text = reader["id_empleado"].ToString();
                        }
                    }
                    conn.Close();
                }

                // Obtener detalles del empleado
                string queryEmpleado = "sp_GetEmpleadoName";
                using (SqlCommand cmd = new SqlCommand(queryEmpleado, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEmpleado", txtIdEmpleado.Text);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtNombreEmpleado.Text = reader["nombre_empleado"].ToString();
                        }
                    }
                    conn.Close();
                }

                // Obtener detalles del producto
                string queryDetalles = "sp_GetDetalles";
                using (SqlCommand cmd = new SqlCommand(queryDetalles, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdFactura", idFactura);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtPrecioDetalle.Text = reader["precio_detalle"].ToString();
                            txtUnidades.Text = reader["unidades"].ToString();
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos de la factura: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal totalDecimal = decimal.Parse(txtUnidades.Text);
                decimal ivaDecimal = decimal.Parse(txtPrecioDetalle.Text);

                // Configura y ejecuta el procedimiento almacenado sp_Vender
                string strComm = "sp_Vender";
                using (SqlCommand comm = new SqlCommand(strComm, conn))
                {
                    comm.CommandType = CommandType.StoredProcedure;
                    comm.Parameters.AddWithValue("@Total", totalDecimal);
                    comm.Parameters.AddWithValue("@IVA", ivaDecimal);
                    conn.Open();
                    comm.ExecuteNonQuery();
                    conn.Close();
                }

                // Configura y ejecuta el procedimiento almacenado sp_ItemV
                string Comm = "sp_ItemV";
                using (SqlCommand com = new SqlCommand(Comm, conn))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    com.ExecuteNonQuery();
                    conn.Close();
                }

                // Configura y ejecuta el procedimiento almacenado sp_actualizarCantProductoV
                string Com = "sp_actualizarCantProductoV";
                using (SqlCommand co = new SqlCommand(Com, conn))
                {
                    co.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    co.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("La venta fue realizada exitosamente");
                btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("¡¡ERROR!!, El cliente no existe");
                    btnConfirmar.Enabled = false;
                }
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            conn.Close();
            this.Close();
        }
    }
}
