using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.Drawing;

namespace SILCEE
{
    public class SeleccionLoteControl : UserControl
    {
        public event Action<string> LoteSeleccionado;

        private TableLayoutPanel tableLayoutPanel;
        private Label titulo;
        private Button[] botones = new Button[6];
        private Label[] etiquetas = new Label[6];
        private string[] lotes = new string[6]; // Para guardar el número de lote actual
        private bool[] lotesActivos = new bool[6];

        public SeleccionLoteControl()
        {
            this.BackColor = Color.White;
            this.Dock = DockStyle.Fill;

            var panelPrincipal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = Color.White,
            };
            panelPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
            panelPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            titulo = new Label
            {
                Text = "SELECCIONA UN LOTE PARA CONTINUAR",
                Font = new Font("Segoe UI", 34, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White,
                AutoSize = false
            };
            panelPrincipal.Controls.Add(titulo, 0, 0);

            tableLayoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 4,
                BackColor = Color.White,
                Padding = new Padding(40, 0, 40, 0),
                AutoSize = false
            };

            for (int i = 0; i < 3; i++)
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (int i = 0; i < 4; i++)
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            for (int i = 0; i < 6; i++)
            {
                botones[i] = new Button
                {
                    Font = new Font("Segoe UI", 30, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.DarkBlue,
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    TabStop = false,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(10)
                };
                etiquetas[i] = new Label
                {
                    Font = new Font("Segoe UI", 28, FontStyle.Bold | FontStyle.Underline),
                    ForeColor = Color.OrangeRed,
                    BackColor = Color.White,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(10, 2, 10, 2)
                };
                botones[i].Click -= BotonLote_Click;
                botones[i].Click += BotonLote_Click;
            }

            tableLayoutPanel.Controls.Add(botones[0], 0, 0);
            tableLayoutPanel.Controls.Add(botones[1], 1, 0);
            tableLayoutPanel.Controls.Add(botones[2], 2, 0);
            tableLayoutPanel.Controls.Add(etiquetas[0], 0, 1);
            tableLayoutPanel.Controls.Add(etiquetas[1], 1, 1);
            tableLayoutPanel.Controls.Add(etiquetas[2], 2, 1);

            tableLayoutPanel.Controls.Add(botones[3], 0, 2);
            tableLayoutPanel.Controls.Add(botones[4], 1, 2);
            tableLayoutPanel.Controls.Add(botones[5], 2, 2);
            tableLayoutPanel.Controls.Add(etiquetas[3], 0, 3);
            tableLayoutPanel.Controls.Add(etiquetas[4], 1, 3);
            tableLayoutPanel.Controls.Add(etiquetas[5], 2, 3);

            panelPrincipal.Controls.Add(tableLayoutPanel, 0, 1);
            this.Controls.Add(panelPrincipal);

            CargarLotesYActivos();
        }

        private void CargarLotesYActivos()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT LoteA, LoteB, LoteC, LoteD, LoteE, LoteF,
                                        LoteA_Activo, LoteB_Activo, LoteC_Activo, LoteD_Activo, LoteE_Activo, LoteF_Activo
                                 FROM LotesSeleccionados WHERE ID = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.Read())
                        {
                            lotes = new string[6]
                            {
                                reader["LoteA"].ToString(),
                                reader["LoteB"].ToString(),
                                reader["LoteC"].ToString(),
                                reader["LoteD"].ToString(),
                                reader["LoteE"].ToString(),
                                reader["LoteF"].ToString()
                            };

                            lotesActivos = new bool[6]
                            {
                                reader["LoteA_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteA_Activo"]),
                                reader["LoteB_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteB_Activo"]),
                                reader["LoteC_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteC_Activo"]),
                                reader["LoteD_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteD_Activo"]),
                                reader["LoteE_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteE_Activo"]),
                                reader["LoteF_Activo"] != DBNull.Value && Convert.ToBoolean(reader["LoteF_Activo"])
                            };

                            reader.Close();

                            ActualizarVisualizacion();
                        }
                    }
                    catch (Exception ex)
                    {
                        MostrarMensajeAccesible("Error al cargar lotes: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void ActualizarVisualizacion()
        {
            for (int i = 0; i < 6; i++)
            {
                bool activoYConLote = lotesActivos[i] && !string.IsNullOrWhiteSpace(lotes[i]);
                botones[i].Enabled = activoYConLote;
                botones[i].Text = activoYConLote ? lotes[i] : "";
                botones[i].Visible = activoYConLote;
                botones[i].Cursor = activoYConLote ? Cursors.Hand : Cursors.Default;

                etiquetas[i].Visible = activoYConLote;
                etiquetas[i].Text = "";
                if (activoYConLote)
                    ObtenerIdentificacionLote(etiquetas[i], lotes[i]);
            }
        }

        private void BotonLote_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
            {
                if (sender == botones[i] && botones[i].Enabled && !string.IsNullOrWhiteSpace(lotes[i]))
                {
                    OnLoteSeleccionado(lotes[i]);
                    break;
                }
            }
        }

        private void ObtenerIdentificacionLote(Label etiqueta, string lote)
        {
            if (string.IsNullOrWhiteSpace(lote)) { etiqueta.Text = ""; return; }
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string queryFamilia = "SELECT IdentificacionLote FROM Productos WHERE NumeroLote = @NumeroLote";

                using (SqlCommand commandFamilia = new SqlCommand(queryFamilia, connection))
                {
                    commandFamilia.Parameters.AddWithValue("@NumeroLote", lote);

                    try
                    {
                        connection.Open();
                        object identificacionLote = commandFamilia.ExecuteScalar();
                        etiqueta.Text = identificacionLote != null ? identificacionLote.ToString() : "Sin identificación";
                    }
                    catch
                    {
                        etiqueta.Text = "Sin identificación";
                    }
                }
            }
        }

        private void OnLoteSeleccionado(string lote)
        {
            SeleccionAccionControl seleccionAccionControl = new SeleccionAccionControl();
            seleccionAccionControl.Dock = DockStyle.Fill;

            Form mainForm = this.FindForm();
            if (mainForm != null)
            {
                mainForm.Controls.Clear();
                mainForm.Controls.Add(seleccionAccionControl);
            }

            LoteSeleccionado?.Invoke(lote);
        }

        private void MostrarMensajeAccesible(string message, string caption)
        {
            Form form = new Form
            {
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(600, 260),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                ControlBox = false,
                BackColor = Color.White,
                TopMost = true
            };

            Label lblMessage = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                BackColor = Color.White,
                AutoSize = false
            };
            form.Controls.Add(lblMessage);

            Timer timer = new Timer
            {
                Interval = 3000
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                form.Close();
            };

            form.Load += (s, e) => { timer.Start(); };
            form.ShowDialog();
        }
    }
}