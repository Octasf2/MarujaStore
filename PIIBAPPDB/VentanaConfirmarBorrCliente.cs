using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarBorrCliente : Form
    {
        public VentanaConfirmarBorrCliente()
        {
            InitializeComponent();
        }

        SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                // Comprobar si el cliente existe
                string strCom = "SELECT TOP 1 id_cliente FROM ClienteGuayaquil WHERE id_cliente = @IdCliente";
                comm = new SqlCommand(strCom, conn);
                comm.Parameters.AddWithValue("@IdCliente", MenuClientes.IdCliente);
                conn.Open();
                object resultado = comm.ExecuteScalar();
                conn.Close();

                if (resultado == null)
                {
                    MessageBox.Show("¡¡ERROR!!, No existe el Cliente");
                }
                else
                {
                    // Usar el procedimiento almacenado para eliminar el cliente
                    comm = new SqlCommand("sp_EliminarCliente", conn);
                    comm.CommandType = CommandType.StoredProcedure;
                    comm.Parameters.AddWithValue("@IdCliente", MenuClientes.IdCliente);

                    conn.Open();
                    comm.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Se ha eliminado el Cliente con éxito");
                    this.btnConfirmar.Enabled = false;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("¡¡ERROR!! " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Este método parece no estar en uso
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Este método parece no estar en uso
        }

        private void VentanaConfirmarBorrCliente_Load(object sender, EventArgs e)
        {
            // Cualquier inicialización adicional para el formulario
        }
    }
}

