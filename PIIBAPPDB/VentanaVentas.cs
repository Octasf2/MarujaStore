using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class MenuVentas : Form
    {
        SqlConnection conn = DataAccess.getConn();
        SqlCommand comm = null;

        private string idFacturaSeleccionada;

        public MenuVentas()
        {
            InitializeComponent();
            dataGridViewVentas.CellBeginEdit += dataGridViewVentas_CellBeginEdit;

            txtNumFactura.TextChanged += Campos_TextChanged;
            txtSucursal.TextChanged += Campos_TextChanged;
            cantidad.TextChanged += Campos_TextChanged;
            txtCodBa.TextChanged += Campos_TextChanged;

            dataGridViewVentas.ReadOnly = true;

            txtNumFactura.ReadOnly = false;
            txtNumFactura.TabStop = true;
            txtNumFactura.Enabled = true;

            txtSucursal.ReadOnly = false;
            txtSucursal.TabStop = true;
            txtSucursal.Enabled = true;

            cantidad.ReadOnly = false;
            cantidad.TabStop = true;
            cantidad.Enabled = true;

            txtCodBa.ReadOnly = false;
            txtCodBa.TabStop = true;
            txtCodBa.Enabled = true;

            txtfecha.ReadOnly = false;
            txtfecha.TabStop = true;
            txtfecha.Enabled = true;
        }

        public static string NumeroFactura;
        public static string Fecha = "";
        public static string CodigoBarra = "";
        public static string Cantidad = "";
        public static string ModoPago = "";

        private void MenuVentas_Load(object sender, EventArgs e)
        {
            GenerarNumeroFactura();
            CargarFacturas();

            dataGridViewVentas.ReadOnly = true;
            dataGridViewVentas.AllowUserToAddRows = false;
            dataGridViewVentas.AllowUserToDeleteRows = false;
        }

        private void GenerarNumeroFactura()
        {
            Random random = new Random();
            int count = 1;
            string numeroFormateado = "";

            while (count != 0)
            {
                int numeroAleatorio = random.Next(0, 100000);
                numeroFormateado = numeroAleatorio.ToString("D5");
                string strC = "SELECT COUNT(*) FROM FacturaGuayaquil WHERE num_factura = @NumeroFactura";
                comm = new SqlCommand(strC, conn);
                comm.Parameters.AddWithValue("@NumeroFactura", numeroFormateado);
                try
                {
                    conn.Open();
                    count = (int)comm.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ha surgido un error: " + ex.Message);
                    return;
                }
                finally
                {
                    conn.Close();
                }
            }

            txtNumFactura.Text = numeroFormateado;
        }

        private void CargarFacturas()
        {
            string query = "SELECT ID_FACTURA, NUM_FACTURA, fecha, monto, id_sucursal, id_empleado, id_cliente FROM FacturaGuayaquil";

            try
            {
                using (SqlConnection conn = new SqlConnection("Server=192.168.43.78;Database=Guayaquil;User Id=sa;Password=P@ssw0rd;"))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewVentas.DataSource = dt; // Establece el DataSource del DataGridView
                        dataGridViewVentas.Refresh(); // Refresca el DataGridView para asegurar que los datos se actualicen
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las facturas: " + ex.Message);
            }
        }


        private DataTable CombinarFacturasYDetalles(DataTable dtFacturas, DataTable dtDetalles)
        {
            DataTable dtCombinado = new DataTable();
            dtCombinado.Columns.Add("ID_PRODUCTO", typeof(string));
            dtCombinado.Columns.Add("NUM_FACTURA", typeof(string));
            dtCombinado.Columns.Add("FECHA", typeof(DateTime));
            dtCombinado.Columns.Add("MONTO", typeof(decimal));
            dtCombinado.Columns.Add("SUCURSAL", typeof(string));

            foreach (DataRow facturaRow in dtFacturas.Rows)
            {
                foreach (DataRow detalleRow in dtDetalles.Rows)
                {
                    if (facturaRow["id_factura"].ToString() == detalleRow["id_factura"].ToString() &&
                        facturaRow["id_sucursal"].ToString() == detalleRow["id_sucursal"].ToString())
                    {
                        DataRow newRow = dtCombinado.NewRow();
                        newRow["ID_PRODUCTO"] = detalleRow["id_producto"];
                        newRow["NUM_FACTURA"] = facturaRow["num_factura"];
                        newRow["FECHA"] = facturaRow["fecha"];
                        newRow["MONTO"] = facturaRow["monto"];
                        newRow["SUCURSAL"] = facturaRow["id_sucursal"];
                        dtCombinado.Rows.Add(newRow);
                    }
                }
            }

            return dtCombinado;
        }

        private DataTable EjecutarProcedimiento(string nombreProcedimiento, string numeroFactura)
        {
            SqlCommand cmd = new SqlCommand(nombreProcedimiento, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            if (string.IsNullOrEmpty(numeroFactura))
            {
                cmd.Parameters.AddWithValue("@NumeroFactura", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NumeroFactura", numeroFactura);
            }

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            try
            {
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el procedimiento: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return dt;
        }

        private void BuscarFactura(string numFactura)
        {
            DataTable dtFacturas = EjecutarProcedimiento("sp_BuscarFacturasGuayaquil", numFactura);
            DataTable dtDetalles = EjecutarProcedimiento("sp_BuscarDetallesGuayaquil", numFactura);
            DataTable dtCombinado = CombinarFacturasYDetalles(dtFacturas, dtDetalles);

            dataGridViewVentas.DataSource = dtCombinado;
            ConfigureDataGridViewColumns();
        }

        private void ConfigureDataGridViewColumns()
        {
            if (dataGridViewVentas.Columns["ID_PRODUCTO"] != null)
                dataGridViewVentas.Columns["ID_PRODUCTO"].HeaderText = "ID Producto";
            if (dataGridViewVentas.Columns["NUM_FACTURA"] != null)
                dataGridViewVentas.Columns["NUM_FACTURA"].HeaderText = "Número de Factura";
            if (dataGridViewVentas.Columns["FECHA"] != null)
                dataGridViewVentas.Columns["FECHA"].HeaderText = "Fecha";
            if (dataGridViewVentas.Columns["MONTO"] != null)
                dataGridViewVentas.Columns["MONTO"].HeaderText = "Monto";
            if (dataGridViewVentas.Columns["SUCURSAL"] != null)
                dataGridViewVentas.Columns["SUCURSAL"].HeaderText = "Sucursal";

            dataGridViewVentas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void dataGridViewVentas_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewVentas.Rows[e.RowIndex];
                txtNumFactura.Text = row.Cells["NUM_FACTURA"].Value.ToString();
                txtfecha.Text = row.Cells["FECHA"].Value.ToString();
                txtSucursal.Text = row.Cells["SUCURSAL"].Value.ToString();
                cantidad.Text = row.Cells["MONTO"].Value.ToString();
                txtCodBa.Text = row.Cells["ID_PRODUCTO"].Value.ToString();

                idFacturaSeleccionada = row.Cells["NUM_FACTURA"].Value.ToString();
            }
        }

        private void Campos_TextChanged(object sender, EventArgs e)
        {
            btnAceptar.Enabled = !string.IsNullOrEmpty(txtNumFactura.Text) &&
                                 !string.IsNullOrEmpty(txtfecha.Text) &&
                                 !string.IsNullOrEmpty(txtCodBa.Text) &&
                                 !string.IsNullOrEmpty(cantidad.Text);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            BuscarFactura(txtCajaBuscar.Text);
            string query = "SELECT ID_FACTURA, NUM_FACTURA, fecha, monto, id_sucursal, id_empleado, id_cliente FROM FacturaGuayaquil";

            if (!string.IsNullOrEmpty(btnBuscar.Text))
            {
                query += " WHERE NUM_FACTURA LIKE @Buscar";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Server=192.168.43.78;Database=Guayaquil;User Id=sa;Password=P@ssw0rd;"))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        if (!string.IsNullOrEmpty(btnBuscar.Text))
                        {
                            da.SelectCommand.Parameters.AddWithValue("@Buscar", "%" + btnBuscar.Text + "%");
                        }

                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewVentas.DataSource = dt; // Establece el DataSource del DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar las facturas: " + ex.Message);
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumFactura.Clear();
            txtfecha.Clear();
            txtSucursal.Clear();
            cantidad.Clear();
            txtCodBa.Clear();
            txtEmpleado.Clear();
            txtCliente.Clear();
            txtCajaBuscar.Clear();
            dataGridViewVentas.ClearSelection();

            btnAceptar.Enabled = false;
        }

        private void dataGridViewVentas_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewVentas.SelectedRows.Count > 0)
            {
                btnAceptar.Enabled = true;
                idFacturaSeleccionada = dataGridViewVentas.SelectedRows[0].Cells["NUM_FACTURA"].Value.ToString();

                txtNumFactura.Text = dataGridViewVentas.SelectedRows[0].Cells["NUM_FACTURA"].Value.ToString();
                txtfecha.Text = dataGridViewVentas.SelectedRows[0].Cells["FECHA"].Value.ToString();
                txtCodBa.Text = dataGridViewVentas.SelectedRows[0].Cells["ID_FACTURA"].Value.ToString();
                cantidad.Text = dataGridViewVentas.SelectedRows[0].Cells["MONTO"].Value.ToString();
                txtSucursal.Text = dataGridViewVentas.SelectedRows[0].Cells["ID_SUCURSAL"].Value.ToString();
                txtEmpleado.Text = dataGridViewVentas.SelectedRows[0].Cells["ID_EMPLEADO"].Value.ToString();
                txtCliente.Text = dataGridViewVentas.SelectedRows[0].Cells["ID_CLIENTE"].Value.ToString();
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodBa.Text) ||
             string.IsNullOrEmpty(txtNumFactura.Text) ||
             string.IsNullOrEmpty(txtfecha.Text) ||
             string.IsNullOrEmpty(cantidad.Text) ||
             string.IsNullOrEmpty(txtSucursal.Text) ||
             string.IsNullOrEmpty(txtEmpleado.Text) ||
             string.IsNullOrEmpty(txtCliente.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            decimal monto;
            if (!decimal.TryParse(cantidad.Text, out monto))
            {
                MessageBox.Show("El valor de la cantidad no es válido.");
                return;
            }

            string query = "INSERT INTO FacturaGuayaquil (ID_FACTURA, NUM_FACTURA, fecha, monto, id_sucursal, id_empleado, id_cliente) " +
                           "VALUES (@IDFactura, @NumFactura, @Fecha, @Monto, @Sucursal, @Empleado, @Cliente)";

            try
            {
                using (SqlConnection conn = new SqlConnection("Server=192.168.43.78;Database=Guayaquil;User Id=sa;Password=P@ssw0rd;"))
                {
                    conn.Open(); // Abre la conexión aquí

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IDFactura", txtCodBa.Text);
                        cmd.Parameters.AddWithValue("@NumFactura", txtNumFactura.Text);
                        cmd.Parameters.AddWithValue("@Fecha", txtfecha.Text);
                        cmd.Parameters.AddWithValue("@Monto", monto);
                        cmd.Parameters.AddWithValue("@Sucursal", txtSucursal.Text);
                        cmd.Parameters.AddWithValue("@Empleado", txtEmpleado.Text);
                        cmd.Parameters.AddWithValue("@Cliente", txtCliente.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Factura insertada exitosamente.");
                            CargarFacturas();  // Recargar la lista de facturas
                        }
                        else
                        {
                            MessageBox.Show("No se pudo insertar la factura.");
                        }
                    } // `using` garantiza que SqlCommand se dispose correctamente
                } // `using` garantiza que SqlConnection se dispose y cierre correctamente
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar la factura: " + ex.Message);
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
        if (string.IsNullOrEmpty(idFacturaSeleccionada))
        {
            MessageBox.Show("Seleccione una factura para eliminar.");
            return;
        }

        DialogResult result = MessageBox.Show("¿Está seguro de que desea eliminar esta factura?", "Confirmar eliminación", MessageBoxButtons.YesNo);

        if (result == DialogResult.Yes)
        {
            string query = "DELETE FROM FacturaGuayaquil WHERE num_factura = @NumFactura";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NumFactura", idFacturaSeleccionada);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Factura eliminada exitosamente.");
                        CargarFacturas();  // Recargar la lista de facturas
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la factura.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la factura: " + ex.Message);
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

        private void txtCajaBuscar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

