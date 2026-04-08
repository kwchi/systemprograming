using System.Diagnostics;
using System.Drawing;

namespace Lab6_3
{
    public partial class Form1 : Form
    {
        private TextBox pathTextBox = null!;
        private Button goButton = null!;
        private Button upButton = null!;
        private ListView fileListView = null!;

        private string currentPath = @"C:\";

        public Form1()
        {
            SetupUI();
            LoadDirectory(currentPath);
        }

        private void SetupUI()
        {
            this.Text = "Мій Файловий Менеджер (Лаб 6, Завд 3)";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            upButton = new Button() { Text = "Назад", Location = new Point(10, 10), Size = new Size(70, 25) };
            pathTextBox = new TextBox() { Location = new Point(90, 12), Size = new Size(600, 25) };
            goButton = new Button() { Text = "Перейти", Location = new Point(700, 10), Size = new Size(70, 25) };

            upButton.Click += UpButton_Click;
            goButton.Click += GoButton_Click;
            pathTextBox.KeyDown += PathTextBox_KeyDown;

            fileListView = new ListView()
            {
                Location = new Point(10, 45),
                Size = new Size(760, 500),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            fileListView.Columns.Add("Ім'я", 300);
            fileListView.Columns.Add("Розмір", 100);
            fileListView.Columns.Add("Тип", 100);
            fileListView.Columns.Add("Дата зміни", 150);

            fileListView.DoubleClick += FileListView_DoubleClick;

            this.Controls.Add(upButton);
            this.Controls.Add(pathTextBox);
            this.Controls.Add(goButton);
            this.Controls.Add(fileListView);
        }

        private void LoadDirectory(string path)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                
                if (!dir.Exists)
                {
                    MessageBox.Show("Шлях не знайдено!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                fileListView.Items.Clear();
                currentPath = dir.FullName;
                pathTextBox.Text = currentPath;

                foreach (DirectoryInfo subDir in dir.GetDirectories())
                {
                    if (subDir.Attributes.HasFlag(FileAttributes.Hidden)) continue;

                    ListViewItem item = new ListViewItem(subDir.Name);
                    item.SubItems.Add("");
                    item.SubItems.Add("Папка");
                    item.SubItems.Add(subDir.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    
                    item.Tag = subDir.FullName; 
                    item.ForeColor = Color.DarkBlue;
                    fileListView.Items.Add(item);
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    if (file.Attributes.HasFlag(FileAttributes.Hidden)) continue;

                    ListViewItem item = new ListViewItem(file.Name);
                    item.SubItems.Add(FormatSize(file.Length));
                    item.SubItems.Add(file.Extension);
                    item.SubItems.Add(file.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    
                    item.Tag = file.FullName;

                    fileListView.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("У вас немає прав доступу до цієї папки.", "Відмовлено в доступі", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UpButton_Click(null, EventArgs.Empty); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FileListView_DoubleClick(object? sender, EventArgs e)
        {
            if (fileListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = fileListView.SelectedItems[0];
                string selectedPath = selectedItem.Tag?.ToString() ?? "";

                if (Directory.Exists(selectedPath))
                {
                    LoadDirectory(selectedPath);
                }
                else if (File.Exists(selectedPath))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo()
                        {
                            FileName = selectedPath,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не вдалося відкрити файл: {ex.Message}");
                    }
                }
            }
        }

        private void UpButton_Click(object? sender, EventArgs e)
        {
            DirectoryInfo currentDir = new DirectoryInfo(currentPath);
            if (currentDir.Parent != null)
            {
                LoadDirectory(currentDir.Parent.FullName);
            }
        }

        private void GoButton_Click(object? sender, EventArgs e)
        {
            LoadDirectory(pathTextBox.Text);
        }

        private void PathTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadDirectory(pathTextBox.Text);
                e.SuppressKeyPress = true;
            }
        }

        private string FormatSize(long bytes)
        {
            string[] sizes = { "Б", "КБ", "МБ", "ГБ" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}