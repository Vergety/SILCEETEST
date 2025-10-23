namespace SILCEE
{
    partial class EmpleadoDetalleForm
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
            this.listView1 = new System.Windows.Forms.ListView();
            this.btnGraficos = new System.Windows.Forms.Button();
            this.btnVerTabla = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(38, 166);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(982, 485);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // btnGraficos
            // 
            this.btnGraficos.Location = new System.Drawing.Point(579, 66);
            this.btnGraficos.Name = "btnGraficos";
            this.btnGraficos.Size = new System.Drawing.Size(156, 48);
            this.btnGraficos.TabIndex = 1;
            this.btnGraficos.Text = "GRÁFICOS";
            this.btnGraficos.UseVisualStyleBackColor = true;
            this.btnGraficos.Click += new System.EventHandler(this.btnGraficos_Click);
            // 
            // btnVerTabla
            // 
            this.btnVerTabla.Location = new System.Drawing.Point(774, 66);
            this.btnVerTabla.Name = "btnVerTabla";
            this.btnVerTabla.Size = new System.Drawing.Size(171, 48);
            this.btnVerTabla.TabIndex = 2;
            this.btnVerTabla.Text = "VOLVER A TABLA";
            this.btnVerTabla.UseVisualStyleBackColor = true;
            this.btnVerTabla.Click += new System.EventHandler(this.btnVerTabla_Click);
            // 
            // EmpleadoDetalleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1090, 872);
            this.Controls.Add(this.btnVerTabla);
            this.Controls.Add(this.btnGraficos);
            this.Controls.Add(this.listView1);
            this.Name = "EmpleadoDetalleForm";
            this.Text = "EmpleadoDetalleForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btnGraficos;
        private System.Windows.Forms.Button btnVerTabla;
    }
}