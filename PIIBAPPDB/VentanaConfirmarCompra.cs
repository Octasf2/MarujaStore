using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarCompra : Form
    {
        static SqlConnection conn = DataAccess.getConn();
        SqlCommand com = null;

        public VentanaConfirmarCompra()
        {
            InitializeComponent();
        }
        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                string procedimiento = MenuCompras.SedeSeleccionada == "Guayaquil" ? "sp_ActualizarStock" : "sp_ActualizarStockQ";

                using (SqlCommand com = new SqlCommand(procedimiento, conn))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@CodigoBarra", MenuCompras.CodigoBarra);
                    com.Parameters.AddWithValue("@Cantidad", int.Parse(MenuCompras.Cantidad));

                    conn.Open();
                    com.ExecuteNonQuery(); // Ejecutar el procedimiento almacenado
                    conn.Close();
                }

                MessageBox.Show("El stock fue actualizado exitosamente");
                this.btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("¡¡ERROR!!, Ocurrió un problema al realizar la compra.");
                }
                else
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
            finally
            {
                conn.Close(); // Asegúrate de cerrar la conexión en el bloque finally
            }
        }

        private void VentanaConfirmarCompra_Load(object sender, EventArgs e)
        {
            // Simulación de cálculos en la interfaz
            Random random = new Random();
            double numeroAleatorio = random.NextDouble() * 99 + 1;
            double VxP = Math.Round(numeroAleatorio, 2);

            double cant = int.Parse(MenuCompras.Cantidad);
            double cantidad = Math.Round(cant, 2);

            double total1 = (cantidad * VxP);
            double semitotal = Math.Round(total1, 2);

            double iv = (semitotal * 12) / 100;
            double iva = Math.Round(iv, 2);

            double total2 = (semitotal + iva);
            double totalfinal = Math.Round(total2, 2);

            // Mostrar los valores calculados en los TextBox correspondientes
            txtIva.Text = iva.ToString();
            txtPrecioPaquete.Text = VxP.ToString();
            txtCostoPrevio.Text = semitotal.ToString();
            txtCantidad.Text = cantidad.ToString();
            txtMontoTotal.Text = totalfinal.ToString();

            // Centrar la ventana en la pantalla
            CenterToParent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            conn.Close();
            this.Close();
        }
    }
}

