namespace SILCEE
{
    partial class LoteSeleccionadoForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonAceptar = new System.Windows.Forms.Button();
            this.listBoxLotes = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // buttonAceptar
            // 
            this.buttonAceptar.Location = new System.Drawing.Point(464, 548);
            this.buttonAceptar.Name = "buttonAceptar";
            this.buttonAceptar.Size = new System.Drawing.Size(148, 57);
            this.buttonAceptar.TabIndex = 0;
            this.buttonAceptar.Text = "SELECCIONAR";
            this.buttonAceptar.UseVisualStyleBackColor = true;
            this.buttonAceptar.Click += new System.EventHandler(this.buttonAceptar_Click);
            // 
            // listBoxLotes
            // 
            this.listBoxLotes.FormattingEnabled = true;
            this.listBoxLotes.ItemHeight = 16;
            this.listBoxLotes.Location = new System.Drawing.Point(39, 29);
            this.listBoxLotes.Name = "listBoxLotes";
            this.listBoxLotes.Size = new System.Drawing.Size(998, 484);
            this.listBoxLotes.TabIndex = 1;
            // 
            // LoteSeleccionadoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 739);
            this.Controls.Add(this.listBoxLotes);
            this.Controls.Add(this.buttonAceptar);
            this.Name = "LoteSeleccionadoForm";
            this.Text = "LoteSeleccionadoForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonAceptar;
        private System.Windows.Forms.ListBox listBoxLotes;
    }
}