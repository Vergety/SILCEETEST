using System;
using System.Drawing;
using System.Windows.Forms;

namespace SILCEE
{
    public static class UtilidadesMensajes
    {
        /// <summary>
        /// Muestra un mensaje visualmente accesible, con colores y fuentes grandes.
        /// </summary>
        /// <param name="mensaje">Texto del mensaje</param>
        /// <param name="titulo">Título de la ventana</param>
        /// <param name="tipo">Tipo: "exito", "error", "advertencia", "info"</param>
        /// <param name="mantenerHastaCerrar">Si true, el usuario debe cerrar el mensaje manualmente</param>
        public static void MostrarMensajeAccesible(string mensaje, string titulo, string tipo = "info", bool mantenerHastaCerrar = true)
        {
            Color fondo = Color.White;
            Color texto = Color.Black;
            Icon icono = SystemIcons.Information;

            switch (tipo.ToLower())
            {
                case "error":
                    fondo = Color.DarkRed;
                    texto = Color.White;
                    icono = SystemIcons.Error;
                    break;
                case "exito":
                    fondo = Color.DarkGreen;
                    texto = Color.White;
                    icono = SystemIcons.Information;
                    break;
                case "advertencia":
                    fondo = Color.Goldenrod;
                    texto = Color.Black;
                    icono = SystemIcons.Warning;
                    break;
                case "info":
                    fondo = Color.MediumBlue;
                    texto = Color.White;
                    icono = SystemIcons.Information;
                    break;
            }

            Form form = new Form
            {
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(600, 320),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = titulo,
                BackColor = fondo,
                ControlBox = false,
                TopMost = true // Importante para accesibilidad
            };

            Label lblMessage = new Label
            {
                Text = mensaje,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = texto,
                BackColor = fondo,
                AutoSize = false
            };
            form.Controls.Add(lblMessage);

            PictureBox pbIcon = new PictureBox
            {
                Image = icono.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(100, 100),
                Location = new Point(30, 30),
                BackColor = fondo
            };
            form.Controls.Add(pbIcon);

            Button btnCerrar = new Button
            {
                Text = "CERRAR",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = fondo,
                Dock = DockStyle.Bottom,
                Height = 80,
                TabIndex = 0
            };
            btnCerrar.Click += (s, e) => form.Close();
            form.Controls.Add(btnCerrar);

            // Si el mensaje es temporizado y no requiere cierre manual
            if (!mantenerHastaCerrar)
            {
                Timer timer = new Timer
                {
                    Interval = 3500
                };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    form.Close();
                };
                form.Load += (s, e) => { timer.Start(); };
            }

            // Permite cerrar con ESC
            form.KeyPreview = true;
            form.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) form.Close(); };

            form.ShowDialog();
        }
    }
}