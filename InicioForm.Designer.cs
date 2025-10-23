namespace SILCEE
{
    partial class InicioForm
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonAdmin = new System.Windows.Forms.Button();
            this.buttonProduccion = new System.Windows.Forms.Button();
            this.buttonConsultas = new System.Windows.Forms.Button();
            this.logoSilcee = new System.Windows.Forms.PictureBox();
            this.panelBotones = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.logoSilcee)).BeginInit();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonAdmin
            // 
            this.buttonAdmin.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.buttonAdmin.Location = new System.Drawing.Point(166, 372);
            this.buttonAdmin.Name = "buttonAdmin";
            this.buttonAdmin.Size = new System.Drawing.Size(328, 68);
            this.buttonAdmin.TabIndex = 0;
            this.buttonAdmin.Text = "ADMINISTRACIÓN";
            this.buttonAdmin.UseVisualStyleBackColor = true;
            this.buttonAdmin.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonProduccion
            // 
            this.buttonProduccion.BackColor = System.Drawing.Color.IndianRed;
            this.buttonProduccion.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.buttonProduccion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonProduccion.Location = new System.Drawing.Point(3, 123);
            this.buttonProduccion.Name = "buttonProduccion";
            this.buttonProduccion.Size = new System.Drawing.Size(314, 114);
            this.buttonProduccion.TabIndex = 1;
            this.buttonProduccion.Text = "PRODUCCIÓN";
            this.buttonProduccion.UseVisualStyleBackColor = false;
            this.buttonProduccion.Click += new System.EventHandler(this.button2_Click);
            // 
            // buttonConsultas
            // 
            this.buttonConsultas.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.buttonConsultas.Location = new System.Drawing.Point(813, 372);
            this.buttonConsultas.Name = "buttonConsultas";
            this.buttonConsultas.Size = new System.Drawing.Size(314, 68);
            this.buttonConsultas.TabIndex = 2;
            this.buttonConsultas.Text = "BASE DATOS";
            this.buttonConsultas.UseVisualStyleBackColor = true;
            this.buttonConsultas.Click += new System.EventHandler(this.button4_Click);
            // 
            // logoSilcee
            // 
            this.logoSilcee.Image = global::SILCEE.Properties.Resources.logo_silcee;
            this.logoSilcee.Location = new System.Drawing.Point(3, 243);
            this.logoSilcee.Name = "logoSilcee";
            this.logoSilcee.Size = new System.Drawing.Size(314, 114);
            this.logoSilcee.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoSilcee.TabIndex = 3;
            this.logoSilcee.TabStop = false;
            // 
            // panelBotones
            // 
            this.panelBotones.BackColor = System.Drawing.Color.Transparent;
            this.panelBotones.ColumnCount = 1;
            this.panelBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelBotones.Controls.Add(this.buttonProduccion, 0, 1);
            this.panelBotones.Controls.Add(this.logoSilcee, 0, 2);
            this.panelBotones.Location = new System.Drawing.Point(500, 80);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.RowCount = 3;
            this.panelBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.panelBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.panelBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.panelBotones.Size = new System.Drawing.Size(320, 360);
            this.panelBotones.TabIndex = 0;
            // 
            // InicioForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1366, 900);
            this.Controls.Add(this.buttonAdmin);
            this.Controls.Add(this.panelBotones);
            this.Controls.Add(this.buttonConsultas);
            this.Name = "InicioForm";
            this.Text = "SILCEE BACKOFFICE";
            ((System.ComponentModel.ISupportInitialize)(this.logoSilcee)).EndInit();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonAdmin;
        private System.Windows.Forms.Button buttonProduccion;
        private System.Windows.Forms.Button buttonConsultas;
        private System.Windows.Forms.PictureBox logoSilcee;
        private System.Windows.Forms.TableLayoutPanel panelBotones;
    }
}