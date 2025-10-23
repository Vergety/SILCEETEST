using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class BorrarTareaForm : Form
    {
        public BorrarTareaForm()
        {
            InitializeComponent();
            // Configura el DataGridView para selección de filas completas y solo una a la vez
            dataGridViewTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTareas.MultiSelect = false;

            CargarEmpleados();
            comboBoxEmpleados.SelectedIndexChanged += comboBoxEmpleados_SelectedIndexChanged;
            btnBorrar.Click += btnBorrar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnTareasBorradas.Click += btnTareasBorradas_Click;
        }

        // Carga empleados en el ComboBox
        private void CargarEmpleados()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = "SELECT NumeroEmpleado, Nombre, Apellidos FROM Empleados ORDER BY Nombre, Apellidos";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string display = $"{reader["NumeroEmpleado"]} - {reader["Nombre"]} {reader["Apellidos"]}";
                            comboBoxEmpleados.Items.Add(new ComboboxItem(display, reader["NumeroEmpleado"].ToString()));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cargando empleados: " + ex.Message);
                }
            }
        }

        // Al seleccionar empleado carga sus tareas activas
        private void comboBoxEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxEmpleados.SelectedItem == null) return;

            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
                SELECT TOP 10
                    NumeroLote, CantidadProducto, FechaHoraInicio, FechaHoraFin
                FROM ProduccionDiaria
                WHERE NumeroEmpleado = @NumeroEmpleado
                ORDER BY FechaHoraInicio DESC
            ";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                    dataGridViewTareas.DataSource = dt;
                    dataGridViewTareas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridViewTareas.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cargando tareas: " + ex.Message);
                }
            }
        }

        // Al pulsar "Borrar"
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (comboBoxEmpleados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }

            DataGridViewRow row = null;
            if (dataGridViewTareas.SelectedRows.Count > 0)
            {
                row = dataGridViewTareas.SelectedRows[0];
            }
            else if (dataGridViewTareas.CurrentCell != null)
            {
                row = dataGridViewTareas.Rows[dataGridViewTareas.CurrentCell.RowIndex];
            }
            else
            {
                MessageBox.Show("Selecciona una tarea para borrar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Escribe el motivo de la eliminación.");
                return;
            }

            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            string numeroLote = row.Cells["NumeroLote"].Value.ToString();
            int cantidadProducto = Convert.ToInt32(row.Cells["CantidadProducto"].Value);

            // Manejo seguro de fechas
            DateTime fechaInicio = row.Cells["FechaHoraInicio"].Value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row.Cells["FechaHoraInicio"].Value);
            DateTime? fechaFin = row.Cells["FechaHoraFin"].Value == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row.Cells["FechaHoraFin"].Value);

            string motivo = txtMotivo.Text.Trim();

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    // 1. Insertar en TareasEliminadas
                    string insertSql = @"
                        INSERT INTO TareasEliminadas
                        (NumeroEmpleado, NumeroLote, CantidadProducto, FechaHoraInicio, FechaHoraFin, MotivoEliminacion, FechaEliminacion)
                        VALUES (@NumeroEmpleado, @NumeroLote, @CantidadProducto, @FechaHoraInicio, @FechaHoraFin, @MotivoEliminacion, GETDATE())";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn, tx))
                    {
                        insertCmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                        insertCmd.Parameters.AddWithValue("@NumeroLote", numeroLote);
                        insertCmd.Parameters.AddWithValue("@CantidadProducto", cantidadProducto);
                        insertCmd.Parameters.AddWithValue("@FechaHoraInicio", fechaInicio);
                        // Si no existe fecha fin, guarda el momento exacto del borrado
                        insertCmd.Parameters.AddWithValue("@FechaHoraFin", fechaFin.HasValue ? (object)fechaFin.Value : DateTime.Now);
                        insertCmd.Parameters.AddWithValue("@MotivoEliminacion", motivo);
                        insertCmd.ExecuteNonQuery();
                    }

                    // 2. Eliminar de ProduccionDiaria (robusto para fecha fin nula)
                    string deleteSql = @"
                        DELETE FROM ProduccionDiaria
                        WHERE NumeroEmpleado = @NumeroEmpleado
                          AND NumeroLote = @NumeroLote
                          AND FechaHoraInicio = @FechaHoraInicio
                          AND (
                               (@FechaHoraFin IS NULL AND FechaHoraFin IS NULL) OR
                               (@FechaHoraFin IS NOT NULL AND FechaHoraFin = @FechaHoraFin)
                              )";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn, tx))
                    {
                        deleteCmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                        deleteCmd.Parameters.AddWithValue("@NumeroLote", numeroLote);
                        deleteCmd.Parameters.AddWithValue("@FechaHoraInicio", fechaInicio);
                        if (fechaFin.HasValue)
                            deleteCmd.Parameters.AddWithValue("@FechaHoraFin", fechaFin.Value);
                        else
                            deleteCmd.Parameters.AddWithValue("@FechaHoraFin", DBNull.Value);
                        deleteCmd.ExecuteNonQuery();
                    }

                    // 3. Devolver al stock la cantidad borrada en la tabla Productos
                    string updateStockSql = @"
                        UPDATE Productos
                        SET UnidadesPorLote = UnidadesPorLote + @CantidadSumar
                        WHERE NumeroLote = @NumeroLote
                    ";
                    using (SqlCommand updateStockCmd = new SqlCommand(updateStockSql, conn, tx))
                    {
                        updateStockCmd.Parameters.AddWithValue("@CantidadSumar", cantidadProducto);
                        updateStockCmd.Parameters.AddWithValue("@NumeroLote", numeroLote);
                        updateStockCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    MessageBox.Show($"Tarea eliminada correctamente, justificación registrada y se han añadido al lote {numeroLote} {cantidadProducto} unidades.");

                    // Refresca las tareas activas
                    comboBoxEmpleados_SelectedIndexChanged(null, null);
                    txtMotivo.Text = "";
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Error al eliminar la tarea: " + ex.Message);
                }
            }
        }

        // Botón cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Botón para ver tareas borradas del empleado seleccionado
        private void btnTareasBorradas_Click(object sender, EventArgs e)
        {
            if (comboBoxEmpleados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }

            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
                SELECT 
                    NumeroLote, CantidadProducto, FechaHoraInicio, FechaHoraFin, MotivoEliminacion, FechaEliminacion
                FROM TareasEliminadas
                WHERE NumeroEmpleado = @NumeroEmpleado
                ORDER BY FechaEliminacion DESC
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                    dataGridViewTareas.DataSource = dt;
                    dataGridViewTareas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    // Haz la columna de motivo más ancha y que se ajuste el texto
                    if (dataGridViewTareas.Columns.Contains("MotivoEliminacion"))
                    {
                        dataGridViewTareas.Columns["MotivoEliminacion"].Width = 350;
                        dataGridViewTareas.Columns["MotivoEliminacion"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    }
                    dataGridViewTareas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cargando tareas eliminadas: " + ex.Message);
                }
            }
        }
    }
}