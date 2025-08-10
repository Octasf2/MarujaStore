using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarModProd : Form
    {
        static SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        public VentanaConfirmarModProd()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                comm.ExecuteNonQuery();
                MessageBox.Show("El Producto fue Modificado con éxito");
                this.btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(" ¡¡ERROR!!, El producto ya existe");
                    this.btnConfirmar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Error al modificar el producto: " + ex.Message);
                }
            }
            conn.Close();
        }

        private void VentanaConfirmarModProd_Load(object sender, EventArgs e)
        {
            CenterToParent();
            conn.Open();

            // Determina qué procedimiento usar basado en la sede seleccionada
            string strComm = MenuProductos.SedeSeleccionada == "Guayaquil" ?
                             "sp_ModificarProducto" :
                             "sp_ModificarProductoQ";

            comm = new SqlCommand(strComm, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@CodigoBarra", MenuProductos.CodigoBarra);
            comm.Parameters.AddWithValue("@NombreProducto", MenuProductos.NombreProducto);
            comm.Parameters.AddWithValue("@PrecioPaquete", MenuProductos.PrecioXpaquete);
        }
    }
}

