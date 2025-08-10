using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class MenuProductos : Form
    {
        private const string PROCEDURE_GUAYAQUIL = "sp_BuscarProductos";
        private const string PROCEDURE_QUITO = "sp_BuscarProductosQ";
        private SqlConnection conn = DataAccess.getConn();
        private Random random = new Random(); // Para generar números aleatorios

        public static string CodigoBarra = "";
        public static string NombreProducto = "";
        public static decimal PrecioXpaquete;
        public static int StockDisponible;
        public static string SedeSeleccionada { get; set; }


        public MenuProductos()
        {
            InitializeComponent();
        }

        private void MenuProductos_Load(object sender, EventArgs e)
        {
            this.txtCodBarra.Text = GenerateRandomCodigoBarra(); // Generar un código de barras aleatorio
            this.txtCodBarra.ReadOnly = true; // Hacer el campo de código de barras solo lectura
            this.txtCodBarra.TabStop = false; // Eliminar el control del tabulado
            this.txtCodBarra.Enabled = false; // Desactivar el control para evitar interacción

            this.txtStock.ReadOnly = true; // Hacer el campo de stock solo lectura
            this.txtStock.TabStop = false; // Eliminar el control de tabulado
            this.txtStock.Enabled = false; // Desactivar el control para evitar interacción

            // Configurar el combo box
            cmbSede.Items.Add("Guayaquil");
            cmbSede.Items.Add("Quito");
            cmbSede.SelectedIndex = 0; // Establecer el valor por defecto
        }

        private string GenerateRandomCodigoBarra()
        {
            return random.Next(1, 101).ToString(); // Generar un número aleatorio entre 1 y 100
        }

        private void EnableUpdateButton()
        {
            bool allFieldsFilled = !string.IsNullOrWhiteSpace(txtNomProd.Text) &&
                                   !string.IsNullOrWhiteSpace(txtCodBarra.Text) &&
                                   !string.IsNullOrWhiteSpace(txtPrecio.Text);
            btnAgregar.Enabled = allFieldsFilled;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNomProd_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir letras, espacios y la tecla de retroceso
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtCodBarra_KeyPress(object sender, KeyPressEventArgs e)
        {
            // No permitir la entrada de datos en el código de barras
            e.Handled = true;
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b' && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as System.Windows.Forms.TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }

            if ((sender as System.Windows.Forms.TextBox).Text.Contains(","))
            {
                string[] parts = (sender as System.Windows.Forms.TextBox).Text.Split(',');
                if (parts.Length > 1 && parts[1].Length >= 2 && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            decimal PrecioXPaquete;
            if (decimal.TryParse(txtPrecio.Text, out PrecioXPaquete))
            {
                // Establecer la sede seleccionada en VentanaConfirmarAddProd
                VentanaConfirmarAddProd.SedeSeleccionada = cmbSede.SelectedItem.ToString();

                Form Confirmar = new VentanaConfirmarAddProd();
                NombreProducto = txtNomProd.Text;
                PrecioXpaquete = PrecioXPaquete;
                CodigoBarra = txtCodBarra.Text;
                Confirmar.ShowDialog();
            }
            else
            {
                MessageBox.Show("El precio debe ser un número decimal válido.");
            }
        }

        private void txtNomProd_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtCodBarra_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtStock_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            bool errorEnId2 = false;
            string commando = "SELECT TOP 1 id_producto FROM Productos WHERE id_producto = @IdProducto";
            using (SqlCommand comm = new SqlCommand(commando, conn))
            {
                comm.Parameters.AddWithValue("@IdProducto", this.txtCodBarra.Text);
                conn.Open();
                object respuesta = comm.ExecuteScalar();
                conn.Close();
                if (respuesta == null)
                {
                    MessageBox.Show("¡¡ERROR!!, No puedes modificar el código de barras");
                    errorEnId2 = true;
                }
            }
            if (!errorEnId2)
            {
                decimal PrecioXPaquete = decimal.Parse(txtPrecio.Text);
                Form Confirmar = new VentanaConfirmarModProd();
                NombreProducto = txtNomProd.Text;
                PrecioXpaquete = PrecioXPaquete;
                CodigoBarra = txtCodBarra.Text;
                Confirmar.ShowDialog();
            }
        }

        private void dataGridViewProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridViewProductos.ReadOnly = true;
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewProductos.Rows.Count)
            {
                DataGridViewRow row = dataGridViewProductos.Rows[e.RowIndex];

                txtNomProd.Text = row.Cells["nombre_producto"].Value.ToString();
                txtCodBarra.Text = row.Cells["id_producto"].Value.ToString();
                txtPrecio.Text = row.Cells["precio"].Value.ToString();

                // Actualizar el stock basado en la sede seleccionada
                if (SedeSeleccionada == "Guayaquil")
                {
                    txtStock.Text = row.Cells["stock_guayaquil"]?.Value?.ToString() ?? "";
                }
                else if (SedeSeleccionada == "Quito")
                {
                    txtStock.Text = row.Cells["stock_quito"]?.Value?.ToString() ?? "";
                }
            }
        }

        private void dataGridViewProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewProductos.SelectedRows.Count > 0)
            {
                btnModificar.Enabled = true;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Form Confirmar = new VentanaConfirmarBorrProd();
            CodigoBarra = txtCodBarra.Text;
            Confirmar.ShowDialog();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            this.txtCodBarra.Text = GenerateRandomCodigoBarra(); // Generar un nuevo código de barras aleatorio
            this.txtNomProd.Text = "";
            this.txtPrecio.Text = "";
            this.txtStock.Text = ""; // Limpia el campo de stock
            this.txtNomProd.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            this.txtNomProd.Text = "";
            this.txtPrecio.Text = "";
            this.txtStock.Text = ""; // Limpia el campo de stock
            this.txtNomProd.Focus();
        }

        private void cmbSede_SelectedIndexChanged(object sender, EventArgs e)
        {
            SedeSeleccionada = cmbSede.SelectedItem.ToString(); // Actualiza la propiedad estática
            string selectedProcedure = SedeSeleccionada == "Guayaquil" ? PROCEDURE_GUAYAQUIL : PROCEDURE_QUITO;
            CargarProductos(selectedProcedure);
        }

        private void CargarProductos(string procedimientoAlmacenado)
        {
            using (SqlCommand cmd = new SqlCommand(procedimientoAlmacenado, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", this.txtBuscador.Text.Trim());

                try
                {
                    conn.Open();
                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    dataGridViewProductos.DataSource = tabla;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al realizar la búsqueda: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string selectedProcedure = cmbSede.SelectedItem.ToString() == "Guayaquil" ? PROCEDURE_GUAYAQUIL : PROCEDURE_QUITO;
            CargarProductos(selectedProcedure);
        }
    }
}


