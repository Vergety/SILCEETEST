using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class ConsultasForm2 : Form
    {
        // === LISTA DE FESTIVOS EDITABLE ===
        private List<DateTime> festivos = new List<DateTime>
        {
            new DateTime(2025, 8, 15), // 15 de agosto
            new DateTime(2025, 9, 8),  // 8 de septiembre
            new DateTime(2025, 10, 13),// 13 de octubre
            new DateTime(2025, 11, 1), // 1 de noviembre
            new DateTime(2025, 12, 8), // 8 de diciembre
            new DateTime(2025, 12, 25) // 25 de diciembre
        };

        private Dictionary<string, string> sugerenciasLotes = new Dictionary<string, string>();

        public ConsultasForm2()
        {
            InitializeComponent();

            comboBoxLotes.DropDownStyle = ComboBoxStyle.DropDown;
            comboBoxLotes.AutoCompleteMode = AutoCompleteMode.Suggest;
            comboBoxLotes.AutoCompleteSource = AutoCompleteSource.CustomSource;
            comboBoxLotes.TextUpdate += comboBoxLotes_TextUpdate;
            comboBoxLotes.DropDown += comboBoxLotes_DropDown;

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;

            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            chart1.Visible = false;

            comboModoGrafica.Items.AddRange(new string[] { "Por Mes", "Por Semana" });
            comboModoGrafica.SelectedIndex = 0;
            comboModoGrafica.SelectedIndexChanged += comboModoGrafica_SelectedIndexChanged;

            comboPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboPeriodo.SelectedIndexChanged += comboPeriodo_SelectedIndexChanged;
            LlenarComboPeriodo();

            CargarEmpleados();

            InitLoteAutocomplete();
            CargarLotesIniciales();
        }

        private void CargarLotesIniciales()
        {
            List<Tuple<string, string>> lotes = BuscarLotesEnBD("");
            sugerenciasLotes.Clear();
            foreach (var lote in lotes)
                sugerenciasLotes[lote.Item1] = lote.Item2;

            comboBoxLotes.Items.Clear();
            comboBoxLotes.Items.AddRange(lotes.ConvertAll(l => l.Item1).ToArray());
        }

        private void comboBoxLotes_DropDown(object sender, EventArgs e)
        {
            if (comboBoxLotes.Items.Count == 0)
            {
                CargarLotesIniciales();
            }
        }

        public static int CalcularMinutosLaborables(DateTime fechaInicio, DateTime fechaFin, List<DateTime> festivos)
        {
            int minutos = 0;
            DateTime actual = fechaInicio;

            while (actual < fechaFin)
            {
                if (actual.Month == 8)
                {
                    actual = new DateTime(actual.Year, 9, 1, 7, 0, 0);
                    if (actual >= fechaFin) break;
                }

                if (actual.DayOfWeek == DayOfWeek.Saturday || actual.DayOfWeek == DayOfWeek.Sunday)
                {
                    int diasHastaLunes = ((int)DayOfWeek.Monday - (int)actual.DayOfWeek + 7) % 7;
                    actual = actual.Date.AddDays(diasHastaLunes).AddHours(7);
                    if (actual >= fechaFin) break;
                }

                if (festivos.Contains(actual.Date))
                {
                    actual = actual.Date.AddDays(1).AddHours(7);
                    if (actual >= fechaFin) break;
                }

                if (actual.TimeOfDay < TimeSpan.FromHours(7))
                    actual = actual.Date.AddHours(7);

                if (actual.TimeOfDay >= TimeSpan.FromHours(15))
                {
                    actual = actual.Date.AddDays(1).AddHours(7);
                    continue;
                }

                DateTime finTurno = actual.Date.AddHours(15);
                DateTime siguiente = fechaFin < finTurno ? fechaFin : finTurno;

                minutos += (int)(siguiente - actual).TotalMinutes;
                actual = siguiente;
            }
            return minutos;
        }

        public static string FormatearTiempoDesdeMinutos(int minutos)
        {
            if (minutos <= 0)
                return "0 minutos";

            TimeSpan ts = TimeSpan.FromMinutes(minutos);
            List<string> partes = new List<string>();

            if (ts.Days > 0)
                partes.Add($"{ts.Days} día{(ts.Days > 1 ? "s" : "")}");
            if (ts.Hours > 0)
                partes.Add($"{ts.Hours} hora{(ts.Hours > 1 ? "s" : "")}");
            if (ts.Minutes > 0)
                partes.Add($"{ts.Minutes} minuto{(ts.Minutes > 1 ? "s" : "")}");
            if (ts.Seconds > 0)
                partes.Add($"{ts.Seconds} segundo{(ts.Seconds > 1 ? "s" : "")}");

            if (partes.Count == 0)
                return "0 minutos";

            return string.Join(" ", partes);
        }

        private void comboModoGrafica_SelectedIndexChanged(object sender, EventArgs e)
        {
            LlenarComboPeriodo();
            chart1.Visible = false;
        }

        private void comboPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxEmpleados.SelectedItem != null && comboPeriodo.SelectedIndex >= 0)
            {
                MostrarGraficaProduccionEmpleado();
            }
            else
            {
                chart1.Visible = false;
            }
        }

        private void LlenarComboPeriodo()
        {
            comboPeriodo.Items.Clear();
            if (comboModoGrafica.SelectedIndex == 0)
            {
                string[] meses = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
                comboPeriodo.Items.AddRange(meses);
            }
            else
            {
                for (int i = 1; i <= 53; i++)
                    comboPeriodo.Items.Add($"Semana {i}");
            }
            if (comboPeriodo.Items.Count > 0)
                comboPeriodo.SelectedIndex = 0;
        }

        private void MostrarGraficaProduccionEmpleado()
        {
            if (comboBoxEmpleados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                chart1.Visible = false;
                return;
            }

            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            chart1.Visible = true;

            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

            int periodo = comboPeriodo.SelectedIndex + 1;
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = "";
            string filterField = "";

            if (comboModoGrafica.SelectedIndex == 0)
            {
                sql = @"
                    SELECT 
                        YEAR(FechaHoraInicio) AS Anio,
                        MONTH(FechaHoraInicio) AS Mes,
                        SUM(CantidadProducto) AS TotalPiezas
                    FROM ProduccionDiaria
                    WHERE NumeroEmpleado = @NumeroEmpleado
                      AND FechaHoraInicio >= @Desde
                      AND (FechaHoraFin <= @Hasta OR FechaHoraFin IS NULL)
                    GROUP BY YEAR(FechaHoraInicio), MONTH(FechaHoraInicio)
                    ORDER BY Anio, Mes";
                filterField = "Mes";
            }
            else
            {
                sql = @"
                    SELECT 
                        YEAR(FechaHoraInicio) AS Anio,
                        DATEPART(WEEK, FechaHoraInicio) AS Semana,
                        SUM(CantidadProducto) AS TotalPiezas
                    FROM ProduccionDiaria
                    WHERE NumeroEmpleado = @NumeroEmpleado
                      AND FechaHoraInicio >= @Desde
                      AND (FechaHoraFin <= @Hasta OR FechaHoraFin IS NULL)
                    GROUP BY YEAR(FechaHoraInicio), DATEPART(WEEK, FechaHoraInicio)
                    ORDER BY Anio, Semana";
                filterField = "Semana";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    string filterExpression = $"{filterField} = {periodo}";
                    DataRow[] rowsFiltradas = dt.Select(filterExpression);

                    chart1.Series.Clear();
                    var serie = chart1.Series.Add("Piezas producidas");
                    serie.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                    if (comboModoGrafica.SelectedIndex == 0)
                    {
                        foreach (DataRow row in rowsFiltradas)
                        {
                            string etiqueta = $"{NombreMes((int)row["Mes"])} {row["Anio"]}";
                            serie.Points.AddXY(etiqueta, row["TotalPiezas"]);
                        }
                    }
                    else
                    {
                        foreach (DataRow row in rowsFiltradas)
                        {
                            string etiqueta = $"Semana {row["Semana"]} {row["Anio"]}";
                            serie.Points.AddXY(etiqueta, row["TotalPiezas"]);
                        }
                    }

                    if (serie.Points.Count == 0)
                    {
                        MessageBox.Show("No hay datos para el periodo seleccionado.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta de gráfica: " + ex.Message);
                }
            }
        }

        private string NombreMes(int mes)
        {
            string[] meses = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
            if (mes >= 1 && mes <= 12) return meses[mes - 1];
            return $"Mes {mes}";
        }

        private void CargarEmpleados()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = "SELECT NumeroEmpleado, Nombre, Apellidos FROM Empleados ORDER BY NumeroEmpleado ASC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string display = $"{reader["NumeroEmpleado"]} - {reader["Nombre"]} {reader["Apellidos"]}";
                            comboBoxEmpleados.Items.Add(new ComboboxItem(display, reader["NumeroEmpleado"].ToString()));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cargando empleados: " + ex.Message);
                }
            }
        }

        private void InitLoteAutocomplete()
        {
            comboBoxLotes.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxLotes.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void comboBoxLotes_TextUpdate(object sender, EventArgs e)
        {
            string search = comboBoxLotes.Text.Trim();

            if (search.Length < 2)
                return;

            List<Tuple<string, string>> lotes = BuscarLotesEnBD(search);

            sugerenciasLotes.Clear();
            foreach (var lote in lotes)
                sugerenciasLotes[lote.Item1] = lote.Item2;

            var autoComplete = new AutoCompleteStringCollection();
            autoComplete.AddRange(lotes.ConvertAll(l => l.Item1).ToArray());
            comboBoxLotes.AutoCompleteCustomSource = autoComplete;

            if (comboBoxLotes.DroppedDown)
                comboBoxLotes.DroppedDown = false;

            comboBoxLotes.Items.Clear();
            comboBoxLotes.Items.AddRange(lotes.ConvertAll(l => l.Item1).ToArray());

            comboBoxLotes.BeginInvoke(new Action(() =>
            {
                comboBoxLotes.DroppedDown = true;
                comboBoxLotes.SelectionStart = comboBoxLotes.Text.Length;
                comboBoxLotes.SelectionLength = 0;
            }));
        }

        private List<Tuple<string, string>> BuscarLotesEnBD(string filtro)
        {
            var lista = new List<Tuple<string, string>>();
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"SELECT TOP 20 NumeroLote, IdentificacionLote FROM Productos
                           WHERE NumeroLote LIKE @filtro OR IdentificacionLote LIKE @filtro
                           ORDER BY NumeroLote";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string display = $"{reader["NumeroLote"]} - {reader["IdentificacionLote"]}";
                            string numeroLote = reader["NumeroLote"].ToString();
                            lista.Add(Tuple.Create(display, numeroLote));
                        }
                    }
                }
                catch { }
            }
            return lista;
        }

        private void btnConsultarEmpleado_Click(object sender, EventArgs e)
        {
            chart1.Visible = false;

            if (comboBoxEmpleados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }
            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
                SELECT 
                    pd.*,
                    (SELECT TOP 1 p.IdentificacionLote FROM Productos p WHERE p.NumeroLote = pd.NumeroLote) AS IdentificacionLote
                FROM ProduccionDiaria pd
                WHERE pd.NumeroEmpleado = @NumeroEmpleado
                  AND pd.FechaHoraInicio >= @Desde
                  AND (pd.FechaHoraFin <= @Hasta OR pd.FechaHoraFin IS NULL)
                ORDER BY pd.FechaHoraInicio
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    if (!dt.Columns.Contains("MinutosEmpleados"))
                        dt.Columns.Add("MinutosEmpleados", typeof(int));
                    if (!dt.Columns.Contains("TiempoReal"))
                        dt.Columns.Add("TiempoReal", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime inicio = !row.IsNull("FechaHoraInicio") ? Convert.ToDateTime(row["FechaHoraInicio"]) : DateTime.MinValue;
                        DateTime fin = !row.IsNull("FechaHoraFin") ? Convert.ToDateTime(row["FechaHoraFin"]) : DateTime.Now;
                        int minutos = (inicio != DateTime.MinValue) ? CalcularMinutosLaborables(inicio, fin, festivos) : 0;
                        row["MinutosEmpleados"] = minutos;
                        row["TiempoReal"] = FormatearTiempoDesdeMinutos(minutos);
                    }
                    dataGridView1.Visible = true;
                    dataGridView2.Visible = false;

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnConsultarLote_Click(object sender, EventArgs e)
        {
            chart1.Visible = false;

            string displayLote = comboBoxLotes.Text;
            if (string.IsNullOrEmpty(displayLote) || !sugerenciasLotes.ContainsKey(displayLote))
            {
                MessageBox.Show("Selecciona un lote válido usando el buscador predictivo.");
                return;
            }
            string numeroLote = sugerenciasLotes[displayLote];

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;

            string sql1 = @"
        SELECT 
            pd.*,
            e.Nombre + ' ' + e.Apellidos AS Trabajador,
            p.Familia
        FROM ProduccionDiaria pd
        INNER JOIN Empleados e ON pd.NumeroEmpleado = e.NumeroEmpleado
        INNER JOIN Productos p ON pd.NumeroLote = p.NumeroLote
        WHERE pd.NumeroLote = @NumeroLote
        ORDER BY pd.FechaHoraInicio
    ";

            string sql2 = @"
        SELECT 
            *
        FROM Productos
        WHERE NumeroLote = @NumeroLote
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd1 = new SqlCommand(sql1, conn))
            using (SqlCommand cmd2 = new SqlCommand(sql2, conn))
            {
                cmd1.Parameters.AddWithValue("@NumeroLote", numeroLote);
                cmd2.Parameters.AddWithValue("@NumeroLote", numeroLote);

                try
                {
                    conn.Open();

                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd1.ExecuteReader())
                        dt.Load(reader);

                    if (!dt.Columns.Contains("MinutosEmpleados"))
                        dt.Columns.Add("MinutosEmpleados", typeof(int));
                    if (!dt.Columns.Contains("TiempoReal"))
                        dt.Columns.Add("TiempoReal", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime inicio = !row.IsNull("FechaHoraInicio") ? Convert.ToDateTime(row["FechaHoraInicio"]) : DateTime.MinValue;
                        DateTime fin = !row.IsNull("FechaHoraFin") ? Convert.ToDateTime(row["FechaHoraFin"]) : DateTime.Now;
                        int minutos = (inicio != DateTime.MinValue) ? CalcularMinutosLaborables(inicio, fin, festivos) : 0;
                        row["MinutosEmpleados"] = minutos;
                        row["TiempoReal"] = FormatearTiempoDesdeMinutos(minutos);
                    }

                    DataTable dtInfo = new DataTable();
                    using (SqlDataReader reader2 = cmd2.ExecuteReader())
                        dtInfo.Load(reader2);

                    dataGridView1.Visible = true;
                    dataGridView2.Visible = false;

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    if (dtInfo.Rows.Count > 0)
                    {
                        var row = dtInfo.Rows[0];
                        MessageBox.Show(
                            $"Lote: {row["NumeroLote"]}\n" +
                            $"Identificación: {row["IdentificacionLote"]}\n" +
                            $"Inicio elaboración: {row["FechaHoraInicioElaboracion"]}\n" +
                            $"Fin elaboración: {row["FechaHoraFinElaboracion"]}\n" +
                            $"Unidades por lote: {row["UnidadesPorLote"]}"
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta de lote: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSeguimientoEmpleado_Click(object sender, EventArgs e)
        {
            chart1.Visible = false;

            if (comboBoxEmpleados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }
            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
                SELECT *
                FROM ProduccionDiaria
                WHERE NumeroEmpleado = @NumeroEmpleado
                  AND FechaHoraInicio >= @Desde
                  AND (FechaHoraFin <= @Hasta OR FechaHoraFin IS NULL)
                ORDER BY FechaHoraInicio
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    if (!dt.Columns.Contains("MinutosLaborados"))
                        dt.Columns.Add("MinutosLaborados", typeof(int));
                    if (!dt.Columns.Contains("TiempoReal"))
                        dt.Columns.Add("TiempoReal", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime inicio = !row.IsNull("FechaHoraInicio") ? Convert.ToDateTime(row["FechaHoraInicio"]) : DateTime.MinValue;
                        DateTime fin = !row.IsNull("FechaHoraFin") ? Convert.ToDateTime(row["FechaHoraFin"]) : DateTime.Now;
                        int minutos = (inicio != DateTime.MinValue) ? CalcularMinutosLaborables(inicio, fin, festivos) : 0;
                        row["MinutosLaborados"] = minutos;
                        row["TiempoReal"] = FormatearTiempoDesdeMinutos(minutos);
                    }

                    dataGridView1.Visible = false;
                    dataGridView2.Visible = true;

                    dataGridView2.DataSource = dt;
                    dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta de seguimiento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBorrarTarea_Click(object sender, EventArgs e)
        {
            var borrarForm = new BorrarTareaForm();
            borrarForm.ShowDialog();
        }

        private void btnProduccion_Click(object sender, EventArgs e)
        {
            if (comboBoxEmpleados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un empleado.");
                return;
            }
            string numeroEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Value;
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
        SELECT 
            pd.*,
            (SELECT TOP 1 p.IdentificacionLote FROM Productos p WHERE p.NumeroLote = pd.NumeroLote) AS IdentificacionLote
        FROM ProduccionDiaria pd
        WHERE pd.NumeroEmpleado = @NumeroEmpleado
          AND pd.FechaHoraInicio >= @Desde
          AND (pd.FechaHoraFin <= @Hasta OR pd.FechaHoraFin IS NULL)
        ORDER BY pd.FechaHoraInicio
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NumeroEmpleado", numeroEmpleado);
                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    if (!dt.Columns.Contains("TiempoReal"))
                        dt.Columns.Add("TiempoReal", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime inicio = !row.IsNull("FechaHoraInicio") ? Convert.ToDateTime(row["FechaHoraInicio"]) : DateTime.MinValue;
                        DateTime fin = !row.IsNull("FechaHoraFin") ? Convert.ToDateTime(row["FechaHoraFin"]) : DateTime.Now;
                        int minutos = (inicio != DateTime.MinValue) ? CalcularMinutosLaborables(inicio, fin, festivos) : 0;
                        row["TiempoReal"] = FormatearTiempoDesdeMinutos(minutos);
                    }

                    string nombreEmpleado = ((ComboboxItem)comboBoxEmpleados.SelectedItem).Text;
                    var frmDetalle = new EmpleadoDetalleForm(dt, desde, hasta, nombreEmpleado);
                    frmDetalle.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnListadoDiario_Click(object sender, EventArgs e)
        {
            // Selecciona el día (solo la parte de la fecha, sin la hora)
            DateTime diaSeleccionado = dtpDesde.Value.Date;

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
        SELECT 
            e.NumeroEmpleado,
            e.Nombre + ' ' + e.Apellidos AS NombreCompleto,
            SUM(pd.CantidadProducto) AS TotalProducto
        FROM ProduccionDiaria pd
        INNER JOIN Empleados e ON pd.NumeroEmpleado = e.NumeroEmpleado
        WHERE CONVERT(date, pd.FechaHoraInicio) = @DiaSeleccionado
        GROUP BY e.NumeroEmpleado, e.Nombre, e.Apellidos
        ORDER BY e.NumeroEmpleado
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@DiaSeleccionado", diaSeleccionado);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    dataGridView1.Visible = true;
                    dataGridView2.Visible = false;
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    // Aquí calculas la suma total de la columna "TotalProducto"
                    decimal sumaTotal = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["TotalProducto"] != DBNull.Value)
                            sumaTotal += Convert.ToDecimal(row["TotalProducto"]);
                    }

                    // Mostrar SIEMPRE el mensaje con la suma total
                    MessageBox.Show(
                        $"La producción total de todos los empleados el día {diaSeleccionado:dd/MM/yyyy} es: {sumaTotal} unidades.",
                        "Producción Total", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No hay datos de empleados para ese día.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al consultar listado diario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

 
        private void btnProduccionTotal_Click(object sender, EventArgs e)
        {
            DateTime inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime hoy = DateTime.Now.Date;

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string sql = @"
        SELECT 
            e.NumeroEmpleado,
            e.Nombre + ' ' + e.Apellidos AS NombreCompleto,
            SUM(pd.CantidadProducto) AS TotalProducto
        FROM ProduccionDiaria pd
        INNER JOIN Empleados e ON pd.NumeroEmpleado = e.NumeroEmpleado
        WHERE pd.FechaHoraInicio >= @Desde
          AND pd.FechaHoraInicio <= @Hasta
          AND pd.FechaHoraFin IS NOT NULL
        GROUP BY e.NumeroEmpleado, e.Nombre, e.Apellidos
        ORDER BY e.NumeroEmpleado
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Desde", inicioMes);
                cmd.Parameters.AddWithValue("@Hasta", hoy);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);

                    // En vez de mostrarlo en el DataGridView, abre el nuevo formulario general
                    var frm = new ProduccionGeneralForm(dt, inicioMes, hoy);
                    frm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al consultar la producción mensual: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public class ComboboxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public ComboboxItem(string text, string value)
        {
            Text = text;
            Value = value;
        }
        public override string ToString()
        {
            return Text;
        }
    }
}