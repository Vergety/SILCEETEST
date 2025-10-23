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
    public partial class EmpleadoDetalleForm : Form
    {
        private DataTable datosEmpleado;
        private DateTime fechaInicio;
        private DateTime fechaFin;
        private string nombreEmpleado;

        private Chart chart2;
        private Panel panelBotones;
        private Label lblTotal;

        public EmpleadoDetalleForm(DataTable datosEmpleado, DateTime fechaInicio, DateTime fechaFin, string nombreEmpleado)
        {
            InitializeComponent();

            this.datosEmpleado = datosEmpleado;
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
            this.nombreEmpleado = nombreEmpleado;

            // === LISTVIEW CONFIG ===
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Columns.Clear();
            listView1.Columns.Add("NumeroLote", 120);
            listView1.Columns.Add("IdentificacionLote", 150);
            listView1.Columns.Add("CantidadProducto", 100);
            listView1.Columns.Add("Accion", 100);
            listView1.Columns.Add("FechaHoraInicio", 140);
            listView1.Columns.Add("FechaHoraFin", 140);
            listView1.Columns.Add("TiempoReal", 120);

            int totalCantidad = 0;

            foreach (DataRow row in datosEmpleado.Rows)
            {
                // Solo cuenta y muestra tareas terminadas (con FechaHoraFin NO nulo)
                if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                {
                    var item = new ListViewItem(row["NumeroLote"].ToString());
                    item.SubItems.Add(row.Table.Columns.Contains("IdentificacionLote") ? row["IdentificacionLote"].ToString() : "");
                    item.SubItems.Add(row["CantidadProducto"].ToString());
                    item.SubItems.Add(row.Table.Columns.Contains("Accion") ? row["Accion"].ToString() : "");
                    item.SubItems.Add(!row.IsNull("FechaHoraInicio") ? Convert.ToDateTime(row["FechaHoraInicio"]).ToString("dd/MM/yyyy HH:mm") : "");
                    item.SubItems.Add(Convert.ToDateTime(row["FechaHoraFin"]).ToString("dd/MM/yyyy HH:mm"));
                    item.SubItems.Add(row.Table.Columns.Contains("TiempoReal") ? row["TiempoReal"].ToString() : "");
                    listView1.Items.Add(item);

                    if (int.TryParse(row["CantidadProducto"].ToString(), out int cantidad))
                        totalCantidad += cantidad;
                }
            }

            // === LABEL TOTAL CANTIDAD ===
            lblTotal = new Label
            {
                Text = $"Total cantidad manipulada: {totalCantidad}",
                AutoSize = false,
                Height = 40,
                Dock = DockStyle.Bottom,
                Font = new System.Drawing.Font("Segoe UI", 17, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.DarkBlue,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Padding = new Padding(0, 8, 0, 8)
            };
            this.Controls.Add(lblTotal);

            MessageBox.Show($"Total cantidad manipulada por el empleado en el rango: {totalCantidad}",
                "Total Producción", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // === PANEL DE BOTONES ===
            panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 200,
                BackColor = System.Drawing.Color.Transparent
            };
            this.Controls.Add(panelBotones);

            Button btnVerTabla = new Button
            {
                Text = "Volver a Tabla",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.LightGray
            };
            btnVerTabla.Click += btnVerTabla_Click;
            panelBotones.Controls.Add(btnVerTabla);

            Button btnGraficos = new Button
            {
                Text = "Gráficos",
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

            chart2 = this.Controls.OfType<Chart>().FirstOrDefault(c => c.Name == "chart2");
            if (chart2 == null)
            {
                chart2 = new Chart
                {
                    Name = "chart2",
                    Dock = DockStyle.Fill,
                    Visible = false,
                    BackColor = System.Drawing.Color.White
                };
                var area = new ChartArea("MainArea");
                chart2.ChartAreas.Add(area);
                this.Controls.Add(chart2);
                chart2.BringToFront();
            }
            else
            {
                chart2.Visible = false;
                chart2.BringToFront();
            }

            listView1.Dock = DockStyle.Fill;
            listView1.BringToFront();
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "Archivo Excel (*.csv)|*.csv",
                Title = "Guardar como Excel",
                FileName = "ProduccionEmpleado.csv"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < datosEmpleado.Columns.Count; i++)
                    {
                        sb.Append(datosEmpleado.Columns[i].ColumnName);
                        if (i < datosEmpleado.Columns.Count - 1)
                            sb.Append(";");
                    }
                    sb.AppendLine();

                    foreach (DataRow row in datosEmpleado.Rows)
                    {
                        if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                        {
                            for (int i = 0; i < datosEmpleado.Columns.Count; i++)
                            {
                                sb.Append(row[i].ToString().Replace(";", ","));
                                if (i < datosEmpleado.Columns.Count - 1)
                                    sb.Append(";");
                            }
                            sb.AppendLine();
                        }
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
                FileName = "ProduccionEmpleado.pdf"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var stream = new FileStream(dlg.FileName, FileMode.Create))
                    {
                        var doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
                        var writer = PdfWriter.GetInstance(doc, stream);
                        doc.Open();

                        var tituloFont = FontFactory.GetFont(FontFactory.HELVETICA, 18, iTextSharp.text.Font.BOLD);
                        var encabezadoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                        var celdaFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
                        var rangoFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, iTextSharp.text.Font.NORMAL);

                        var titulo = new Paragraph($"Producción {nombreEmpleado}", tituloFont);
                        titulo.Alignment = Element.ALIGN_CENTER;
                        doc.Add(titulo);

                        var rangoFechas = $"Rango seleccionado: {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}";
                        var rangoFechasParagraph = new Paragraph(rangoFechas, rangoFont);
                        rangoFechasParagraph.Alignment = Element.ALIGN_LEFT;
                        rangoFechasParagraph.SpacingAfter = 10;
                        doc.Add(rangoFechasParagraph);

                        if (chart2.Visible)
                        {
                            int originalWidth = chart2.Width;
                            int originalHeight = chart2.Height;
                            chart2.Width = 1200;
                            chart2.Height = 500;

                            using (var chartImageStream = new MemoryStream())
                            {
                                chart2.SaveImage(chartImageStream, ChartImageFormat.Png);
                                iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(chartImageStream.ToArray());
                                chartImage.Alignment = Element.ALIGN_CENTER;
                                float maxWidth = doc.PageSize.Width - doc.LeftMargin - doc.RightMargin;
                                float maxHeight = doc.PageSize.Height - doc.TopMargin - doc.BottomMargin;
                                chartImage.ScaleToFit(maxWidth, maxHeight);
                                doc.Add(chartImage);
                            }
                            chart2.Width = originalWidth;
                            chart2.Height = originalHeight;
                        }
                        else
                        {
                            var table = new PdfPTable(datosEmpleado.Columns.Count)
                            {
                                WidthPercentage = 100
                            };

                            foreach (DataColumn col in datosEmpleado.Columns)
                                table.AddCell(new Phrase(col.ColumnName, encabezadoFont));

                            foreach (DataRow row in datosEmpleado.Rows)
                            {
                                if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                                {
                                    foreach (var cell in row.ItemArray)
                                        table.AddCell(new Phrase(cell?.ToString() ?? "", celdaFont));
                                }
                            }

                            doc.Add(table);

                            int totalCantidad = 0;
                            foreach (DataRow row in datosEmpleado.Rows)
                            {
                                if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                                {
                                    if (int.TryParse(row["CantidadProducto"].ToString(), out int cantidad))
                                        totalCantidad += cantidad;
                                }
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
            if (datosEmpleado == null || datosEmpleado.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para graficar.");
                return;
            }

            listView1.Visible = false;
            chart2.Visible = true;

            chart2.Series.Clear();
            chart2.Titles.Clear();
            chart2.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chart2.ChartAreas[0].AxisX.Interval = 1;

            var serie = chart2.Series.Add("Cantidad producida");
            serie.ChartType = SeriesChartType.Column;

            TimeSpan rango = fechaFin - fechaInicio;
            if (rango.TotalDays <= 1)
            {
                var produccionPorHora = new Dictionary<string, int>();
                for (int h = 0; h < 24; h++)
                    produccionPorHora[h.ToString("D2") + ":00"] = 0;

                foreach (DataRow row in datosEmpleado.Rows)
                {
                    if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                    {
                        DateTime fecha = Convert.ToDateTime(row["FechaHoraInicio"]);
                        string hora = fecha.Hour.ToString("D2") + ":00";
                        int cantidad = Convert.ToInt32(row["CantidadProducto"]);
                        if (produccionPorHora.ContainsKey(hora))
                            produccionPorHora[hora] += cantidad;
                    }
                }

                foreach (var kvp in produccionPorHora)
                    serie.Points.AddXY(kvp.Key, kvp.Value);

                chart2.Titles.Add($"Producción por horas de {nombreEmpleado}");
                chart2.ChartAreas[0].AxisX.Title = "Hora";
                chart2.ChartAreas[0].AxisY.Title = "Cantidad";
            }
            else if (rango.TotalDays <= 31)
            {
                var produccionPorDia = new Dictionary<string, int>();
                for (var fecha = fechaInicio.Date; fecha <= fechaFin.Date; fecha = fecha.AddDays(1))
                    produccionPorDia[fecha.ToString("dd/MM/yyyy")] = 0;

                foreach (DataRow row in datosEmpleado.Rows)
                {
                    if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                    {
                        DateTime fecha = Convert.ToDateTime(row["FechaHoraInicio"]);
                        string dia = fecha.ToString("dd/MM/yyyy");
                        int cantidad = Convert.ToInt32(row["CantidadProducto"]);
                        if (produccionPorDia.ContainsKey(dia))
                            produccionPorDia[dia] += cantidad;
                    }
                }

                foreach (var kvp in produccionPorDia)
                    serie.Points.AddXY(kvp.Key, kvp.Value);

                chart2.Titles.Add($"Producción por días de {nombreEmpleado}");
                chart2.ChartAreas[0].AxisX.Title = "Día";
                chart2.ChartAreas[0].AxisY.Title = "Cantidad";
            }
            else
            {
                var produccionPorMes = new Dictionary<string, int>();
                for (var fecha = new DateTime(fechaInicio.Year, fechaInicio.Month, 1); fecha <= fechaFin; fecha = fecha.AddMonths(1))
                {
                    string mes = fecha.ToString("MM/yyyy");
                    produccionPorMes[mes] = 0;
                }

                foreach (DataRow row in datosEmpleado.Rows)
                {
                    if (row.Table.Columns.Contains("FechaHoraFin") && !row.IsNull("FechaHoraFin"))
                    {
                        DateTime fecha = Convert.ToDateTime(row["FechaHoraInicio"]);
                        string mes = fecha.ToString("MM/yyyy");
                        if (produccionPorMes.ContainsKey(mes))
                            produccionPorMes[mes] += Convert.ToInt32(row["CantidadProducto"]);
                    }
                }

                foreach (var kvp in produccionPorMes)
                    serie.Points.AddXY(kvp.Key, kvp.Value);

                chart2.Titles.Add($"Producción por meses de {nombreEmpleado}");
                chart2.ChartAreas[0].AxisX.Title = "Mes";
                chart2.ChartAreas[0].AxisY.Title = "Cantidad";
            }

            serie.IsValueShownAsLabel = true;
            serie.LabelForeColor = System.Drawing.Color.Red;
            serie.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);

            lblTotal.Visible = false;
        }

        private void btnVerTabla_Click(object sender, EventArgs e)
        {
            chart2.Visible = false;
            listView1.Visible = true;
            lblTotal.Visible = true;
        }
    }
}