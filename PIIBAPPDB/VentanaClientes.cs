using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class MenuClientes : Form
    {
        public MenuClientes()
        {
            InitializeComponent();
        }

        public static string IdCliente = "";
        public static string PrimerNombre = "";
        public static string PrimerApellido = "";
        public static string Telefono = "";
        public static string Direccion = "";
        public static string Sucursal = "";

        private void MenuClientes_Load(object sender, EventArgs e)
        {
            strComm = "sp_BuscarNombre_cliente";
            SqlCommand cmd = new SqlCommand(strComm, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Buscar", "");
            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridViewClientes.DataSource = tabla;
            EnableUpdateButton();
            dataGridViewClientes.ReadOnly = true;
        }

        SqlConnection conn = DataAccess.getConn();
        private static string strComm = null;
        SqlCommand comm = null;

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            strComm = "sp_BuscarNombre_cliente";
            SqlCommand cmd = new SqlCommand(strComm, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Buscar", this.txtCajaBuscar.Text);
            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridViewClientes.DataSource = tabla;
        }

        private void txtCajaBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (txtCajaBuscar.Text.Length >= 13 && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (e.KeyChar == (char)Keys.Enter)
            {
                strComm = "sp_BuscarNombre_cliente";
                SqlCommand cmd = new SqlCommand("sp_BuscarNombre_cliente", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Buscar", this.txtCajaBuscar.Text);
                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dataGridViewClientes.DataSource = tabla;
                conn.Close();
                e.Handled = true;
            }
        }

        private void EnableUpdateButton()
        {
            bool allFieldsFilled = !string.IsNullOrWhiteSpace(txtPrimerNombre.Text) &&
                                   !string.IsNullOrWhiteSpace(txtPrimerApellido.Text) &&
                                   !string.IsNullOrWhiteSpace(txtDir.Text) &&
                                   !string.IsNullOrWhiteSpace(txtTelef.Text) &&
                                   !string.IsNullOrWhiteSpace(txtID.Text); // Verifica también el ID
            btnAgregar.Enabled = allFieldsFilled;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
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
                Form Confirmar = new VentanaConfirmarAddCliente();
                IdCliente = txtID.Text;  // Asigna el valor de txtID a la variable IdCliente
                PrimerNombre = txtPrimerNombre.Text;
                PrimerApellido = txtPrimerApellido.Text;
                Telefono = txtTelef.Text;
                Direccion = txtDir.Text;
                Sucursal = txtsucursal.Text;
                Confirmar.ShowDialog();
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

        private void txtDir_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtSucursal_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();  // Llama a la función para habilitar el botón si el ID cambia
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
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (txtTelef.Text.Length >= 10 && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtDir_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '_' && e.KeyChar != ' ' && e.KeyChar != '\b')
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

        private void btnModificar_Click(object sender, EventArgs e)
        {
            bool errorEnTelefono = false;
            bool errorEnId = false;

            string input = txtTelef.Text;
            if (input.Length < 2 || input.Substring(0, 2) != "09" || input.Length != 10)
            {
                MessageBox.Show("El numero celular es invalido, debe comenzar con 09 y tener 10 digitos");
                errorEnTelefono = true;
            }

            string strCom = "SELECT TOP 1 id_cliente FROM ClienteGuayaquil WHERE id_cliente = '" + this.txtID.Text + "'";
            comm = new SqlCommand(strCom, conn);
            conn.Open();
            object resultado = comm.ExecuteScalar();
            conn.Close();

            if (resultado == null)
            {
                MessageBox.Show("¡¡ERROR!!, no puedes modificar.");
                errorEnId = true;
            }

            if (!errorEnTelefono && !errorEnId)
            {
                Form Confirmar = new VentanaConfirmarModCliente();
                IdCliente = txtID.Text;  // Asigna el valor de txtID a la variable IdCliente
                PrimerNombre = txtPrimerNombre.Text;
                PrimerApellido = txtPrimerApellido.Text;
                Telefono = txtTelef.Text;
                Direccion = txtDir.Text;
                Sucursal = txtsucursal.Text;
                Confirmar.ShowDialog();
            }
        }

        private void dataGridViewClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewClientes.SelectedRows.Count > 0)
            {
                btnModificar.Enabled = true;
            }
        }

        private void dataGridViewClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string contenidoCelda = dataGridViewClientes.SelectedCells[0].Value.ToString(); // Contenido de la celda [0]
            txtID.Text = contenidoCelda;  // Asigna el valor de la celda seleccionada a txtID
            txtPrimerNombre.Text = dataGridViewClientes.SelectedCells[1].Value.ToString();
            txtPrimerApellido.Text = dataGridViewClientes.SelectedCells[2].Value.ToString();
            txtTelef.Text = dataGridViewClientes.SelectedCells[3].Value.ToString();
            txtDir.Text = dataGridViewClientes.SelectedCells[4].Value.ToString();
            txtsucursal.Text = dataGridViewClientes.SelectedCells[5].Value.ToString();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Form Confirmar = new VentanaConfirmarBorrCliente();
            PrimerNombre = txtPrimerNombre.Text;
            Confirmar.ShowDialog();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtPrimerNombre.Clear();
            txtPrimerApellido.Clear();
            txtTelef.Clear();
            txtDir.Clear();
            txtsucursal.Clear();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

