using System;
using System.Drawing;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class EmbolsarForm : Form
    {
        public int CantidadSeleccionada { get; private set; }

        public EmbolsarForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Etiqueta descriptiva
            Label titulo = new Label
            {
                Text = "Selecciona la cantidad a embolsar",
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Height = 120
            };
            this.Controls.Add(titulo);
            titulo.BringToFront();

            // Panel de botones
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 4,
                RowCount = 5,
                Height = 600,
                Padding = new Padding(40, 20, 40, 20),
            };

            for (int i = 0; i < panel.ColumnCount; i++)
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            for (int i = 0; i < panel.RowCount; i++)
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

            int idx = 0;
            for (int row = 0; row < panel.RowCount; row++)
            {
                for (int col = 0; col < panel.ColumnCount; col++)
                {
                    int cantidad = 100 + idx * 100;
                    if (cantidad > 2000) break;
                    CrearBoton(panel, cantidad, row, col);
                    idx++;
                }
            }
            this.Controls.Add(panel);
            panel.BringToFront();
        }

        private void CrearBoton(TableLayoutPanel panel, int cantidad, int row, int col)
        {
            Button btnCantidad = new Button
            {
                Text = cantidad.ToString(),
                Dock = DockStyle.Fill,
                Margin = new Padding(16),
                BackColor = Color.White,
                ForeColor = Color.DarkSlateGray,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 32, FontStyle.Bold)
            };
            btnCantidad.FlatAppearance.BorderSize = 3;
            btnCantidad.FlatAppearance.BorderColor = Color.DarkSlateGray;
            btnCantidad.MouseEnter += (s, e) => btnCantidad.BackColor = Color.LightSkyBlue;
            btnCantidad.MouseLeave += (s, e) => btnCantidad.BackColor = Color.White;
            btnCantidad.Click += (s, e) =>
            {
                CantidadSeleccionada = cantidad;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
            panel.Controls.Add(btnCantidad, col, row);
        }
    }
}