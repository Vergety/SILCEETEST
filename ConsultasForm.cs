using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class ConsultasForm : Form
    {
        public ConsultasForm()
        {
            InitializeComponent();

            // Inicializa el comboBox1 con los tipos de consulta
            comboBox1.Items.Add("Cantidad de producto realizado por trabajador (por periodo)");
            comboBox1.Items.Add("Lotes producidos con stock 0");
            comboBox1.Items.Add("Cantidad de artículos procesados por trabajador (total)");
            comboBox1.Items.Add("Acciones detalladas por trabajador (incluye en curso)"); // NUEVO
            comboBox1.SelectedIndex = 0;
        }

        private void Consultar_Click(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    ConsultaCantidadProductoPorTrabajador();
                    break;
                case 1:
                    ConsultaLotesProducidosStockCero();
                    break;
                case 2:
                    ConsultaCantidadArticulosPorTrabajador();
                    break;
                case 3:
                    ConsultaAccionesDetallePorTrabajador(); // NUEVO
                    break;
            }
        }

        // 1. Cantidad de producto realizado por trabajador en un periodo
        private void ConsultaCantidadProductoPorTrabajador()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string filtroEmpleado = string.IsNullOrWhiteSpace(txtNumeroEmpleado.Text) ? null : txtNumeroEmpleado.Text.Trim();

            string sql = @"
                SELECT 
                    e.NumeroEmpleado,
                    e.Nombre + ' ' + e.Apellidos AS Trabajador,
                    SUM(pd.CantidadProducto) AS TotalProducido,
                    COUNT(*) AS NroRegistros,
                    MIN(pd.FechaHoraInicio) AS PrimerRegistro,
                    MAX(pd.FechaHoraFin) AS UltimoRegistro
                FROM ProduccionDiaria pd
                INNER JOIN Empleados e ON pd.NumeroEmpleado = e.NumeroEmpleado
                WHERE 
                    pd.FechaHoraInicio >= @Desde AND pd.FechaHoraFin <= @Hasta
                    " + (filtroEmpleado != null ? " AND pd.NumeroEmpleado = @NumeroEmpleado " : "") + @"
                GROUP BY e.NumeroEmpleado, e.Nombre, e.Apellidos
                ORDER BY TotalProducido DESC
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Puedes agregar controles DateTimePicker para fechas o adaptar con valores por defecto
                DateTime desde = DateTime.Today.AddMonths(-1); // Por defecto busca el último mes
                DateTime hasta = DateTime.Now;
                if (Controls.ContainsKey("dtpFechaInicio")) desde = ((DateTimePicker)Controls["dtpFechaInicio"]).Value.Date;
                if (Controls.ContainsKey("dtpFechaFin")) hasta = ((DateTimePicker)Controls["dtpFechaFin"]).Value.Date.AddDays(1).AddSeconds(-1);

                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);
                if (filtroEmpleado != null)
                    cmd.Parameters.AddWithValue("@NumeroEmpleado", filtroEmpleado);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 2. Lotes producidos (todo aquel que tenga la cantidad en 0)
        private void ConsultaLotesProducidosStockCero()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string filtroLote = string.IsNullOrWhiteSpace(txtNumeroLote.Text) ? null : txtNumeroLote.Text.Trim();
            string filtroProducto = string.IsNullOrWhiteSpace(txtProducto.Text) ? null : txtProducto.Text.Trim();

            string sql = @"
                SELECT 
                    NumeroLote, IdentificacionLote, Familia, UnidadesPorLote, FechaHoraInicioElaboracion, FechaHoraFinElaboracion
                FROM Productos
                WHERE UnidadesPorLote = 0
                " + (filtroLote != null ? "AND NumeroLote = @NumeroLote " : "") +
                  (filtroProducto != null ? "AND IdentificacionLote LIKE @IdentificacionLote " : "");

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (filtroLote != null)
                    cmd.Parameters.AddWithValue("@NumeroLote", filtroLote);
                if (filtroProducto != null)
                    cmd.Parameters.AddWithValue("@IdentificacionLote", filtroProducto + "%");

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Cantidad de artículos procesados por trabajador (total)
        private void ConsultaCantidadArticulosPorTrabajador()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string filtroEmpleado = string.IsNullOrWhiteSpace(txtNumeroEmpleado.Text) ? null : txtNumeroEmpleado.Text.Trim();

            string sql = @"
                SELECT 
                    e.NumeroEmpleado,
                    e.Nombre + ' ' + e.Apellidos AS Trabajador,
                    COUNT(pd.NumeroLote) AS CantidadLotesProcesados,
                    SUM(pd.CantidadProducto) AS TotalArticulos
                FROM ProduccionDiaria pd
                INNER JOIN Empleados e ON pd.NumeroEmpleado = e.NumeroEmpleado
                " + (filtroEmpleado != null ? "WHERE pd.NumeroEmpleado = @NumeroEmpleado" : "") + @"
                GROUP BY e.NumeroEmpleado, e.Nombre, e.Apellidos
                ORDER BY TotalArticulos DESC
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (filtroEmpleado != null)
                    cmd.Parameters.AddWithValue("@NumeroEmpleado", filtroEmpleado);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 4. Acciones detalladas por trabajador (incluye en curso)
        private void ConsultaAccionesDetallePorTrabajador()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            string filtroEmpleado = string.IsNullOrWhiteSpace(txtNumeroEmpleado.Text) ? null : txtNumeroEmpleado.Text.Trim();

            string sql = @"
                SELECT 
                    e.NumeroEmpleado,
                    e.Nombre + ' ' + e.Apellidos AS Trabajador,
                    pd.FechaHoraInicio AS [Fecha Inicio],
                    pd.FechaHoraFin AS [Fecha Final],
                    pd.CantidadProducto AS [Cantidad Producida],
                    CASE 
                        WHEN pd.FechaHoraFin IS NOT NULL THEN 
                            CONVERT(varchar, DATEADD(second, DATEDIFF(second, pd.FechaHoraInicio, pd.FechaHoraFin), 0), 108)
                        ELSE 
                            '' 
                    END AS [Tiempo Real (h:m:s)]
                FROM ProduccionDiaria pd
                INNER JOIN Empleados e ON pd.NumeroEmpleado = e.NumeroEmpleado
                WHERE 
                    pd.FechaHoraInicio >= @Desde
                    AND pd.FechaHoraInicio <= @Hasta
                    " + (filtroEmpleado != null ? " AND pd.NumeroEmpleado = @NumeroEmpleado " : "") + @"
                ORDER BY pd.FechaHoraInicio DESC
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Usa DateTimePickers si existen
                DateTime desde = DateTime.Today.AddMonths(-1);
                DateTime hasta = DateTime.Now;
                if (Controls.ContainsKey("dtpFechaInicio")) desde = ((DateTimePicker)Controls["dtpFechaInicio"]).Value.Date;
                if (Controls.ContainsKey("dtpFechaFin")) hasta = ((DateTimePicker)Controls["dtpFechaFin"]).Value.Date.AddDays(1).AddSeconds(-1);

                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);
                if (filtroEmpleado != null)
                    cmd.Parameters.AddWithValue("@NumeroEmpleado", filtroEmpleado);

                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Limpiar_Click(object sender, EventArgs e)
        {
            // Limpiar TextBox
            txtNumeroEmpleado.Text = "";
            txtNumeroLote.Text = "";
            txtProducto.Text = "";

            // Limpiar DateTimePicker si existen
            if (Controls.ContainsKey("dtpFechaInicio"))
                ((DateTimePicker)Controls["dtpFechaInicio"]).Value = DateTime.Today.AddMonths(-1);
            if (Controls.ContainsKey("dtpFechaFin"))
                ((DateTimePicker)Controls["dtpFechaFin"]).Value = DateTime.Today;

            // Limpiar DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
        }
    }
}