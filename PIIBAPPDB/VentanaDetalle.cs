using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PIIBAPPDB
{
    public partial class VentanaDetalle : Form
    {
        private Button updateButton;

        public VentanaDetalle()
        {
            InitializeComponent();
            InitializeUpdateButton();
            CargarDatosDetalleQuito();

            // Suscribirse al evento CellClick
            dataGridViewProductos.CellClick += new DataGridViewCellEventHandler(dataGridViewProductos_CellClick);
            txtIdFactura.ReadOnly = false;
            txtIdFactura.TabStop = true;
            txtIdFactura.Enabled = true;

            txtNumFactura.ReadOnly = false;
            txtNumFactura.TabStop = true;
            txtNumFactura.Enabled = true;

            txtIdEmpleado.ReadOnly = false;
            txtIdEmpleado.TabStop = true;
            txtIdEmpleado.Enabled = true;

            txtPrecioDetalle.ReadOnly = false;
            txtPrecioDetalle.TabStop = true;
            txtPrecioDetalle.Enabled = true;

            txtUnidades.ReadOnly = false;
            txtUnidades.TabStop = true;
            txtUnidades.Enabled = true;

            txtNombreEmpleado.ReadOnly = false;
            txtNombreEmpleado.TabStop = true;
            txtNombreEmpleado.Enabled = true;
        }

        private void InitializeUpdateButton()
        {
            updateButton = new Button();
            updateButton.Name = "updateButton";
            updateButton.Text = "Actualizar";
            updateButton.Enabled = false; // Deshabilitado inicialmente
            updateButton.Location = new System.Drawing.Point(10, 10); // Cambia la ubicación según sea necesario
            updateButton.Click += new EventHandler(updateButton_Click); // Asocia el evento Click
            this.Controls.Add(updateButton);
        }

        private void CargarDatosDetalleQuito()
        {
            try
            {
                DataAccess.getConn().Open();
                string storedProcedure = "sp_GetDetalleGuayaquil";
                SqlCommand command = new SqlCommand(storedProcedure, DataAccess.getConn());
                command.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridViewProductos.DataSource = table;
                dataGridViewProductos.ReadOnly = true; // Configura el DataGridView como solo lectura
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                DataAccess.getConn().Close();
            }
        }

        private void EnableUpdateButton()
        {
            bool enableButton = !string.IsNullOrEmpty(txtIdFactura.Text) &&
                                !string.IsNullOrEmpty(txtNumFactura.Text) &&
                                !string.IsNullOrEmpty(txtIdEmpleado.Text) &&
                                !string.IsNullOrEmpty(txtPrecioDetalle.Text) &&
                                !string.IsNullOrEmpty(txtUnidades.Text) &&
                                !string.IsNullOrEmpty(txtNombreEmpleado.Text);

            updateButton.Enabled = enableButton;
        }

        private void txtIdFactura_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtNumFactura_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtIdEmpleado_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtPrecioDetalle_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtUnidades_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void txtNombreEmpleado_TextChanged(object sender, EventArgs e)
        {
            EnableUpdateButton();
        }

        private void dataGridViewProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegúrate de que la fila seleccionada es válida
            {
                DataGridViewRow row = dataGridViewProductos.Rows[e.RowIndex];

                // Llena los campos de texto con los datos de la fila seleccionada
                txtIdFactura.Text = row.Cells["id_factura"].Value.ToString();
                txtNumFactura.Text = row.Cells["id_producto"].Value.ToString(); // Asegúrate de que el nombre de la columna coincida
                txtIdEmpleado.Text = row.Cells["id_sucursal"].Value.ToString(); // Asegúrate de que el nombre de la columna coincida
                txtPrecioDetalle.Text = row.Cells["precio_detalle"].Value.ToString();
                txtUnidades.Text = row.Cells["unidades"].Value.ToString();
                txtNombreEmpleado.Text = row.Cells["linea"].Value.ToString(); // Asegúrate de que el nombre de la columna coincida

                // Desbloquear los TextBox para permitir la edición
                txtIdFactura.ReadOnly = false;
                txtNumFactura.ReadOnly = false;
                txtIdEmpleado.ReadOnly = false;
                txtPrecioDetalle.ReadOnly = false;
                txtUnidades.ReadOnly = false;
                txtNombreEmpleado.ReadOnly = false;

                EnableUpdateButton(); // Habilitar el botón de actualización
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar los campos de texto
            if (string.IsNullOrEmpty(txtIdFactura.Text) ||
                string.IsNullOrEmpty(txtNumFactura.Text) ||
                string.IsNullOrEmpty(txtIdEmpleado.Text) ||
                string.IsNullOrEmpty(txtPrecioDetalle.Text) ||
                string.IsNullOrEmpty(txtUnidades.Text) ||
                string.IsNullOrEmpty(txtNombreEmpleado.Text))
            {
                MessageBox.Show("Todos los campos deben ser llenados.");
                return;
            }

            try
            {
                // Abrir la conexión
                DataAccess.getConn().Open();

                // Crear el comando para llamar al procedimiento almacenado
                string storedProcedure = "sp_InsertarDetalleGuayaquil";
                SqlCommand command = new SqlCommand(storedProcedure, DataAccess.getConn());
                command.CommandType = CommandType.StoredProcedure;

                // Agregar parámetros al comando
                command.Parameters.AddWithValue("@id_factura", int.Parse(txtIdFactura.Text));
                command.Parameters.AddWithValue("@id_producto", int.Parse(txtNumFactura.Text)); // Asegúrate de que el tipo de datos coincida
                command.Parameters.AddWithValue("@id_sucursal", int.Parse(txtIdEmpleado.Text)); // Asegúrate de que el tipo de datos coincida
                command.Parameters.AddWithValue("@precio_detalle", decimal.Parse(txtPrecioDetalle.Text));
                command.Parameters.AddWithValue("@unidades", int.Parse(txtUnidades.Text));
                command.Parameters.AddWithValue("@linea", txtNombreEmpleado.Text); // Asume que txtNombreEmpleado corresponde a la columna 'linea'

                // Ejecutar el comando
                command.ExecuteNonQuery();

                // Confirmar la operación
                MessageBox.Show("Datos insertados correctamente.");

                // Limpiar los campos de texto
                txtIdFactura.Clear();
                txtNumFactura.Clear();
                txtIdEmpleado.Clear();
                txtPrecioDetalle.Clear();
                txtUnidades.Clear();
                txtNombreEmpleado.Clear();

                // Recargar los datos en el DataGridView
                CargarDatosDetalleQuito();
            }
            catch (Exception ex)
            {
                // Manejar excepciones
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Cerrar la conexión
                DataAccess.getConn().Close();
            }
        }

        private void BuscarDatos()
        {
            string idFacturaText = txtBuscador.Text;

            try
            {
                DataAccess.getConn().Open();

                // Definir la consulta SQL
                string query;

                if (string.IsNullOrEmpty(idFacturaText))
                {
                    // Si la caja de búsqueda está vacía, seleccionar todos los registros
                    query = "SELECT id_factura, id_producto, id_sucursal, precio_detalle, unidades, linea FROM DetalleGuayaquil";
                }
                else
                {
                    // Si hay un ID de factura, buscar por ese ID
                    query = "sp_BuscarDetalleGuayaquil"; // Procedimiento almacenado
                }

                SqlCommand command = new SqlCommand(query, DataAccess.getConn());

                if (!string.IsNullOrEmpty(idFacturaText))
                {
                    // Si hay un ID de factura, agregar el parámetro
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@id_factura", int.Parse(idFacturaText));
                }
                else
                {
                    // Si no hay ID de factura, usar una consulta SQL directa
                    command.CommandType = CommandType.Text;
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                if (table.Rows.Count > 0)
                {
                    // Mostrar los datos en el DataGridView
                    dataGridViewProductos.DataSource = table;

                    // Opcional: Llenar los TextBox con el primer registro del DataGridView si hay resultados
                    if (table.Rows.Count > 0)
                    {
                        DataRow row = table.Rows[0];
                        txtNumFactura.Text = row["id_producto"].ToString();
                        txtIdEmpleado.Text = row["id_sucursal"].ToString();
                        txtPrecioDetalle.Text = row["precio_detalle"].ToString();
                        txtUnidades.Text = row["unidades"].ToString();
                        txtNombreEmpleado.Text = row["linea"].ToString();
                    }
                }
                else
                {
                    MessageBox.Show("No se encontraron registros.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                DataAccess.getConn().Close();
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            // Validar los campos de texto
            if (string.IsNullOrEmpty(txtIdFactura.Text) ||
                string.IsNullOrEmpty(txtNumFactura.Text) ||
                string.IsNullOrEmpty(txtIdEmpleado.Text) ||
                string.IsNullOrEmpty(txtPrecioDetalle.Text) ||
                string.IsNullOrEmpty(txtUnidades.Text) ||
                string.IsNullOrEmpty(txtNombreEmpleado.Text))
            {
                MessageBox.Show("Todos los campos deben ser llenados.");
                return;
            }

            try
            {
                // Abrir la conexión
                DataAccess.getConn().Open();

                // Crear el comando para llamar al procedimiento almacenado
                string storedProcedure = "sp_ActualizarDetalleGuayaquil";
                SqlCommand command = new SqlCommand(storedProcedure, DataAccess.getConn());
                command.CommandType = CommandType.StoredProcedure;

                // Agregar parámetros al comando
                command.Parameters.AddWithValue("@id_factura", int.Parse(txtIdFactura.Text));
                command.Parameters.AddWithValue("@id_producto", int.Parse(txtNumFactura.Text)); // Asegúrate de que el tipo de datos coincida
                command.Parameters.AddWithValue("@id_sucursal", int.Parse(txtIdEmpleado.Text)); // Asegúrate de que el tipo de datos coincida
                command.Parameters.AddWithValue("@precio_detalle", decimal.Parse(txtPrecioDetalle.Text));
                command.Parameters.AddWithValue("@unidades", int.Parse(txtUnidades.Text));
                command.Parameters.AddWithValue("@linea", txtNombreEmpleado.Text); // Asume que txtNombreEmpleado corresponde a la columna 'linea'

                // Ejecutar el comando
                command.ExecuteNonQuery();

                // Confirmar la operación
                MessageBox.Show("Datos actualizados correctamente.");

                // Limpiar los campos de texto
                txtIdFactura.Clear();
                txtNumFactura.Clear();
                txtIdEmpleado.Clear();
                txtPrecioDetalle.Clear();
                txtUnidades.Clear();
                txtNombreEmpleado.Clear();

                // Recargar los datos en el DataGridView
                CargarDatosDetalleQuito();
            }
            catch (Exception ex)
            {
                // Manejar excepciones
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Cerrar la conexión
                DataAccess.getConn().Close();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            // Validar los campos de texto
            if (string.IsNullOrEmpty(txtIdFactura.Text) ||
                string.IsNullOrEmpty(txtNumFactura.Text) ||
                string.IsNullOrEmpty(txtIdEmpleado.Text) ||
                string.IsNullOrEmpty(txtPrecioDetalle.Text) ||
                string.IsNullOrEmpty(txtUnidades.Text) ||
                string.IsNullOrEmpty(txtNombreEmpleado.Text))
            {
                MessageBox.Show("Todos los campos deben ser llenados.");
                return;
            }

            SqlConnection conn = null;

            try
            {
                // Crear y abrir la conexión
                conn = DataAccess.getConn();
                conn.Open();

                // Crear el comando para llamar al procedimiento almacenado
                string storedProcedure = "sp_ActualizarDetalleGuayaquil";
                using (SqlCommand command = new SqlCommand(storedProcedure, conn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetros al comando
                    command.Parameters.AddWithValue("@id_factura", int.Parse(txtIdFactura.Text));
                    command.Parameters.AddWithValue("@id_producto", int.Parse(txtNumFactura.Text)); // Asegúrate de que el tipo de datos coincida
                    command.Parameters.AddWithValue("@id_sucursal", int.Parse(txtIdEmpleado.Text)); // Asegúrate de que el tipo de datos coincida
                    command.Parameters.AddWithValue("@precio_detalle", decimal.Parse(txtPrecioDetalle.Text));
                    command.Parameters.AddWithValue("@unidades", int.Parse(txtUnidades.Text));
                    command.Parameters.AddWithValue("@linea", txtNombreEmpleado.Text); // Asume que txtNombreEmpleado corresponde a la columna 'linea'

                    // Ejecutar el comando
                    command.ExecuteNonQuery();
                }

                // Confirmar la operación
                MessageBox.Show("Datos actualizados correctamente.");

                // Limpiar los campos de texto
                txtIdFactura.Clear();
                txtNumFactura.Clear();
                txtIdEmpleado.Clear();
                txtPrecioDetalle.Clear();
                txtUnidades.Clear();
                txtNombreEmpleado.Clear();

                // Recargar los datos en el DataGridView
                CargarDatosDetalleQuito();
            }
            catch (Exception ex)
            {
                // Manejar excepciones
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Asegurarse de cerrar la conexión si está abierta
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            // Validar el campo de texto
            if (string.IsNullOrEmpty(txtIdFactura.Text))
            {
                MessageBox.Show("El campo ID de Factura debe ser llenado.");
                return;
            }

            SqlConnection conn = null;

            try
            {
                // Crear y abrir la conexión
                conn = DataAccess.getConn();
                conn.Open();

                // Crear el comando para llamar al procedimiento almacenado
                string storedProcedure = "sp_EliminarDetalleGuayaquil";
                using (SqlCommand command = new SqlCommand(storedProcedure, conn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetro al comando
                    command.Parameters.AddWithValue("@id_factura", int.Parse(txtIdFactura.Text));

                    // Ejecutar el comando
                    command.ExecuteNonQuery();
                }

                // Confirmar la operación
                MessageBox.Show("Registro eliminado correctamente.");

                // Limpiar el campo de texto
                txtIdFactura.Clear();

                // Recargar los datos en el DataGridView
                CargarDatosDetalleQuito();
            }
            catch (Exception ex)
            {
                // Manejar excepciones
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Asegurarse de cerrar la conexión si está abierta
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarDatos();
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txtIdFactura.Clear();
            txtNumFactura.Clear();
            txtIdEmpleado.Clear();
            txtPrecioDetalle.Clear();
            txtUnidades.Clear();
            txtNombreEmpleado.Clear();
        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}