using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class MenuEmpleados : Form
    {
        SqlConnection conn = DataAccess.getConn();
        private static string strComm = null;
        SqlCommand comm = null;

        public MenuEmpleados()
        {
            InitializeComponent();
        }

        public static string IdEmpleado = "";
        public static string PrimerNombre = "";
        public static string PrimerApellido = "";
        public static string Telefono = "";
        public static string Sucursal = "";

        private void VentanaEmpleados_Load(object sender, EventArgs e)
        {

            strComm = "sp_BuscarEmpleadoGuayaquil";
            SqlCommand cmd = new SqlCommand(strComm, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Buscar", "");
            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridViewEmpleados.DataSource = tabla;
        }

        private void EnableUpdateButton()
        {
            bool allFieldsFilled = !string.IsNullOrWhiteSpace(txtPrimerNombre.Text) &&
                                   !string.IsNullOrWhiteSpace(txtPrimerApellido.Text) &&
                                   !string.IsNullOrWhiteSpace(txtTelef.Text) &&
                                   !string.IsNullOrWhiteSpace(txtID.Text);
            btnAgregar.Enabled = allFieldsFilled;
        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPrimerNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtPrimerApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtTelef_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtTelef.Text.Length >= 13 && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (txtTelef.Text.Length >= 10 && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtPrimerNombre_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtPrimerApellido_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtTelef_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtSucursal_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            bool errorEnTelefono = false;

            string input = txtTelef.Text;
            if (input.Length < 2 || input.Substring(0, 2) != "09" || input.Length != 10)
            {
                MessageBox.Show("El numero celular es invalido, debe comenzar con 09 y tener 10 digitos");
                errorEnTelefono = true;
            }

            if (!errorEnTelefono)
            {
                Form Confirmar = new VentanaConfirmarAddEmple();
                IdEmpleado = txtID.Text;
                PrimerNombre = txtPrimerNombre.Text;
                PrimerApellido = txtPrimerApellido.Text;
                Telefono = txtTelef.Text;
                Sucursal = txtSucursal.Text;
                Confirmar.ShowDialog();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            strComm = "sp_BuscarEmpleadoGuayaquil";
            SqlCommand cmd = new SqlCommand("sp_BuscarEmpleadoGuayaquil", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Buscar", this.txtCajaBuscar.Text);
            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridViewEmpleados.DataSource = tabla;
            conn.Close();
        }

        private void txtCajaBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (txtCajaBuscar.Text.Length >= 10 && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (e.KeyChar == (char)Keys.Enter)
            {
                strComm = "sp_BuscarEmpleadoGuayaquil";
                SqlCommand cmd = new SqlCommand(strComm, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Buscar", this.txtCajaBuscar.Text);
                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dataGridViewEmpleados.DataSource = tabla;
                txtCajaBuscar.Clear();
                e.Handled = true;
            }
        }

        private void txtCajaBuscar_TextChanged(object sender, EventArgs e) { }

        private void dataGridViewEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewEmpleados.SelectedCells.Count > 0)
            {
                string contenidoCelda = dataGridViewEmpleados.SelectedCells[0].Value.ToString();
                txtID.Text = contenidoCelda;
                txtPrimerNombre.Text = dataGridViewEmpleados.SelectedCells[1].Value?.ToString();
                txtPrimerApellido.Text = dataGridViewEmpleados.SelectedCells[2].Value?.ToString();
                txtSucursal.Text = dataGridViewEmpleados.SelectedCells[3].Value?.ToString();
                txtTelef.Text = dataGridViewEmpleados.SelectedCells[4].Value?.ToString();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una celda válida.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool errorEnTelefono = false;

            string input = txtTelef.Text;
            if (input.Length < 2 || input.Substring(0, 2) != "09" || input.Length != 10)
            {
                MessageBox.Show("El numero celular es invalido, debe comenzar con 09 y tener 10 digitos");
                errorEnTelefono = true;
            }

            string strCom = "SELECT TOP 1 id_empleado FROM EmpleadoGuayaquil WHERE id_empleado = '" + this.txtID.Text + "'";
            comm = new SqlCommand(strCom, conn);
            conn.Open();
            object resultado = comm.ExecuteScalar();
            conn.Close();

            if (!errorEnTelefono)
            {
                Form Confirmar = new VentanaConfirmarModEmple();
                IdEmpleado = txtID.Text;
                PrimerNombre = txtPrimerNombre.Text;
                PrimerApellido = txtPrimerApellido.Text;
                Telefono = txtTelef.Text;
                Sucursal = txtSucursal.Text;
                Confirmar.ShowDialog();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Form Confirmar = new VentanaConfirmarBorrEmple();
            PrimerNombre = txtPrimerNombre.Text;
            Confirmar.ShowDialog();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtPrimerNombre.Clear();
            txtPrimerApellido.Clear();
            txtTelef.Clear();
            txtSucursal.Clear();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

