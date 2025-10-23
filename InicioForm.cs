using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration; // ¡Agrega esta referencia!

namespace SILCEE
{
    public partial class InicioForm : Form
    {
        public InicioForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Usar la cadena de conexión del App.config
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Conexión exitosa a la base de datos!", "Estado de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error de conexión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            adminForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProduccionForm produccionForm = new ProduccionForm();
            produccionForm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Solicitar la contraseña antes de mostrar el formulario de consultas
            string password = Prompt.ShowDialog("Introduce la contraseña para acceder a consultas:", "Acceso restringido");
            if (password == "Milara")
            {
                ConsultasForm2 consultasForm2 = new ConsultasForm2();
                consultasForm2.Show();
            }
            else
            {
                MessageBox.Show(
                    "Contraseña incorrecta. No tienes acceso a esta función.",
                    "Acceso Denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}