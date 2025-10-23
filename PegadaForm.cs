using System;
using System.Drawing;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class PegadaForm : Form
    {
        public int CantidadSeleccionada { get; private set; }

        public PegadaForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Etiqueta descriptiva
            Label titulo = new Label
            {
                Text = "Selecciona la cantidad a pegar",
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Height = 120
            };
            this.Controls.Add(titulo);
            titulo.BringToFront();

            // Panel de botones (2 filas por 3 columnas)
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 3,
                RowCount = 2,
                Height = 500,
                Padding = new Padding(80, 30, 80, 30),
            };

            // Configurar tamaño de columnas y filas
            for (int i = 0; i < panel.ColumnCount; i++)
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (int i = 0; i < panel.RowCount; i++)
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // Botones de cantidad
            CrearBoton(panel, 200, 0, 0);
            CrearBoton(panel, 300, 0, 1); // Botón nuevo
            CrearBoton(panel, 400, 0, 2);
            CrearBoton(panel, 500, 1, 0);
            CrearBoton(panel, 1000, 1, 1);
            // Puedes dejar la celda (1,2) vacía o agregar otro botón si lo necesitas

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
                Font = new Font("Segoe UI", 48, FontStyle.Bold)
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