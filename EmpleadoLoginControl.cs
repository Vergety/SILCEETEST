using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.Drawing;

namespace SILCEE
{
    public partial class EmpleadoLoginControl : UserControl
    {
        private Timer typingTimer = new Timer { Interval = 800 };

        public event Action<int> EmpleadoAutenticado;

        // Método público para poner el foco en el textbox
        public void FocusOnTarjeta()
        {
            if (txtIdTarjeta != null && txtIdTarjeta.Enabled)
                txtIdTarjeta.Focus();
        }

        public EmpleadoLoginControl()
        {
            InitializeComponent();

            label1.Visible = false; // Oculto al inicio
            btnVerificar.Visible = false; // Oculto al inicio

            typingTimer.Tick += TypingTimer_Tick;
            txtIdTarjeta.TextChanged += TxtIdTarjeta_TextChanged;
            btnVerificar.Click += (s, e) => VerificarEmpleado(txtIdTarjeta.Text);

            // Siempre poner el foco al inicializar
            FocusOnTarjeta();
        }

        private void TxtIdTarjeta_TextChanged(object sender, EventArgs e)
        {
            typingTimer.Stop();
            typingTimer.Start();
        }

        private void TypingTimer_Tick(object sender, EventArgs e)
        {
            typingTimer.Stop();
            VerificarEmpleado(txtIdTarjeta.Text);
        }

        private void VerificarEmpleado(string idTarjeta)
        {
            idTarjeta = idTarjeta.TrimStart('0');

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT NumeroEmpleado, Nombre, Apellidos FROM Empleados WHERE IdTarjeta = @IdTarjeta";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdTarjeta", idTarjeta);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int numeroEmpleado = reader.GetInt32(0);
                                string nombre = reader.GetString(1);
                                string apellidos = reader.GetString(2);
                                string nombreCompleto = $"{nombre} {apellidos}";

                                label1.Text = nombreCompleto;
                                label1.Visible = true;
                                btnVerificar.Visible = false;

                                MostrarConfirmacionEmpleado(nombreCompleto, numeroEmpleado);
                            }
                            else
                            {
                                label1.Text = "";
                                label1.Visible = false;
                                btnVerificar.Visible = true; // Solo aparece si hay error

                                UtilidadesMensajes.MostrarMensajeAccesible(
                                    "Empleado no encontrado.\nPor favor, revisa el número de tarjeta o solicita ayuda.",
                                    "Error de autenticación",
                                    "error"
                                );
                                // Vuelve a poner el foco en el textbox para el siguiente intento
                                FocusOnTarjeta();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    btnVerificar.Visible = true; // También aparece si hay error de conexión

                    UtilidadesMensajes.MostrarMensajeAccesible(
                        "Error al conectarse a la base de datos:\n" + ex.Message,
                        "Error de conexión",
                        "error"
                    );
                    FocusOnTarjeta();
                }
            }
        }

        private void MostrarConfirmacionEmpleado(string nombreCompleto, int numeroEmpleado)
        {
            Form confirmForm = new Form
            {
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(600, 320),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Confirmar identidad",
                ControlBox = false,
                BackColor = Color.White,
                TopMost = true
            };

            Label lblMessage = new Label
            {
                Text = $"¿Eres {nombreCompleto}?",
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                BackColor = Color.White,
                Height = 100
            };

            Button btnSi = new Button
            {
                Text = "Sí, soy yo",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                BackColor = Color.Green,
                ForeColor = Color.White,
                DialogResult = DialogResult.Yes,
                Height = 70,
                Width = 210,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnNo = new Button
            {
                Text = "No, no soy yo",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                BackColor = Color.Red,
                ForeColor = Color.White,
                DialogResult = DialogResult.No,
                Height = 70,
                Width = 210,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel panelBotones = new Panel
            {
                Width = confirmForm.ClientSize.Width,
                Height = 90,
                Top = 150,
                Left = 0
            };

            // Centramos los botones horizontalmente
            btnSi.Left = (panelBotones.Width / 2) - btnSi.Width - 20;
            btnNo.Left = (panelBotones.Width / 2) + 20;
            btnSi.Top = btnNo.Top = (panelBotones.Height - btnSi.Height) / 2;

            panelBotones.Controls.Add(btnSi);
            panelBotones.Controls.Add(btnNo);

            confirmForm.Controls.Add(lblMessage);
            confirmForm.Controls.Add(panelBotones);

            btnSi.Click += (s, e) =>
            {
                confirmForm.DialogResult = DialogResult.Yes;
                confirmForm.Close();
            };

            btnNo.Click += (s, e) =>
            {
                confirmForm.DialogResult = DialogResult.No;
                confirmForm.Close();
            };

            var result = confirmForm.ShowDialog();

            if (result == DialogResult.Yes)
            {
                EmpleadoAutenticado?.Invoke(numeroEmpleado);
            }
            else
            {
                txtIdTarjeta.Text = "";
                label1.Text = "";
                label1.Visible = false;
                UtilidadesMensajes.MostrarMensajeAccesible(
                    "Por favor, pase su tarjeta nuevamente.",
                    "Identidad no confirmada",
                    "info"
                );
                // Vuelve a poner el foco en el textbox para el siguiente intento
                FocusOnTarjeta();
            }
        }
    }
}