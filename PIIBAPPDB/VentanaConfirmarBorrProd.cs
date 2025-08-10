using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarBorrProd : Form
    {
        SqlConnection conn = DataAccess.getConn();
        private static string strComm = null;
        SqlCommand comm = null;

        public VentanaConfirmarBorrProd()
        {
            InitializeComponent();
        }

        private void VentanaConfirmarBorrProd_Load(object sender, EventArgs e)
        {
            CenterToParent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string productoID = MenuProductos.CodigoBarra;

            // Verificar si el producto existe en la tabla Productos
            string strCom = "SELECT TOP 1 id_producto FROM Productos WHERE id_producto = @CodigoBarra";
            comm = new SqlCommand(strCom, conn);
            comm.Parameters.AddWithValue("@CodigoBarra", productoID);
            conn.Open();
            object resultado = comm.ExecuteScalar();
            conn.Close();

            if (resultado == null)
            {
                MessageBox.Show("¡¡ERROR!! No existe el Producto");
                return;
            }

            // Eliminar el producto de la tabla InventarioGuayaquil
            string deleteInventarioGuayaquilCommand = "DELETE FROM InventarioGuayaquil WHERE id_producto = @CodigoBarra";
            comm = new SqlCommand(deleteInventarioGuayaquilCommand, conn);
            comm.Parameters.AddWithValue("@CodigoBarra", productoID);
            conn.Open();
            comm.ExecuteNonQuery();
            conn.Close();

            // Eliminar el producto de la tabla InventarioQuito
            string deleteInventarioQuitoCommand = "DELETE FROM InventarioQuito WHERE id_producto = @CodigoBarra";
            comm = new SqlCommand(deleteInventarioQuitoCommand, conn);
            comm.Parameters.AddWithValue("@CodigoBarra", productoID);
            conn.Open();
            comm.ExecuteNonQuery();
            conn.Close();

            // Eliminar el producto de la tabla Productos
            string deleteProductoCommand = "DELETE FROM Productos WHERE id_producto = @CodigoBarra";
            comm = new SqlCommand(deleteProductoCommand, conn);
            comm.Parameters.AddWithValue("@CodigoBarra", productoID);
            conn.Open();
            int rowsAffected = comm.ExecuteNonQuery();
            conn.Close();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha eliminado el producto con éxito");
            }
            else
            {
                MessageBox.Show("¡¡ERROR!! No se pudo eliminar el producto");
            }
        }
    }
}
