using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace lab3
{
    public partial class Form1 : Form
    {
        private DataTable table;
        private BindingSource bindingSource1 = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            InitializeDataTable();
            dataGridView1.DataSource = bindingSource1;
            bindingSource1.DataSource = table;
        }

        private void btnSaveJson_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
            {
                saveFileDialog1.Filter = "Pliki JSON (*.json)|*.json|Wszystkie pliki (*.*)|*.*";
                saveFileDialog1.Title = "Wybierz lokalizację zapisu pliku JSON";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(saveFileDialog1.FileName))
                {
                    ExportToJson(saveFileDialog1.FileName);
                }
            }
        }

        private void ExportToJson(string filePath)
        {
            if (table == null)
            {
                MessageBox.Show("Brak danych do zapisania.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var list = new List<Osoba>();
            foreach (DataRow r in table.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;
                var osoba = new Osoba();
                if (r.Table.Columns.Contains("ID") && r["ID"] != DBNull.Value)
                {
                    int idVal;
                    if (int.TryParse(r["ID"].ToString(), out idVal)) osoba.ID = idVal;
                }
                if (r.Table.Columns.Contains("Imie")) osoba.Imie = r["Imie"]?.ToString();
                if (r.Table.Columns.Contains("Nazwisko")) osoba.Nazwisko = r["Nazwisko"]?.ToString();
                if (r.Table.Columns.Contains("Wiek") && r["Wiek"] != DBNull.Value)
                {
                    int w;
                    if (int.TryParse(r["Wiek"].ToString(), out w)) osoba.Wiek = w;
                }
                if (r.Table.Columns.Contains("Stanowisko")) osoba.Stanowisko = r["Stanowisko"]?.ToString();
                list.Add(osoba);
            }

            try
            {
                // Manual JSON serialization to avoid extra dependencies
                StringBuilder sb = new StringBuilder();
                sb.Append("[");
                for (int i = 0; i < list.Count; i++)
                {
                    var o = list[i];
                    sb.Append("{");
                    sb.AppendFormat("\"ID\":{0},", o.ID);
                    sb.AppendFormat("\"Imie\":\"{0}\",", EscapeJson(o.Imie));
                    sb.AppendFormat("\"Nazwisko\":\"{0}\",", EscapeJson(o.Nazwisko));
                    sb.AppendFormat("\"Wiek\":{0},", o.Wiek);
                    sb.AppendFormat("\"Stanowisko\":\"{0}\"", EscapeJson(o.Stanowisko));
                    sb.Append("}");
                    if (i < list.Count - 1) sb.Append(",");
                }
                sb.Append("]");
                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas zapisu pliku JSON: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeDataTable()
        {
            table = new DataTable();
            var idCol = new DataColumn("ID", typeof(int));
            idCol.AutoIncrement = true;
            idCol.AutoIncrementSeed = 1;
            idCol.AutoIncrementStep = 1;
            table.Columns.Add(idCol);
            table.Columns.Add("Imie", typeof(string));
            table.Columns.Add("Nazwisko", typeof(string));
            table.Columns.Add("Wiek", typeof(int));
            table.Columns.Add("Stanowisko", typeof(string));

            // No initial rows - DataGridView should be empty on startup
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddEmployeeForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    table.Rows.Add(null, form.Imie, form.Nazwisko, form.Wiek, form.Stanowisko);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dataGridView1.Rows.Remove(row);
                    }
                }
            }
            else
            {
                MessageBox.Show("Wybierz wiersz do usunięcia.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSaveCsv_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
            {
                saveFileDialog1.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
                saveFileDialog1.Title = "Wybierz lokalizację zapisu pliku CSV";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(saveFileDialog1.FileName))
                {
                    ExportToCSV(dataGridView1, saveFileDialog1.FileName);
                }
            }
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog1 = new OpenFileDialog())
            {
                openFileDialog1.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
                openFileDialog1.Title = "Wybierz plik CSV do wczytania";
                if (openFileDialog1.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(openFileDialog1.FileName))
                {
                    LoadCSVToDataGridView(openFileDialog1.FileName);
                }
            }
        }

        private string EscapeCsv(string field)
        {
            if (field == null) return "";
            bool mustQuote = field.Contains(",") || field.Contains("\"") || field.Contains("\r") || field.Contains("\n");
            string escaped = field.Replace("\"", "\"\"");
            return mustQuote ? "\"" + escaped + "\"" : escaped;
        }

        private string EscapeJson(string s)
        {
            if (s == null) return string.Empty;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n");
        }

        private void ExportToCSV(DataGridView dataGridView, string filePath)
        {
            var sb = new StringBuilder();
            // header
            var headers = dataGridView.Columns.Cast<DataGridViewColumn>().Select(c => EscapeCsv(c.HeaderText));
            sb.AppendLine(string.Join(",", headers));
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (!row.IsNewRow)
                {
                    var fields = row.Cells.Cast<DataGridViewCell>().Select(c => EscapeCsv(Convert.ToString(c.Value)));
                    sb.AppendLine(string.Join(",", fields));
                }
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private void LoadCSVToDataGridView(string filePath)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Plik CSV nie istnieje.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0) return;

            var newTable = new DataTable();
            var headers = ParseCsvLine(lines[0]);
            int idColIndex = -1;

            // Create columns; for ID use int type so we can auto-increment later
            for (int i = 0; i < headers.Length; i++)
            {
                var h = headers[i];
                if (string.Equals(h, "ID", StringComparison.OrdinalIgnoreCase))
                {
                    // Start with AutoIncrement = false so we can preserve IDs from file
                    var idCol = new DataColumn("ID", typeof(int));
                    idCol.AutoIncrement = false;
                    newTable.Columns.Add(idCol);
                    idColIndex = i;
                }
                else
                {
                    newTable.Columns.Add(h, typeof(string));
                }
            }

            // Add rows, converting ID values to int when present
            for (int i = 1; i < lines.Length; i++)
            {
                var fields = ParseCsvLine(lines[i]);
                var rowVals = new object[newTable.Columns.Count];
                for (int c = 0; c < newTable.Columns.Count; c++)
                {
                    if (c < fields.Length)
                    {
                        if (c == idColIndex)
                        {
                            int parsed;
                            if (int.TryParse(fields[c], out parsed)) rowVals[c] = parsed;
                            else rowVals[c] = DBNull.Value;
                        }
                        else
                        {
                            rowVals[c] = fields[c];
                        }
                    }
                    else
                    {
                        rowVals[c] = string.Empty;
                    }
                }
                newTable.Rows.Add(rowVals);
            }

            // If ID column exists, enable auto-increment for future rows and set seed to max+1
            if (idColIndex >= 0)
            {
                var idColumn = newTable.Columns[idColIndex];
                int maxId = 0;
                foreach (DataRow r in newTable.Rows)
                {
                    if (r[idColumn] != DBNull.Value)
                    {
                        int val;
                        if (int.TryParse(r[idColumn].ToString(), out val))
                        {
                            if (val > maxId) maxId = val;
                        }
                    }
                }
                idColumn.AutoIncrement = true;
                idColumn.AutoIncrementSeed = maxId + 1;
                idColumn.AutoIncrementStep = 1;
            }

            table = newTable;
            bindingSource1.DataSource = table;
            dataGridView1.DataSource = bindingSource1;
        }

        private string[] ParseCsvLine(string line)
        {
            if (line == null) return new string[0];
            var fields = new List<string>();
            var cur = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        // If next is also quote, it's an escaped quote
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            cur.Append('"');
                            i++; // skip next
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        cur.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        fields.Add(cur.ToString());
                        cur.Clear();
                    }
                    else
                    {
                        cur.Append(c);
                    }
                }
            }
            fields.Add(cur.ToString());
            return fields.ToArray();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

}
