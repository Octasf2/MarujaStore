using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarAddEmple : Form
    {
        public VentanaConfirmarAddEmple()
        {
            InitializeComponent();
        }

        static SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        private void VentanaConfirmarAddEmple_Load(object sender, EventArgs e)
        {
            CenterToParent();
            conn.Open();

            string strComm = "sp_InsertarEmpleado";
            comm = new SqlCommand(strComm, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ID_EMPLEADO", MenuEmpleados.IdEmpleado);
            comm.Parameters.AddWithValue("@NOMBRE_EMPLEADO", MenuEmpleados.PrimerNombre);
            comm.Parameters.AddWithValue("@APELLIDO_EMPLEADO", MenuEmpleados.PrimerApellido);
            comm.Parameters.AddWithValue("@ID_SUCURSAL", 2); // Asume que la sucursal es 2, ajusta según sea necesario
            comm.Parameters.AddWithValue("@TELEFONO", MenuEmpleados.Telefono);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                // Ejecutar el procedimiento almacenado
                comm.ExecuteNonQuery();
                MessageBox.Show("El Empleado fue ingresado con éxito");
                this.btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Código de error para violación de clave única
                {
                    MessageBox.Show("¡¡ERROR!! El Empleado ya existe");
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

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

