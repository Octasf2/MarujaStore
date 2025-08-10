using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarBorrEmple : Form
    {
        SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        public VentanaConfirmarBorrEmple()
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
                MessageBox.Show("El empleado fue eliminado con éxito");
                this.btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Código de error para violación de clave única
                {
                    MessageBox.Show(" ¡¡ERROR!!, El empleado no existe");
                }
                else
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
                this.btnConfirmar.Enabled = false;
            }
            finally
            {
                conn.Close();
            }
        }

        private void VentanaConfirmarBorrEmple_Load(object sender, EventArgs e)
        {
            CenterToParent();
            conn.Open();
            // Llamar al procedimiento almacenado para eliminar
            string strComm = "sp_EliminarEmpleadoGuayaquil";
            comm = new SqlCommand(strComm, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ID_EMPLEADO", MenuEmpleados.IdEmpleado);
            comm.Parameters.AddWithValue("@ID_SUCURSAL", 2); // Asumiendo que la sucursal es siempre 2 para Guayaquil

        }
    }
}
