using System;
using System.Drawing;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class CustomMessageBoxForm : Form
    {
        private Label messageLabel;
        private TableLayoutPanel mainPanel;
        private TableLayoutPanel buttonPanel;

        public CustomMessageBoxForm(string message, string employeeName)
        {
            InitializeComponent();
            this.Text = "Confirmar finalización";
            this.Size = new Size(900, 600);

            mainPanel = new TableLayoutPanel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.RowCount = 2;
            mainPanel.ColumnCount = 1;
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            this.Controls.Add(mainPanel);

            messageLabel = new Label();
            messageLabel.Text = $"Empleado: {employeeName}\n\n{message}";
            messageLabel.Dock = DockStyle.Fill;
            messageLabel.TextAlign = ContentAlignment.MiddleCenter;
            messageLabel.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            messageLabel.AutoSize = false;
            mainPanel.Controls.Add(messageLabel, 0, 0);

            // Panel de botones centrados
            buttonPanel = new TableLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.RowCount = 1;
            buttonPanel.ColumnCount = 2;
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonPanel.Padding = new Padding(300, 20, 300, 20); // Ajusta para centrar. Modifica si quieres más o menos separación.
            buttonPanel.AutoSize = false;

            Button yesButton = new Button();
            yesButton.Text = "Sí";
            yesButton.DialogResult = DialogResult.Yes;
            yesButton.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            yesButton.Dock = DockStyle.Fill;

            Button noButton = new Button();
            noButton.Text = "No";
            noButton.DialogResult = DialogResult.No;
            noButton.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            noButton.Dock = DockStyle.Fill;

            buttonPanel.Controls.Add(yesButton, 0, 0);
            buttonPanel.Controls.Add(noButton, 1, 0);

            mainPanel.Controls.Add(buttonPanel, 0, 1);
        }
    }
}