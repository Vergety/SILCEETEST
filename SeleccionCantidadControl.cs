using System;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class SeleccionCantidadControl : UserControl
    {
        public event Action<int> CantidadSeleccionada;

        private int numeroEmpleado;

        public SeleccionCantidadControl(string accion, int empleado)
        {
            InitializeComponent();
            numeroEmpleado = empleado;
            ConfigurarCantidad(accion);
        }

        private void ConfigurarCantidad(string accion)
        {
            TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                ColumnCount = 3,
                RowCount = 0,
                AutoSize = true,
                BackColor = System.Drawing.Color.White
            };
            this.Controls.Add(tableLayoutPanel);

            for (int i = 0; i < tableLayoutPanel.ColumnCount; i++)
            {
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }

            if (accion == "PEGADA")
            {
                AgregarBotonCantidad(tableLayoutPanel, 200);
                AgregarBotonCantidad(tableLayoutPanel, 400);
                AgregarBotonCantidad(tableLayoutPanel, 500);
                AgregarBotonCantidad(tableLayoutPanel, 1000);
            }
            else if (accion == "EMBOLSAR")
            {
                for (int i = 100; i <= 2000; i += 100)
                {
                    AgregarBotonCantidad(tableLayoutPanel, i);
                }
            }

            Button btnAtras = new Button
            {
                Text = "Atrás",
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = System.Drawing.Color.LightCoral,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };
            btnAtras.FlatAppearance.BorderSize = 0;
            btnAtras.Click += (s, e) => VolverASeleccionLote();
            this.Controls.Add(btnAtras);
        }

        private void AgregarBotonCantidad(TableLayoutPanel tableLayout, int cantidad)
        {
            Button btnCantidad = new Button
            {
                Text = cantidad.ToString(),
                Width = 100,
                Height = 50,
                Margin = new Padding(10),
                BackColor = System.Drawing.Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };
            btnCantidad.FlatAppearance.BorderSize = 0;
            btnCantidad.Click += (s, e) => CantidadSeleccionada?.Invoke(cantidad);
            tableLayout.Controls.Add(btnCantidad);
        }

        private void VolverASeleccionLote()
        {
            var parentForm = this.Parent as ProduccionForm;

            if (parentForm != null)
            {
                parentForm.Controls.Clear();

                SeleccionLoteControl seleccionLoteControl = new SeleccionLoteControl();

                seleccionLoteControl.LoteSeleccionado += (lote) =>
                {
                    MessageBox.Show($"Lote seleccionado: {lote} por el empleado {numeroEmpleado}");
                };

                parentForm.Controls.Add(seleccionLoteControl);
            }
            else
            {
                MessageBox.Show("Error al volver a la selección de lote.");
            }
        }
    }
}