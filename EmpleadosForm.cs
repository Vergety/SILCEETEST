using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class EmpleadosForm : Form
    {
        public EmpleadosForm()
        {
            InitializeComponent();
            CargarEmpleados();
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;

            // PERSONALIZACIÓN VISUAL DEL DATAGRIDVIEW
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold); // Encabezado más pequeño
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.ColumnHeadersHeight = 28; // Menor altura
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular); // Filas más pequeñas
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;

            // Descomenta la siguiente línea si quieres que solo se puedan escribir números en el textbox
            // txtNumeroEmpleado.KeyPress += txtNumeroEmpleado_KeyPress;
        }

        private void CargarEmpleados()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string query = "SELECT IdTarjeta, NumeroEmpleado, Nombre, Apellidos FROM Empleados";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                // Centrar columnas si lo deseas
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // AJUSTE DE ANCHO DE COLUMNAS PARA NOMBRES Y APELLIDOS
                dataGridView1.Columns["IdTarjeta"].Width = 80;
                dataGridView1.Columns["NumeroEmpleado"].Width = 70;
                dataGridView1.Columns["Nombre"].Width = 180;      // Más grande para nombres completos
                dataGridView1.Columns["Apellidos"].Width = 220;   // Más grande para apellidos completos
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string idTarjeta = txtIdTarjeta.Text.Trim();
            int numeroEmpleado;
            if (!int.TryParse(txtNumeroEmpleado.Text.Trim(), out numeroEmpleado))
            {
                MessageBox.Show("El número de empleado debe ser un número válido.");
                return;
            }
            string nombre = txtNombre.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();

            if (string.IsNullOrWhiteSpace(idTarjeta) || string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("IdTarjeta y nombre son obligatorios.");
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string query = "INSERT INTO Empleados (IdTarjeta, NumeroEmpleado, Nombre, Apellidos) VALUES (@IdTarjeta, @NumeroEmpleado, @Nombre, @Apellidos)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IdTarjeta", idTarjeta);
                command.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Apellidos", apellidos);

                connection.Open();
                command.ExecuteNonQuery();
            }
            CargarEmpleados();
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            string idTarjeta = dataGridView1.CurrentRow.Cells["IdTarjeta"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(idTarjeta)) return;

            int numeroEmpleado;
            if (!int.TryParse(txtNumeroEmpleado.Text.Trim(), out numeroEmpleado))
            {
                MessageBox.Show("El número de empleado debe ser un número válido.");
                return;
            }
            string nombre = txtNombre.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string query = "UPDATE Empleados SET NumeroEmpleado = @NumeroEmpleado, Nombre = @Nombre, Apellidos = @Apellidos WHERE IdTarjeta = @IdTarjeta";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Apellidos", apellidos);
                command.Parameters.AddWithValue("@IdTarjeta", idTarjeta);

                connection.Open();
                command.ExecuteNonQuery();
            }
            CargarEmpleados();
            LimpiarCampos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            string idTarjeta = dataGridView1.CurrentRow.Cells["IdTarjeta"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(idTarjeta)) return;

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string query = "DELETE FROM Empleados WHERE IdTarjeta = @IdTarjeta";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IdTarjeta", idTarjeta);

                connection.Open();
                command.ExecuteNonQuery();
            }
            CargarEmpleados();
            LimpiarCampos();
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtIdTarjeta.Text = dataGridView1.CurrentRow.Cells["IdTarjeta"].Value?.ToString();
                txtNumeroEmpleado.Text = dataGridView1.CurrentRow.Cells["NumeroEmpleado"].Value?.ToString();
                txtNombre.Text = dataGridView1.CurrentRow.Cells["Nombre"].Value?.ToString();
                txtApellidos.Text = dataGridView1.CurrentRow.Cells["Apellidos"].Value?.ToString();
            }
        }

        private void LimpiarCampos()
        {
            txtNumeroEmpleado.Text = "";
            txtNombre.Text = "";
            txtApellidos.Text = "";
        }

        // Opcional: para que solo se puedan escribir números en el textbox
        private void txtNumeroEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}