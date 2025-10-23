using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Diagnostics;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing.Imaging;

namespace SILCEE
{
    public partial class ProduccionGeneralForm : Form
    {
        private DataTable datosGeneral;
        private DateTime fechaInicio;
        private DateTime fechaFin;

        private Chart chart1;
        private Panel panelBotones;
        private Label lblTotal;
        private ListView listView1;

        public ProduccionGeneralForm(DataTable datosGeneral, DateTime fechaInicio, DateTime fechaFin)
        {
            InitializeComponent();

            this.datosGeneral = datosGeneral;
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;

            // === LISTVIEW CONFIG ===
            listView1 = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Dock = DockStyle.Fill
            };
            listView1.Columns.Add("NumeroEmpleado", 120);
            listView1.Columns.Add("NombreCompleto", 200);
            listView1.Columns.Add("TotalProducto", 140);

            int sumaTotal = 0;
            foreach (DataRow row in datosGeneral.Rows)
            {
                var item = new ListViewItem(row["NumeroEmpleado"].ToString());
                item.SubItems.Add(row["NombreCompleto"].ToString());
                item.SubItems.Add(row["TotalProducto"].ToString());

                if (int.TryParse(row["TotalProducto"].ToString(), out int cantidad))
                    sumaTotal += cantidad;

                listView1.Items.Add(item);
            }
            this.Controls.Add(listView1);

            // === LABEL TOTAL CANTIDAD ===
            lblTotal = new Label
            {
                Text = $"Producción total de todos los empleados: {sumaTotal}",
                AutoSize = false,
                Height = 40,
                Dock = DockStyle.Bottom,
                Font = new System.Drawing.Font("Segoe UI", 17, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.DarkGreen,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Padding = new Padding(0, 8, 0, 8)
            };
            this.Controls.Add(lblTotal);

            MessageBox.Show(
                $"La producción total desde el día 1 de {fechaInicio:MMMM} al día de hoy ({fechaFin:dd/MM/yyyy}) es de {sumaTotal} unidades.",
                "Producción Total", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // === PANEL DE BOTONES ===
            panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 180,
                BackColor = System.Drawing.Color.Transparent
            };
            this.Controls.Add(panelBotones);

            Button btnVerTabla = new Button
            {
                Text = "Ver Tabla",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.LightGray
            };
            btnVerTabla.Click += btnVerTabla_Click;
            panelBotones.Controls.Add(btnVerTabla);

            Button btnGraficos = new Button
            {
                Text = "Gráfica",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.LightSalmon
            };
            btnGraficos.Click += btnGraficos_Click;
            panelBotones.Controls.Add(btnGraficos);

            Button btnExportPdf = new Button
            {
                Text = "Exportar a PDF",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.LightSkyBlue
            };
            btnExportPdf.Click += BtnExportPdf_Click;
            panelBotones.Controls.Add(btnExportPdf);

            Button btnExportExcel = new Button
            {
                Text = "Exportar a Excel",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.LightGreen
            };
            btnExportExcel.Click += BtnExportExcel_Click;
            panelBotones.Controls.Add(btnExportExcel);

            chart1 = new Chart
            {
                Name = "chart1",
                Dock = DockStyle.Fill,
                Visible = false,
                BackColor = System.Drawing.Color.White
            };
            var area = new ChartArea("MainArea");
            chart1.ChartAreas.Add(area);
            this.Controls.Add(chart1);
            chart1.BringToFront();

            listView1.BringToFront();
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "Archivo Excel (*.csv)|*.csv",
                Title = "Guardar como Excel",
                FileName = "ProduccionGeneral.csv"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < datosGeneral.Columns.Count; i++)
                    {
                        sb.Append(datosGeneral.Columns[i].ColumnName);
                        if (i < datosGeneral.Columns.Count - 1)
                            sb.Append(";");
                    }
                    sb.AppendLine();

                    foreach (DataRow row in datosGeneral.Rows)
                    {
                        for (int i = 0; i < datosGeneral.Columns.Count; i++)
                        {
                            sb.Append(row[i].ToString().Replace(";", ","));
                            if (i < datosGeneral.Columns.Count - 1)
                                sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Exportación a Excel (CSV) completada.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo { FileName = dlg.FileName, UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnExportPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                Title = "Guardar como PDF",
                FileName = "ProduccionGeneral.pdf"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var stream = new FileStream(dlg.FileName, FileMode.Create))
                    {
                        // Formato A4 vertical
                        var doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                        var writer = PdfWriter.GetInstance(doc, stream);
                        doc.Open();

                        var tituloFont = FontFactory.GetFont(FontFactory.HELVETICA, 18, iTextSharp.text.Font.BOLD);
                        var encabezadoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                        var celdaFont = FontFactory.GetFont(FontFactory.HELVETICA, 7, iTextSharp.text.Font.NORMAL);
                        var rangoFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, iTextSharp.text.Font.NORMAL);

                        var titulo = new Paragraph("Producción General", tituloFont);
                        titulo.Alignment = Element.ALIGN_CENTER;
                        doc.Add(titulo);

                        var rangoFechas = $"Rango seleccionado: {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}";
                        var rangoFechasParagraph = new Paragraph(rangoFechas, rangoFont);
                        rangoFechasParagraph.Alignment = Element.ALIGN_LEFT;
                        rangoFechasParagraph.SpacingAfter = 10;
                        doc.Add(rangoFechasParagraph);

                        if (chart1.Visible)
                        {
                            int originalWidth = chart1.Width;
                            int originalHeight = chart1.Height;
                            var originalFont = chart1.Series[0].Font;

                            // Ajusta el tamaño y la posición para maximizar el uso de la hoja
                            chart1.Width = 600;
                            chart1.Height = 1150;
                            chart1.ChartAreas[0].Position = new ElementPosition(2, 2, 96, 96); // casi toda la hoja
                            chart1.ChartAreas[0].InnerPlotPosition = new ElementPosition(25, 2, 72, 96); // más área para barras
                            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 8);
                            chart1.Series[0].Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);

                            using (var chartImageStream = new MemoryStream())
                            {
                                chart1.SaveImage(chartImageStream, ChartImageFormat.Png);
                                iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(chartImageStream.ToArray());
                                chartImage.Alignment = Element.ALIGN_CENTER;
                                float maxWidth = doc.PageSize.Width - doc.LeftMargin - doc.RightMargin;
                                float maxHeight = doc.PageSize.Height - doc.TopMargin - doc.BottomMargin;
                                chartImage.ScaleToFit(maxWidth, maxHeight);
                                doc.Add(chartImage);
                            }
                            chart1.Width = originalWidth;
                            chart1.Height = originalHeight;
                            chart1.Series[0].Font = originalFont;
                            // Opcional: restablece posiciones si lo necesitas en pantalla
                        }
                        else
                        {
                            var table = new PdfPTable(datosGeneral.Columns.Count)
                            {
                                WidthPercentage = 100
                            };

                            foreach (DataColumn col in datosGeneral.Columns)
                                table.AddCell(new Phrase(col.ColumnName, encabezadoFont));

                            foreach (DataRow row in datosGeneral.Rows)
                            {
                                foreach (var cell in row.ItemArray)
                                    table.AddCell(new Phrase(cell?.ToString() ?? "", celdaFont));
                            }

                            doc.Add(table);

                            int totalCantidad = 0;
                            foreach (DataRow row in datosGeneral.Rows)
                            {
                                if (int.TryParse(row["TotalProducto"].ToString(), out int cantidad))
                                    totalCantidad += cantidad;
                            }

                            var totalLabel = new Paragraph($"Total cantidad manipulada: {totalCantidad}", tituloFont);
                            totalLabel.Alignment = Element.ALIGN_RIGHT;
                            totalLabel.SpacingBefore = 12;
                            doc.Add(totalLabel);
                        }

                        doc.Close();
                        writer.Close();
                    }

                    MessageBox.Show("Exportación a PDF completada.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo { FileName = dlg.FileName, UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGraficos_Click(object sender, EventArgs e)
        {
            if (datosGeneral == null || datosGeneral.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para graficar.");
                return;
            }

            listView1.Visible = false;
            chart1.Visible = true;

            chart1.Series.Clear();
            chart1.Titles.Clear();

            // Ordenar por número de empleado
            var rowsOrdenadas = datosGeneral.AsEnumerable()
                .OrderBy(r => Convert.ToInt32(r["NumeroEmpleado"]))
                .ToList();

            var serie = chart1.Series.Add("Cantidad producida");
            serie.ChartType = SeriesChartType.Bar; // Barras horizontales

            // Etiqueta Y: número de empleado, X: cantidad producida
            foreach (var row in rowsOrdenadas)
            {
                string numEmpleado = row["NumeroEmpleado"].ToString();
                decimal total = Convert.ToDecimal(row["TotalProducto"]);
                var pointIndex = serie.Points.AddXY(numEmpleado, total);
            }

            // Suma total
            decimal sumaTotal = rowsOrdenadas.Sum(r => Convert.ToDecimal(r["TotalProducto"]));

            // Títulos
            chart1.Titles.Add("Producción mensual por empleado");
            var tituloTotal = new Title($"PRODUCCIÓN TOTAL: {sumaTotal} unidades", Docking.Top,
                new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold), System.Drawing.Color.DarkRed);
            chart1.Titles.Add(tituloTotal);

            // Ejes
            chart1.ChartAreas[0].AxisY.Title = "Nº Empleado";
            chart1.ChartAreas[0].AxisX.Title = ""; // Sin texto en el eje X
            chart1.ChartAreas[0].AxisX.LabelStyle.Enabled = false; // Sin etiquetas en el eje X

            // Configura el grid y fuente del eje Y
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 10);
            chart1.ChartAreas[0].AxisY.LabelStyle.Angle = 0;

            // Etiquetas a la derecha de cada barra
            serie.IsValueShownAsLabel = true;
            serie.LabelForeColor = System.Drawing.Color.Red;
            serie.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            serie.SmartLabelStyle.Enabled = true;
            serie.LabelAngle = 0;
            serie.LabelBackColor = System.Drawing.Color.Transparent;

            // Ajusta la posición interna para aprovechar el área
            chart1.ChartAreas[0].Position = new ElementPosition(2, 2, 96, 96);
            chart1.ChartAreas[0].InnerPlotPosition = new ElementPosition(25, 2, 72, 96);

            // Autoajuste de títulos de ejes
            chart1.ChartAreas[0].AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);

            lblTotal.Visible = false;
        }

        private void btnVerTabla_Click(object sender, EventArgs e)
        {
            chart1.Visible = false;
            listView1.Visible = true;
            lblTotal.Visible = true;
        }
    }
}