using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class AdminForm : Form
    {
        private SqlConnection connection;
        private CheckBox[] chkLotes;
        private bool[] lotesActivos = new bool[6];

        public AdminForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Resize += AdminForm_Resize;
            this.Load += AdminForm_Load;

            chkLotes = new CheckBox[] { chkLote1, chkLote2, chkLote3, chkLote4, chkLote5, chkLote6 };
        }

        private void AdminForm_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
        }

        private void CentrarPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            CentrarPanel();

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                CargarDatos();
                CargarLotesActivosDesdeBD();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            foreach (var chk in chkLotes)
            {
                if (chk != null)
                    chk.CheckedChanged += CheckBoxLote_CheckedChanged;
            }

            ActualizarLotesActivosDesdeChecks();
        }

        private void CargarDatos()
        {
            string query = "SELECT LoteA, LoteB, LoteC, LoteD, LoteE, LoteF FROM LotesSeleccionados WHERE ID = 1";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            label2.Text = reader["LoteA"] != DBNull.Value ? reader["LoteA"].ToString() : string.Empty;
                            label3.Text = reader["LoteB"] != DBNull.Value ? reader["LoteB"].ToString() : string.Empty;
                            label4.Text = reader["LoteC"] != DBNull.Value ? reader["LoteC"].ToString() : string.Empty;
                            label5.Text = reader["LoteD"] != DBNull.Value ? reader["LoteD"].ToString() : string.Empty;
                            label6.Text = reader["LoteE"] != DBNull.Value ? reader["LoteE"].ToString() : string.Empty;
                            label7.Text = reader["LoteF"] != DBNull.Value ? reader["LoteF"].ToString() : string.Empty;
                        }
                        else
                        {
                            label2.Text = label3.Text = label4.Text = label5.Text = label6.Text = label7.Text = string.Empty;
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show("Error al cargar los datos: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CargarLotesActivosDesdeBD()
        {
            string query = "SELECT LoteA_Activo, LoteB_Activo, LoteC_Activo, LoteD_Activo, LoteE_Activo, LoteF_Activo FROM LotesSeleccionados WHERE ID = 1";
            using (SqlCommand cmd = new SqlCommand(query, connection))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    if (chkLotes[0] != null) chkLotes[0].Checked = reader["LoteA_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteA_Activo"]);
                    if (chkLotes[1] != null) chkLotes[1].Checked = reader["LoteB_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteB_Activo"]);
                    if (chkLotes[2] != null) chkLotes[2].Checked = reader["LoteC_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteC_Activo"]);
                    if (chkLotes[3] != null) chkLotes[3].Checked = reader["LoteD_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteD_Activo"]);
                    if (chkLotes[4] != null) chkLotes[4].Checked = reader["LoteE_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteE_Activo"]);
                    if (chkLotes[5] != null) chkLotes[5].Checked = reader["LoteF_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteF_Activo"]);
                }
            }
            ActualizarLotesActivosDesdeChecks();
        }

        private void ActualizarLotesActivosDesdeChecks()
        {
            if (chkLotes == null)
            {
                MessageBox.Show("Error: El array chkLotes no está inicializado.");
                return;
            }
            for (int i = 0; i < chkLotes.Length; i++)
            {
                if (chkLotes[i] == null)
                {
                    MessageBox.Show($"Error: El CheckBox en chkLotes[{i}] está null. Revisa el nombre del control en el diseñador y que no haya duplicados.");
                    return;
                }
                lotesActivos[i] = chkLotes[i].Checked;
            }
        }

        private void CheckBoxLote_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarLotesActivosDesdeChecks();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            LoteForm loteForm = new LoteForm();
            loteForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (LoteSeleccionadoForm loteForm = new LoteSeleccionadoForm("LoteA"))
            {
                if (loteForm.ShowDialog() == DialogResult.OK)
                {
                    label2.Text = loteForm.LoteSeleccionado;
                    GuardarLoteSeleccionado(loteForm.LoteSeleccionado, "LoteA");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (LoteSeleccionadoForm loteForm = new LoteSeleccionadoForm("LoteB"))
            {
                if (loteForm.ShowDialog() == DialogResult.OK)
                {
                    label3.Text = loteForm.LoteSeleccionado;
                    GuardarLoteSeleccionado(loteForm.LoteSeleccionado, "LoteB");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (LoteSeleccionadoForm loteForm = new LoteSeleccionadoForm("LoteC"))
            {
                if (loteForm.ShowDialog() == DialogResult.OK)
                {
                    label4.Text = loteForm.LoteSeleccionado;
                    GuardarLoteSeleccionado(loteForm.LoteSeleccionado, "LoteC");
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (LoteSeleccionadoForm loteForm = new LoteSeleccionadoForm("LoteD"))
            {
                if (loteForm.ShowDialog() == DialogResult.OK)
                {
                    label5.Text = loteForm.LoteSeleccionado;
                    GuardarLoteSeleccionado(loteForm.LoteSeleccionado, "LoteD");
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            using (LoteSeleccionadoForm loteForm = new LoteSeleccionadoForm("LoteE"))
            {
                if (loteForm.ShowDialog() == DialogResult.OK)
                {
                    label6.Text = loteForm.LoteSeleccionado;
                    GuardarLoteSeleccionado(loteForm.LoteSeleccionado, "LoteE");
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            using (LoteSeleccionadoForm loteForm = new LoteSeleccionadoForm("LoteF"))
            {
                if (loteForm.ShowDialog() == DialogResult.OK)
                {
                    label7.Text = loteForm.LoteSeleccionado;
                    GuardarLoteSeleccionado(loteForm.LoteSeleccionado, "LoteF");
                }
            }
        }

        private void GuardarLoteSeleccionado(string numeroLote, string columna)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = $"UPDATE LotesSeleccionados SET {columna} = @LoteNumero WHERE ID = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LoteNumero", numeroLote);

                    try
                    {
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Lote seleccionado guardado correctamente en {columna}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se pudo guardar el lote, revisa la BD.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            }
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            EmpleadosForm empleadosForm = new EmpleadosForm();
            empleadosForm.ShowDialog();
        }

        private void btnActivos_Click(object sender, EventArgs e)
        {
            ActualizarLotesActivosDesdeChecks();

            string query = @"UPDATE LotesSeleccionados
                SET LoteA_Activo = @A, LoteB_Activo = @B, LoteC_Activo = @C,
                    LoteD_Activo = @D, LoteE_Activo = @E, LoteF_Activo = @F
                WHERE ID = 1";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@A", chkLotes[0] != null && chkLotes[0].Checked);
                cmd.Parameters.AddWithValue("@B", chkLotes[1] != null && chkLotes[1].Checked);
                cmd.Parameters.AddWithValue("@C", chkLotes[2] != null && chkLotes[2].Checked);
                cmd.Parameters.AddWithValue("@D", chkLotes[3] != null && chkLotes[3].Checked);
                cmd.Parameters.AddWithValue("@E", chkLotes[4] != null && chkLotes[4].Checked);
                cmd.Parameters.AddWithValue("@F", chkLotes[5] != null && chkLotes[5].Checked);

                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Configuración de lotes activos guardada correctamente.");
        }

        private void btnProduccion_Click(object sender, EventArgs e)
        {
            ProduccionForm produccionForm = new ProduccionForm();
            produccionForm.Show();
        }
    }
}