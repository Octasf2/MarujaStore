using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarAddProd : Form
    {
        public VentanaConfirmarAddProd()
        {
            InitializeComponent();
        }

        static SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        public static string SedeSeleccionada = "";

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                comm.ExecuteNonQuery();
                MessageBox.Show("Producto agregado exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar el producto: " + ex.Message);
            }
            finally
            {
                conn.Close();
                this.Close();
            }
        }

        private void VentanaConfirmarAddProd_Load(object sender, EventArgs e)
        {
            CenterToParent();
            conn.Open();

            // Seleccionar el procedimiento almacenado basado en la sede
            string strComm = MenuProductos.SedeSeleccionada == "Guayaquil" ?
                             "sp_InsertarProductoConInventario" :
                             "sp_InsertarProductoConInventarioQ";

            comm = new SqlCommand(strComm, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@CodigoBarra", MenuProductos.CodigoBarra);
            comm.Parameters.AddWithValue("@NombreProducto", MenuProductos.NombreProducto);
            comm.Parameters.AddWithValue("@Precio", MenuProductos.PrecioXpaquete);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

