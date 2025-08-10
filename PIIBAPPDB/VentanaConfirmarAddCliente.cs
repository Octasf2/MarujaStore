using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaConfirmarAddCliente : Form
    {
        static SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        public VentanaConfirmarAddCliente()
        {
            InitializeComponent();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open(); // Asegúrate de que la conexión esté abierta antes de ejecutar el comando
                }

                comm.ExecuteNonQuery();
                MessageBox.Show("El cliente fue ingresado con éxito");
                this.btnConfirmar.Enabled = false;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show(" ¡¡ERROR!!, El cliente ya existe");
                    this.btnConfirmar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("¡¡ERROR!! " + ex.Message);
                }
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close(); // Asegúrate de cerrar la conexión en el bloque finally
                }
            }
        }

        private void VentanaConfirmarAddCliente_Load(object sender, EventArgs e)
        {
            CenterToParent();

            if (conn.State == ConnectionState.Closed)
            {
                conn.Open(); // Asegúrate de que la conexión esté abierta antes de configurar el comando
            }

            string strComm = "sp_InsertarCliente";
            comm = new SqlCommand(strComm, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@IDCliente", MenuClientes.IdCliente);
            comm.Parameters.AddWithValue("@PrimerNombre", MenuClientes.PrimerNombre);
            comm.Parameters.AddWithValue("@PrimerApellido", MenuClientes.PrimerApellido);
            comm.Parameters.AddWithValue("@Direccion", MenuClientes.Direccion);
            comm.Parameters.AddWithValue("@Telefono", MenuClientes.Telefono);
            comm.Parameters.AddWithValue("@IdSucursal", 2);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
