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
    public partial class VentanaIniciarSecion : Form
    {
        SqlConnection conn = DataAccess.getConn();
        private static string strComm = null;
        SqlCommand comm = null;

        public VentanaIniciarSecion()
        {
            InitializeComponent();
            txtContraseña.PasswordChar = '*';
        }

        private void EnableUpdateButton()
        {
            bool allFieldsFilled = !string.IsNullOrWhiteSpace(txtUsuario.Text) &&
                                   !string.IsNullOrWhiteSpace(txtContraseña.Text);
            btnIniciar.Enabled = allFieldsFilled;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Comprobar si el usuario y la contraseña coinciden con nombre_empleado
                string strCom = "SELECT nombre_empleado FROM EmpleadoGuayaquil WHERE nombre_empleado = @usuario AND nombre_empleado = @contraseña";
                comm = new SqlCommand(strCom, conn);
                comm.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                comm.Parameters.AddWithValue("@contraseña", txtContraseña.Text);

                conn.Open();
                object resultado = comm.ExecuteScalar();
                conn.Close();

                if (resultado != null)
                {
                    FrmVentanaPrincipal VP = new FrmVentanaPrincipal();
                    VP.txtUser.Text = this.txtUsuario.Text;
                    VP.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos, por favor verifique sus datos");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("¡¡ERROR!! " + ex.Message);
            }
        }

        private void VentanaIniciarSecion_Load(object sender, EventArgs e)
        {
            EnableUpdateButton();
            CenterToScreen();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '_' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '$' && e.KeyChar != '@' && e.KeyChar != '!' && e.KeyChar != '%' && e.KeyChar != '#' && e.KeyChar != '.' && e.KeyChar != '_' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }
    }
}

