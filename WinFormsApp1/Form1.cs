using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using Microsoft.Data.Sqlite;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly string _connectionString;

        public Form1()
        {
            InitializeComponent();

            var dbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\", "film.db"));
            _connectionString = $"Data Source={dbPath}";

            LoadData();
        }

        private void ExecuteCommand(string sql, Action<SqliteCommand> configureParams = null)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand(sql, connection);
            configureParams?.Invoke(command);
            command.ExecuteNonQuery();
        }
        private void LoadData(string title = "", string author = "", string year = "")
        {
            var sql = "SELECT Id, Title, Author, Year FROM Films WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(title)) sql += " AND LOWER(Title) LIKE @t";
            if (!string.IsNullOrWhiteSpace(author)) sql += " AND LOWER(Author) LIKE @a";
            if (!string.IsNullOrWhiteSpace(year) && int.TryParse(year, out var y)) sql += " AND Year = @y";

            using var con = new SqliteConnection(_connectionString);
            using var cmd = new SqliteCommand(sql, con);

            if (!string.IsNullOrWhiteSpace(title)) cmd.Parameters.AddWithValue("@t", $"%{title.Trim()}%");
            if (!string.IsNullOrWhiteSpace(author)) cmd.Parameters.AddWithValue("@a", $"%{author.Trim()}%");
            if (!string.IsNullOrWhiteSpace(year) && int.TryParse(year, out y)) cmd.Parameters.AddWithValue("@y", y);

            con.Open();

            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            dgvFilms.DataSource = dt;    
        }
      

        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
        }

        private int? GetSelectedId() =>
            dgvFilms.CurrentRow?.Cells["Id"]?.Value is int id ? id : null;

        private bool TryParseYear(out int year) =>
            int.TryParse(txtYear.Text.Trim(), out year);


        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadData(txtTitle.Text, txtAuthor.Text, txtYear.Text);
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Заполните Название и Автора!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ExecuteCommand(
                "INSERT INTO Films (Title, Author, Year) VALUES (@title, @author, @year)",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text.Trim());
                    cmd.Parameters.AddWithValue("@year", TryParseYear(out var y) ? y : 0);
                });

            LoadData();
            ClearFields();
            MessageBox.Show("Фильм успешно добавлен!", "Успех");
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id is null)
            {
                MessageBox.Show("Выберите фильм для редактирования!", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Заполните название, автора и год!", "Ошибка");
                return;
            }

            ExecuteCommand(
                "UPDATE Films SET Title=@title, Author=@author, Year=@year WHERE Id=@id",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text.Trim());
                    cmd.Parameters.AddWithValue("@year", TryParseYear(out var y) ? y : 0);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                });

            LoadData();
            ClearFields();
            MessageBox.Show("Фильм успешно обновлён!", "Успех");
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id is null)
            {
                MessageBox.Show("Выберите фильм для удаления!", "Ошибка");
                return;
            }

            if (MessageBox.Show("Удалить выбранный фильм?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ExecuteCommand("DELETE FROM Films WHERE Id = @id",
                    cmd => cmd.Parameters.AddWithValue("@id", id.Value));

                LoadData();
                ClearFields();
            }
        }

        private void dgvFilms_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFilms.CurrentRow is null) return;

            txtTitle.Text = dgvFilms.CurrentRow.Cells["Title"]?.Value?.ToString() ?? "";
            txtAuthor.Text = dgvFilms.CurrentRow.Cells["Author"]?.Value?.ToString() ?? "";
            txtYear.Text = dgvFilms.CurrentRow.Cells["Year"]?.Value?.ToString() ?? "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadData(); 
        }
    }
}