using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class LoteSeleccionadoForm : Form
    {
        // Conexión a la base de datos
        private SqlConnection connection;
        // Nombre de la columna de la tabla LotesSeleccionados que se va a editar
        private readonly string columna;

        public string LoteSeleccionado { get; private set; }

        // Constructor que recibe el nombre de la columna
        public LoteSeleccionadoForm(string columna)
        {
            InitializeComponent();
            this.columna = columna ?? throw new ArgumentNullException(nameof(columna));
            this.Load += LoteSeleccionadoForm_Load;
            // Asume que tienes un botón llamado buttonAceptar y un ListBox llamado listBoxLotes en el diseñador
            buttonAceptar.Click += buttonAceptar_Click;
        }

        // Constructor por defecto, opcional si lo usas en algún sitio
        public LoteSeleccionadoForm() : this("") { }

        private void LoteSeleccionadoForm_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                // Carga los lotes disponibles en el ListBox
                string query = "SELECT NumeroLote FROM Productos";
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listBoxLotes.Items.Add(reader["NumeroLote"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los lotes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            if (listBoxLotes.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione un lote.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string numeroLoteSeleccionado = listBoxLotes.SelectedItem.ToString();
            LoteSeleccionado = numeroLoteSeleccionado;

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Actualiza la celda si ya tiene valor, si no, la sobrescribe
                    string updateQuery = $"UPDATE LotesSeleccionados SET {columna} = @LoteNumero WHERE {columna} IS NOT NULL";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@LoteNumero", numeroLoteSeleccionado);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            string overwriteQuery = $"UPDATE LotesSeleccionados SET {columna} = @LoteNumero WHERE {columna} IS NULL";
                            using (SqlCommand overwriteCmd = new SqlCommand(overwriteQuery, conn))
                            {
                                overwriteCmd.Parameters.AddWithValue("@LoteNumero", numeroLoteSeleccionado);
                                overwriteCmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Lote seleccionado guardado correctamente, sobrescribiendo el existente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Lote seleccionado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show("Error al guardar el lote seleccionado: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}