using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarModEmple : Form
    {
        static SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        public VentanaConfirmarModEmple()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void VentanaConfirmarModEmple_Load(object sender, EventArgs e)
        {
            CenterToParent();
            conn.Open();

            string strComm = "sp_ModificarEmpleado";
            comm = new SqlCommand(strComm, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ID_EMPLEADO", MenuEmpleados.IdEmpleado);
            comm.Parameters.AddWithValue("@NOMBRE_EMPLEADO", MenuEmpleados.PrimerNombre);
            comm.Parameters.AddWithValue("@APELLIDO_EMPLEADO", MenuEmpleados.PrimerApellido);
            comm.Parameters.AddWithValue("@ID_SUCURSAL", 2); // Ajusta según sea necesario
            comm.Parameters.AddWithValue("@TELEFONO", MenuEmpleados.Telefono);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                comm.ExecuteNonQuery();
                MessageBox.Show("El empleado fue modificado con éxito");
                this.btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Código de error para violación de clave única
                {
                    MessageBox.Show(" ¡¡ERROR!!, El empleado ya existe");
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
