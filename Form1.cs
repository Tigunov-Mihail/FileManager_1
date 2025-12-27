using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string lastLoadedPath = "";

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Файловый менеджер";
            this.Size = new Size(800, 600);
        }

        private void InitializeDataGridView()
        {
            // Настройка таблицы
            dataGridViewFiles.AutoGenerateColumns = false;
            dataGridViewFiles.AllowUserToAddRows = false;
            dataGridViewFiles.RowHeadersVisible = false;
            dataGridViewFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridViewFiles.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 14);
            dataGridViewFiles.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 14);


            // Добавление колонок
            AddColumn("Имя файла", "FileName", 250);
            AddColumn("Дата изменения", "DateModified", 170);
            AddColumn("Тип", "Type", 130);
            AddColumn("Размер файла", "Size", 100);
        }

        private void AddColumn(string header, string propertyName, int width)
        {
            DataGridViewColumn column = new DataGridViewTextBoxColumn();
            column.HeaderText = header;
            column.DataPropertyName = propertyName;
            column.Width = width;
            dataGridViewFiles.Columns.Add(column);
        }

        private void LoadFiles()
        {
            try
            {
                string path = textBoxPath.Text.Trim();

                // 1. Проверка на пустую строку
                if (string.IsNullOrWhiteSpace(path))
                {
                    MessageBox.Show("Путь не может быть пустым!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Проверка на неправильный путь
                if (!Directory.Exists(path))
                {
                    MessageBox.Show("Указанный путь не существует!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Проверка на повторную загрузку того же пути
                if (path.Equals(lastLoadedPath, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Информация о файлах уже выгружена!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Очистка предыдущих данных
                dataGridViewFiles.Rows.Clear();

                // Получение всех файлов в директории
                string[] files = Directory.GetFiles(path);

                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);

                    // Добавление строки в таблицу
                    dataGridViewFiles.Rows.Add(
                        fileInfo.Name,
                        fileInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                        fileInfo.Extension.ToUpper(),
                        FormatFileSize(fileInfo.Length)
                    );
                }

                // Добавление поддиректорий
                string[] directories = Directory.GetDirectories(path);
                foreach (string dir in directories)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);

                    dataGridViewFiles.Rows.Add(
                        dirInfo.Name,
                        dirInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                        "Папка",
                        ""
                    );
                }

                // Сохраняем путь как последний успешно загруженный
                lastLoadedPath = path;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Нет доступа к указанной директории!", "Ошибка доступа",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        // Сброс последнего пути при изменении текста
        private void textBoxPath_TextChanged(object sender, EventArgs e)
        {
            lastLoadedPath = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonApply_Click_1(object sender, EventArgs e)
        {
            LoadFiles();
        }
    }
}