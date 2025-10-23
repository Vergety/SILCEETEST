using System;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class CantidadDevolverForm : Form
    {
        public int CantidadSeleccionada { get; private set; }

        public CantidadDevolverForm(int cantidadPropuesta)
        {
            InitializeComponent();

            lblMensaje.Text = $"Cantidad a devolver al stock: {cantidadPropuesta} unidades.";
            txtCantidad.Text = cantidadPropuesta.ToString();

            btnAceptar.Click += (s, e) => {
                int cantidad;
                if (int.TryParse(txtCantidad.Text.Trim(), out cantidad) && cantidad >= 0)
                {
                    CantidadSeleccionada = cantidad;
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Introduce una cantidad válida.");
                }
            };
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; };
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }
    }
}