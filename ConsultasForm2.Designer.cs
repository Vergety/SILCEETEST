namespace SILCEE
{
    partial class ConsultasForm2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.comboBoxEmpleados = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnConsultarEmpleado = new System.Windows.Forms.Button();
            this.btnSeguimientoEmpleado = new System.Windows.Forms.Button();
            this.comboBoxLotes = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnConsultarLote = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnListadoDiario = new System.Windows.Forms.Button();
            this.btnProduccion = new System.Windows.Forms.Button();
            this.btnBorrarTarea = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.comboPeriodo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboModoGrafica = new System.Windows.Forms.ComboBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnProduccionTotal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxEmpleados
            // 
            this.comboBoxEmpleados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxEmpleados.FormattingEnabled = true;
            this.comboBoxEmpleados.Location = new System.Drawing.Point(58, 60);
            this.comboBoxEmpleados.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxEmpleados.Name = "comboBoxEmpleados";
            this.comboBoxEmpleados.Size = new System.Drawing.Size(292, 24);
            this.comboBoxEmpleados.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(104, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Selecciona un empleado";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(577, 62);
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(132, 22);
            this.dtpDesde.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(577, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Desde:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(760, 40);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Hasta:";
            // 
            // btnConsultarEmpleado
            // 
            this.btnConsultarEmpleado.Location = new System.Drawing.Point(298, 120);
            this.btnConsultarEmpleado.Margin = new System.Windows.Forms.Padding(4);
            this.btnConsultarEmpleado.Name = "btnConsultarEmpleado";
            this.btnConsultarEmpleado.Size = new System.Drawing.Size(187, 40);
            this.btnConsultarEmpleado.TabIndex = 6;
            this.btnConsultarEmpleado.Text = "Consultar Empleado";
            this.btnConsultarEmpleado.UseVisualStyleBackColor = true;
            this.btnConsultarEmpleado.Click += new System.EventHandler(this.btnConsultarEmpleado_Click);
            // 
            // btnSeguimientoEmpleado
            // 
            this.btnSeguimientoEmpleado.Location = new System.Drawing.Point(526, 120);
            this.btnSeguimientoEmpleado.Margin = new System.Windows.Forms.Padding(4);
            this.btnSeguimientoEmpleado.Name = "btnSeguimientoEmpleado";
            this.btnSeguimientoEmpleado.Size = new System.Drawing.Size(194, 40);
            this.btnSeguimientoEmpleado.TabIndex = 11;
            this.btnSeguimientoEmpleado.Text = "Seguimiento Empleado";
            this.btnSeguimientoEmpleado.UseVisualStyleBackColor = true;
            this.btnSeguimientoEmpleado.Click += new System.EventHandler(this.btnSeguimientoEmpleado_Click);
            // 
            // comboBoxLotes
            // 
            this.comboBoxLotes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxLotes.FormattingEnabled = true;
            this.comboBoxLotes.Location = new System.Drawing.Point(58, 200);
            this.comboBoxLotes.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxLotes.Name = "comboBoxLotes";
            this.comboBoxLotes.Size = new System.Drawing.Size(291, 24);
            this.comboBoxLotes.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(104, 180);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Selecciona un lote:";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(760, 62);
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(4);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(132, 22);
            this.dtpHasta.TabIndex = 3;
            // 
            // btnConsultarLote
            // 
            this.btnConsultarLote.Location = new System.Drawing.Point(389, 200);
            this.btnConsultarLote.Margin = new System.Windows.Forms.Padding(4);
            this.btnConsultarLote.Name = "btnConsultarLote";
            this.btnConsultarLote.Size = new System.Drawing.Size(159, 40);
            this.btnConsultarLote.TabIndex = 9;
            this.btnConsultarLote.Text = "Consultar Lote";
            this.btnConsultarLote.UseVisualStyleBackColor = true;
            this.btnConsultarLote.Click += new System.EventHandler(this.btnConsultarLote_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(50, 300);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(411, 400);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.Visible = false;
            // 
            // dataGridView2
            // 
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(50, 300);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.Size = new System.Drawing.Size(510, 400);
            this.dataGridView2.TabIndex = 12;
            this.dataGridView2.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnProduccionTotal);
            this.panel1.Controls.Add(this.btnListadoDiario);
            this.panel1.Controls.Add(this.btnProduccion);
            this.panel1.Controls.Add(this.btnBorrarTarea);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.comboPeriodo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.comboModoGrafica);
            this.panel1.Controls.Add(this.comboBoxEmpleados);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dtpDesde);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtpHasta);
            this.panel1.Controls.Add(this.btnConsultarEmpleado);
            this.panel1.Controls.Add(this.btnSeguimientoEmpleado);
            this.panel1.Controls.Add(this.comboBoxLotes);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnConsultarLote);
            this.panel1.Location = new System.Drawing.Point(50, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1050, 250);
            this.panel1.TabIndex = 11;
            // 
            // btnListadoDiario
            // 
            this.btnListadoDiario.Location = new System.Drawing.Point(379, 40);
            this.btnListadoDiario.Name = "btnListadoDiario";
            this.btnListadoDiario.Size = new System.Drawing.Size(169, 23);
            this.btnListadoDiario.TabIndex = 18;
            this.btnListadoDiario.Text = "PRODUCCIÓN DIARIA";
            this.btnListadoDiario.UseVisualStyleBackColor = true;
            this.btnListadoDiario.Click += new System.EventHandler(this.btnListadoDiario_Click);
            // 
            // btnProduccion
            // 
            this.btnProduccion.Location = new System.Drawing.Point(555, 217);
            this.btnProduccion.Name = "btnProduccion";
            this.btnProduccion.Size = new System.Drawing.Size(165, 23);
            this.btnProduccion.TabIndex = 17;
            this.btnProduccion.Text = "PRODUCCION";
            this.btnProduccion.UseVisualStyleBackColor = true;
            this.btnProduccion.Click += new System.EventHandler(this.btnProduccion_Click);
            // 
            // btnBorrarTarea
            // 
            this.btnBorrarTarea.Location = new System.Drawing.Point(555, 180);
            this.btnBorrarTarea.Name = "btnBorrarTarea";
            this.btnBorrarTarea.Size = new System.Drawing.Size(165, 28);
            this.btnBorrarTarea.TabIndex = 16;
            this.btnBorrarTarea.Text = "BORRAR/TAREA";
            this.btnBorrarTarea.UseVisualStyleBackColor = true;
            this.btnBorrarTarea.Click += new System.EventHandler(this.btnBorrarTarea_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(815, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "seleccionar";
            // 
            // comboPeriodo
            // 
            this.comboPeriodo.FormattingEnabled = true;
            this.comboPeriodo.Location = new System.Drawing.Point(805, 200);
            this.comboPeriodo.Name = "comboPeriodo";
            this.comboPeriodo.Size = new System.Drawing.Size(152, 24);
            this.comboPeriodo.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(815, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "tiempo";
            // 
            // comboModoGrafica
            // 
            this.comboModoGrafica.FormattingEnabled = true;
            this.comboModoGrafica.Location = new System.Drawing.Point(804, 134);
            this.comboModoGrafica.Name = "comboModoGrafica";
            this.comboModoGrafica.Size = new System.Drawing.Size(148, 24);
            this.comboModoGrafica.TabIndex = 12;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(740, 335);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(300, 300);
            this.chart1.TabIndex = 13;
            this.chart1.Text = "chart1";
            // 
            // btnProduccionTotal
            // 
            this.btnProduccionTotal.Location = new System.Drawing.Point(382, 74);
            this.btnProduccionTotal.Name = "btnProduccionTotal";
            this.btnProduccionTotal.Size = new System.Drawing.Size(166, 23);
            this.btnProduccionTotal.TabIndex = 19;
            this.btnProduccionTotal.Text = "PRODUCCIÓN MES ";
            this.btnProduccionTotal.UseVisualStyleBackColor = true;
            this.btnProduccionTotal.Click += new System.EventHandler(this.btnProduccionTotal_Click);
            // 
            // ConsultasForm2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1152, 750);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.dataGridView2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ConsultasForm2";
            this.Text = "Consultas avanzadas";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxEmpleados;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnConsultarEmpleado;
        private System.Windows.Forms.Button btnSeguimientoEmpleado;
        private System.Windows.Forms.ComboBox comboBoxLotes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnConsultarLote;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboPeriodo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboModoGrafica;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnBorrarTarea;
        private System.Windows.Forms.Button btnProduccion;
        private System.Windows.Forms.Button btnListadoDiario;
        private System.Windows.Forms.Button btnProduccionTotal;
    }
}