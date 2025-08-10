using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class MenuCompras : Form
    {
        private const string PROCEDURE_GUAYAQUIL = "sp_BuscarProductos";
        private const string PROCEDURE_QUITO = "sp_BuscarProductosQ";
        private SqlConnection conn = DataAccess.getConn();
        private Random random = new Random(); // Para generar números aleatorios

        public static string Fecha = "";
        public static string CodigoBarra;
        public static string Cantidad;
        public static string NombreProducto = "";
        public static string ModoPago = "";
        public static string SedeSeleccionada { get; set; }

        public MenuCompras()
        {
            InitializeComponent();
        }

        private void MenuCompras_Load(object sender, EventArgs e)
        {
            // Configurar el combo box
            cmbSede.Items.Add("Guayaquil");
            cmbSede.Items.Add("Quito");
            cmbSede.SelectedIndex = 0; // Establecer el valor por defecto

            // Cargar productos inicialmente
            CargarProductos(PROCEDURE_GUAYAQUIL);

            // Configurar fecha actual
            DateTime fechaActual = DateTime.Now;
            txtfecha.Text = fechaActual.ToString("yyyy-MM-dd");

            // Hacer DataGridView solo lectura
            dataGridViewCompras.ReadOnly = true;

            EnableUpdateButton();
        }

        private void EnableUpdateButton()
        {
            bool allFieldsFilled = !string.IsNullOrWhiteSpace(txtCodBarra.Text) &&
                                   !string.IsNullOrWhiteSpace(txtNomProd.Text) &&
                                   !string.IsNullOrWhiteSpace(txtCantidad.Text) &&
                                   (rdbEfectivo.Checked || rdbTransferencia.Checked);

            btnAceptar.Enabled = allFieldsFilled;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCodBarra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
            if (txtCodBarra.Text.Length >= 5 && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtNomProd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtCodBarra_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtNomProd_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void rdbEfectivo_CheckedChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void rdbTransferencia_CheckedChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            bool errorId = false;
            string strCom = "SELECT TOP 1 id_producto FROM InventarioGuayaquil WHERE id_producto = @CodigoBarra";
            using (SqlCommand comm = new SqlCommand(strCom, conn))
            {
                comm.Parameters.AddWithValue("@CodigoBarra", this.txtCodBarra.Text);
                conn.Open();
                object resultado = comm.ExecuteScalar();
                conn.Close();

                if (resultado == null)
                {
                    // Verificar en la tabla de Quito
                    strCom = "SELECT TOP 1 id_producto FROM InventarioQuito WHERE id_producto = @CodigoBarra";
                    using (SqlCommand commQuito = new SqlCommand(strCom, conn))
                    {
                        commQuito.Parameters.AddWithValue("@CodigoBarra", this.txtCodBarra.Text);
                        conn.Open();
                        resultado = commQuito.ExecuteScalar();
                        conn.Close();
                    }

                    if (resultado == null)
                    {
                        MessageBox.Show("El producto no existe en el inventario.");
                        errorId = true;
                    }
                }
            }

            if (!errorId)
            {
                Form Confirmar = new VentanaConfirmarCompra();
                Fecha = txtfecha.Text;
                CodigoBarra = txtCodBarra.Text;
                NombreProducto = txtNomProd.Text;
                Cantidad = txtCantidad.Text;
                ModoPago = rdbEfectivo.Checked ? rdbEfectivo.Text : rdbTransferencia.Text;
                Confirmar.ShowDialog();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string selectedProcedure = cmbSede.SelectedItem.ToString() == "Guayaquil" ? PROCEDURE_GUAYAQUIL : PROCEDURE_QUITO;
            CargarProductos(selectedProcedure);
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
                btnBuscar.PerformClick();
                e.Handled = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNomProd.Clear();
            txtCodBarra.Clear();
            txtCantidad.Clear();
            rdbEfectivo.Checked = false;
            rdbTransferencia.Checked = false;
        }

        private void dataGridViewCompras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewCompras.Rows.Count)
            {
                DataGridViewRow row = dataGridViewCompras.Rows[e.RowIndex];
                txtNomProd.Text = row.Cells["nombre_producto"].Value.ToString();
                txtCodBarra.Text = row.Cells["id_producto"].Value.ToString();
            }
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
                cmd.Parameters.AddWithValue("@Nombre", txtCajaBuscar.Text.Trim());

                try
                {
                    conn.Open();
                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    dataGridViewCompras.DataSource = tabla;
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

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            this.Close(); // Cierra la ventana actual
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


