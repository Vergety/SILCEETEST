using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace SILCEE
{
    public partial class LoteForm : Form
    {
        private SqlConnection connection;
        private string currentNumeroLote;
        private DateTime? currentFechaFin;

        public LoteForm()
        {
            InitializeComponent();
            this.Load += LoteForm_Load;
            listViewLotes.ItemSelectionChanged += ListViewLotes_ItemSelectionChanged;
            this.FormClosed += LoteForm_FormClosed;

            // AJUSTA SOLO EL BOTÓN DEL DISEÑADOR (NO LO DECLARES DE NUEVO)
            btnBorrarLote.Text = "Borrar Lote";
            btnBorrarLote.Height = 30;
            btnBorrarLote.Width = 140;
            btnBorrarLote.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnBorrarLote.BackColor = Color.MistyRose;
            btnBorrarLote.Top = 170; // Ajusta según tus controles
            btnBorrarLote.Left = 20;
            btnBorrarLote.BringToFront();

            // PERSONALIZACIÓN VISUAL DEL LISTVIEW
            listViewLotes.View = View.Details;
            listViewLotes.FullRowSelect = true;
            listViewLotes.GridLines = true;
            listViewLotes.BorderStyle = BorderStyle.None;
            listViewLotes.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            listViewLotes.BackColor = Color.White;
            listViewLotes.ForeColor = Color.DarkBlue;
            listViewLotes.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewLotes.HideSelection = false;
            listViewLotes.OwnerDraw = true;

            // Ajusta el ListView para dejar espacio arriba para el botón
            listViewLotes.Top = btnBorrarLote.Bottom + 10;
            listViewLotes.Left = 0;
            listViewLotes.Width = this.ClientSize.Width;
            listViewLotes.Height = this.ClientSize.Height - listViewLotes.Top - 10;
            listViewLotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            // EVENTO PARA ALTERNANCIA DE COLOR EN FILAS (CORRECTO)
            listViewLotes.DrawItem += (s, e) =>
            {
                bool selected = (e.State & ListViewItemStates.Selected) == ListViewItemStates.Selected;
                Color backColor = selected ? Color.SkyBlue : (e.ItemIndex % 2 == 0 ? Color.White : Color.FromArgb(240, 240, 240));
                e.Graphics.FillRectangle(new SolidBrush(backColor), e.Bounds);
            };

            listViewLotes.DrawSubItem += (s, e) =>
            {
                bool selected = e.Item.Selected;
                Color foreColor = selected ? Color.DarkBlue : listViewLotes.ForeColor;
                TextRenderer.DrawText(
                    e.Graphics,
                    e.SubItem.Text,
                    listViewLotes.Font,
                    e.Bounds,
                    foreColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                );
            };

            listViewLotes.DrawColumnHeader += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(Color.DarkBlue), e.Bounds);
                TextRenderer.DrawText(
                    e.Graphics,
                    e.Header.Text,
                    new Font("Segoe UI", 9, FontStyle.Bold),
                    e.Bounds,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            };

            // ASOCIA EL EVENTO CLICK AQUÍ SI NO LO HICISTE EN EL DISEÑADOR
            btnBorrarLote.Click += btnBorrarLote_Click;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void LoteForm_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy HH:mm";
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "dd/MM/yyyy HH:mm";

            string connectionString = ConfigurationManager.ConnectionStrings["ControlProduccionDB"].ConnectionString;
            connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (listViewLotes.Columns.Count == 0)
            {
                listViewLotes.Columns.Add("Número de Lote", 120, HorizontalAlignment.Center);
                listViewLotes.Columns.Add("Identificación Lote", 140, HorizontalAlignment.Center);
                listViewLotes.Columns.Add("Familia", 100, HorizontalAlignment.Center);
                listViewLotes.Columns.Add("Unidades por Lote", 120, HorizontalAlignment.Center);
                listViewLotes.Columns.Add("Fecha de Inicio", 140, HorizontalAlignment.Center);
                listViewLotes.Columns.Add("Fecha de Fin", 140, HorizontalAlignment.Center);
            }
        }

        private void CargarDatos()
        {
            if (connection.State == ConnectionState.Open)
            {
                string query = "SELECT NumeroLote, IdentificacionLote, Familia, UnidadesPorLote, FechaHoraInicioElaboracion, FechaHoraFinElaboracion FROM Productos";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            listViewLotes.Items.Clear();
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["NumeroLote"].ToString());
                                item.SubItems.Add(reader["IdentificacionLote"].ToString());
                                item.SubItems.Add(reader["Familia"].ToString());
                                item.SubItems.Add(reader["UnidadesPorLote"].ToString());
                                item.SubItems.Add(reader["FechaHoraInicioElaboracion"] != DBNull.Value ?
                                    Convert.ToDateTime(reader["FechaHoraInicioElaboracion"]).ToString("g") : "N/A");
                                item.SubItems.Add(reader["FechaHoraFinElaboracion"] != DBNull.Value ?
                                    Convert.ToDateTime(reader["FechaHoraFinElaboracion"]).ToString("g") : "N/A");
                                listViewLotes.Items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("La conexión con la base de datos no está abierta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListViewLotes_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.IsSelected)
            {
                textBox1.Text = e.Item.SubItems[0].Text;
                textBox2.Text = e.Item.SubItems[1].Text;
                textBox3.Text = e.Item.SubItems[2].Text;
                textBox4.Text = e.Item.SubItems[3].Text;

                DateTime inicio;
                DateTime fin;
                if (DateTime.TryParse(e.Item.SubItems[4].Text, out inicio))
                    dateTimePicker1.Value = inicio;
                else
                    dateTimePicker1.Value = DateTime.Now;

                if (DateTime.TryParse(e.Item.SubItems[5].Text, out fin))
                {
                    dateTimePicker2.Value = fin;
                    currentFechaFin = fin;
                }
                else
                {
                    dateTimePicker2.Value = DateTime.Now;
                    currentFechaFin = null;
                }
                currentNumeroLote = e.Item.SubItems[0].Text;
            }
            else
            {
                LimpiarTextBoxes();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (connection.State == ConnectionState.Open)
            {
                string numeroLote = textBox1.Text.Trim();
                string identificacionLote = textBox2.Text.Trim();
                string familia = textBox3.Text.Trim();
                int unidadesPorLote;
                if (!int.TryParse(textBox4.Text.Trim(), out unidadesPorLote))
                {
                    MessageBox.Show("Por favor, ingrese una cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(currentNumeroLote))
                {
                    string insertQuery = @"
                        INSERT INTO Productos (NumeroLote, IdentificacionLote, Familia, UnidadesPorLote, FechaHoraInicioElaboracion, FechaHoraFinElaboracion)
                        VALUES (@NumeroLote, @IdentificacionLote, @Familia, @UnidadesPorLote, NULL, NULL)";
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@NumeroLote", numeroLote);
                        command.Parameters.AddWithValue("@IdentificacionLote", identificacionLote);
                        command.Parameters.AddWithValue("@Familia", familia);
                        command.Parameters.AddWithValue("@UnidadesPorLote", unidadesPorLote);
                        try
                        {
                            command.ExecuteNonQuery();
                            MessageBox.Show("Lote guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarDatos();
                            LimpiarTextBoxes();
                            currentNumeroLote = null;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al guardar el lote: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    string updateQuery = @"
                        UPDATE Productos 
                        SET IdentificacionLote = @IdentificacionLote, 
                            Familia = @Familia, 
                            UnidadesPorLote = @UnidadesPorLote ";
                    if (checkBoxInicio.Checked)
                        updateQuery += ", FechaHoraInicioElaboracion = @FechaHoraInicio ";
                    else
                        updateQuery += ", FechaHoraInicioElaboracion = NULL ";
                    if (checkBoxFin.Checked)
                        updateQuery += ", FechaHoraFinElaboracion = @FechaHoraFin ";
                    else
                        updateQuery += ", FechaHoraFinElaboracion = NULL ";
                    updateQuery += "WHERE NumeroLote = @NumeroLote";
                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@NumeroLote", currentNumeroLote);
                        command.Parameters.AddWithValue("@IdentificacionLote", identificacionLote);
                        command.Parameters.AddWithValue("@Familia", familia);
                        command.Parameters.AddWithValue("@UnidadesPorLote", unidadesPorLote);
                        if (checkBoxInicio.Checked)
                            command.Parameters.AddWithValue("@FechaHoraInicio", dateTimePicker1.Value);
                        if (checkBoxFin.Checked)
                            command.Parameters.AddWithValue("@FechaHoraFin", dateTimePicker2.Value);
                        try
                        {
                            command.ExecuteNonQuery();
                            MessageBox.Show("Lote actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarDatos();
                            LimpiarTextBoxes();
                            currentNumeroLote = null;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al actualizar el lote: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("La conexión con la base de datos no está abierta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarTextBoxes()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            currentNumeroLote = null;
            currentFechaFin = null;
        }

        private void LoteForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (connection != null && connection.State == ConnectionState.Open)
                connection.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (connection.State == ConnectionState.Open)
            {
                string query = @"
                    SELECT NumeroLote, IdentificacionLote, Familia, UnidadesPorLote, FechaHoraInicioElaboracion, FechaHoraFinElaboracion 
                    FROM Productos 
                    WHERE FechaHoraInicioElaboracion IS NOT NULL AND FechaHoraFinElaboracion IS NULL";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            listViewLotes.Items.Clear();
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["NumeroLote"].ToString());
                                item.SubItems.Add(reader["IdentificacionLote"].ToString());
                                item.SubItems.Add(reader["Familia"].ToString());
                                item.SubItems.Add(reader["UnidadesPorLote"].ToString());
                                item.SubItems.Add(reader["FechaHoraInicioElaboracion"] != DBNull.Value ? Convert.ToDateTime(reader["FechaHoraInicioElaboracion"]).ToString("g") : "N/A");
                                item.SubItems.Add(reader["FechaHoraFinElaboracion"] != DBNull.Value ? Convert.ToDateTime(reader["FechaHoraFinElaboracion"]).ToString("g") : "N/A");
                                listViewLotes.Items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al cargar los lotes en proceso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("La conexión con la base de datos no está abierta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrarLote_Click(object sender, EventArgs e)
        {
            if (listViewLotes.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona un lote para borrar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("¿Estás seguro de que deseas borrar el lote seleccionado?", "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult != DialogResult.Yes)
                return;

            string numeroLote = listViewLotes.SelectedItems[0].SubItems[0].Text;
            if (connection.State == ConnectionState.Open)
            {
                string deleteQuery = "DELETE FROM Productos WHERE NumeroLote = @NumeroLote";
                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@NumeroLote", numeroLote);
                    try
                    {
                        int rows = command.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Lote borrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarDatos();
                            LimpiarTextBoxes();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el lote para borrar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al borrar el lote: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("La conexión con la base de datos no está abierta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}