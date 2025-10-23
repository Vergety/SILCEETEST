using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace SILCEE
{
    public partial class ProduccionForm : Form
    {
        private int numeroEmpleado;
        private string loteSeleccionado;
        private string accionSeleccionada;
        private int cantidadSeleccionada;

        public ProduccionForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            ConfigurarInicio();
        }

        private void ConfigurarInicio()
        {
            EmpleadoLoginControl empleadoLogin = new EmpleadoLoginControl();
            empleadoLogin.EmpleadoAutenticado += EmpleadoAutenticadoHandler;
            Controls.Clear();
            Controls.Add(empleadoLogin);

            empleadoLogin.FocusOnTarjeta();
        }

        private void EmpleadoAutenticadoHandler(int numeroEmpleado)
        {
            this.numeroEmpleado = numeroEmpleado;
            MostrarSeleccionTarea();
        }

        private void MostrarSeleccionTarea()
        {
            SeleccionarTareaControl seleccionarTarea = new SeleccionarTareaControl(numeroEmpleado);
            seleccionarTarea.TareaSeleccionada += tareaIniciar =>
            {
                if (tareaIniciar)
                {
                    MostrarSeleccionLote();
                }
                else
                {
                    MostrarTareaEnProceso();
                }
            };

            Controls.Clear();
            Controls.Add(seleccionarTarea);
        }

        private void MostrarSeleccionLote()
        {
            // Ahora SOLO inicializa el control, el propio control lee los lotes y activos de la BD (ID=1)
            SeleccionLoteControl seleccionLote = new SeleccionLoteControl();
            seleccionLote.LoteSeleccionado += lote => LoteSeleccionadoHandler(lote);
            Controls.Clear();
            Controls.Add(seleccionLote);
        }

        private void LoteSeleccionadoHandler(string loteSeleccionado)
        {
            this.loteSeleccionado = loteSeleccionado;
            MostrarSeleccionAccion();
        }

        private void MostrarSeleccionAccion()
        {
            SeleccionAccionControl seleccionAccion = new SeleccionAccionControl();
            seleccionAccion.AccionYcantidadSeleccionada += (accion, cantidad) =>
            {
                accionSeleccionada = accion;
                cantidadSeleccionada = cantidad;
                MostrarResumenYComienzo();
            };

            Controls.Clear();
            Controls.Add(seleccionAccion);
        }

        private void MostrarResumenYComienzo()
        {
            Console.WriteLine($"[LOG] CREANDO ResumenYComienzoControl {DateTime.Now:HH:mm:ss.fff}");

            ResumenYComienzoControl resumenYComienzo = new ResumenYComienzoControl(
                $"{GetNombreCompleto(numeroEmpleado)}",
                loteSeleccionado,
                accionSeleccionada,
                cantidadSeleccionada,
                numeroEmpleado,
                this
            );

            Console.WriteLine($"[LOG] SUSCRIBIENDO ProduccionGuardada {DateTime.Now:HH:mm:ss.fff}");

            resumenYComienzo.ProduccionGuardada -= ResumenYComienzo_ProduccionGuardada;
            resumenYComienzo.ProduccionGuardada += ResumenYComienzo_ProduccionGuardada;

            Controls.Clear();
            Controls.Add(resumenYComienzo);
        }

        private void ResumenYComienzo_ProduccionGuardada(bool success)
        {
            Console.WriteLine($"[LOG] EVENTO ProduccionGuardada recibido {DateTime.Now:HH:mm:ss.fff} success={success}");

            if (success)
            {
                ShowTimedMessageAdapted(
                    "¡Producción guardada!\nTodo ha salido bien.",
                    "Éxito",
                    3000,
                    Color.DarkBlue
                );
            }
            else
            {
                ShowTimedMessageAdapted(
                    "¡Error!\nNo se pudo guardar la producción.\nIntenta de nuevo.",
                    "Error",
                    3000,
                    Color.DarkRed
                );
            }
        }

        private void ShowTimedMessageAdapted(string message, string caption, int duration, Color textColor, Action callback = null)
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
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = textColor,
                BackColor = Color.White,
                AutoSize = false
            };
            form.Controls.Add(lblMessage);

            Timer timer = new Timer
            {
                Interval = duration
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                form.Close();
                callback?.Invoke();
            };

            form.Load += (s, e) => { timer.Start(); };
            form.ShowDialog();
        }

        private void MostrarTareaEnProceso()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT NumeroLote, Accion, CantidadProducto, FechaHoraInicio FROM ProduccionDiaria " +
                               "WHERE NumeroEmpleado = @NumeroEmpleado AND FechaHoraFin IS NULL";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        string lote = reader["NumeroLote"].ToString();
                        string accion = reader["Accion"].ToString();
                        int cantidad = (int)reader["CantidadProducto"];
                        DateTime fechaInicio = (DateTime)reader["FechaHoraInicio"];

                        reader.Close();

                        ShowTimedMessageAdapted(
                            $"Tarea en curso:\nLote: {lote}\nAcción: {accion}\nCantidad: {cantidad}\nInicio: {fechaInicio:dd/MM/yyyy HH:mm}\n\n¿Finalizar tarea?",
                            "Confirmar finalización",
                            2000,
                            Color.Black,
                            () => CompletarTarea(connection)
                        );
                    }
                    else
                    {
                        ShowNoTareaPendienteMessage();
                    }
                }
            }
        }

        private void ShowNoTareaPendienteMessage()
        {
            Form form = new Form
            {
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(600, 260),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Sin Tarea Abierta",
                ControlBox = false,
                BackColor = Color.White,
                TopMost = true
            };

            Label lblMessage = new Label
            {
                Text = "No hay ninguna tarea en curso para finalizar.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                BackColor = Color.White,
                AutoSize = false
            };
            form.Controls.Add(lblMessage);

            Timer timer = new Timer
            {
                Interval = 3000 // 3 segundos
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                form.Close();
            };

            form.Load += (s, e) => { timer.Start(); };
            form.ShowDialog();
        }

        private void CompletarTarea(SqlConnection connection)
        {
            string updateQuery = "UPDATE ProduccionDiaria SET FechaHoraFin = @FechaHoraFin WHERE NumeroEmpleado = @NumeroEmpleado AND FechaHoraFin IS NULL";

            using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
            {
                updateCommand.Parameters.AddWithValue("@FechaHoraFin", DateTime.Now);
                updateCommand.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);

                updateCommand.ExecuteNonQuery();
            }

            ShowTimedMessageAdapted(
                "¡Tarea finalizada!\nExcelente trabajo.",
                "Éxito",
                2000,
                Color.DarkGreen
            );
        }

        public string GetNombreCompleto(int numeroEmpleado)
        {
            string nombreCompleto = string.Empty;

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Nombre, Apellidos FROM Empleados WHERE NumeroEmpleado = @NumeroEmpleado";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nombre = reader["Nombre"].ToString();
                            string apellido = reader["Apellidos"].ToString();
                            nombreCompleto = $"{nombre} {apellido}";
                        }
                    }
                }
            }
            return nombreCompleto;
        }

        public void ReiniciarFormulario()
        {
            Controls.Clear();

            EmpleadoLoginControl empleadoLogin = new EmpleadoLoginControl();
            empleadoLogin.EmpleadoAutenticado += EmpleadoAutenticadoHandler;
            Controls.Add(empleadoLogin);

            empleadoLogin.FocusOnTarjeta();
        }
    }
}