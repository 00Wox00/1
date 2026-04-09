using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace учебная_практика3
{
    public partial class authorization : Form
    {
        string Password;

        public authorization()
        {
            InitializeComponent();

            if (!Directory.Exists("themes"))
                Directory.CreateDirectory("themes");
            if (!Directory.Exists("reports"))
                Directory.CreateDirectory("reports");

            LoadDataForCurrentTab();

            tabPage1.Text = "Авторизация";
            tabPage2.Text = "Результаты";
            label2.Visible = false;
            namelb.Visible = false;
            nametb.Visible = false;
            surenamelb.Visible = false;
            surenametb.Visible = false;
            gruplb.Visible = false;
            gruptb.Visible = false;
            label3.Visible = false;
            password.Visible = false;
            check.Visible = false;

            if (!File.Exists("password.txt"))
            {
                SavePassword(Password);
            }

            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataForCurrentTab();
        }

        private void LoadDataForCurrentTab()
        {
            listBox1.Items.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            if (tabControl1.SelectedTab == tabPage1)
            {
                LoadThemesToListBox();
            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                LoadReportsToListBox();
            }
        }

        private void LoadThemesToListBox()
        {
            if (!Directory.Exists("themes"))
                Directory.CreateDirectory("themes");

            string[] files = Directory.GetFiles("themes", "*.txt");

            if (files.Length == 0)
            {
                listBox1.Items.Add("Нет доступных тестов");
            }
            else
            {
                foreach (string filePath in files)
                {
                    string fileName = Path.GetFileName(filePath);
                    listBox1.Items.Add(fileName);
                }
            }
        }

        private void LoadReportsToListBox()
        {
            if (!Directory.Exists("reports"))
                Directory.CreateDirectory("reports");

            string[] files = Directory.GetFiles("reports", "results_*.txt");

            if (files.Length == 0)
            {
                listBox1.Items.Add("Нет доступных результатов");
                return;
            }

            foreach (string filePath in files)
            {
                string fileName = Path.GetFileName(filePath);
                string displayName = fileName.Replace("results_", "");
                listBox1.Items.Add(displayName);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            string selectedItem = listBox1.SelectedItem.ToString();

            if (selectedItem == "Нет доступных тестов" || selectedItem == "Нет доступных результатов")
                return;

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            if (tabControl1.SelectedTab == tabPage1)
            {
                ShowTestInfo(selectedItem);
            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                ShowReportInfo(selectedItem);
            }
        }

        private void ShowTestInfo(string fileName)
        {
            dataGridView1.Columns.Add("Property", "Характеристика");
            dataGridView1.Columns.Add("Value", "Значение");
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string filePath = Path.Combine("themes", fileName);

            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Файл теста не найден: {filePath}");
                return;
            }

            try
            {
                Question.DecryptFile(filePath);
                string[] lines = File.ReadAllLines(filePath);
                int qCount = lines.Length / 9;
                Question.EncryptFile(filePath);

                FileInfo info = new FileInfo(filePath);

                dataGridView1.Rows.Add("Название теста", fileName);
                dataGridView1.Rows.Add("Количество вопросов", qCount.ToString());
                dataGridView1.Rows.Add("Размер файла", info.Length + " байт");
                dataGridView1.Rows.Add("Дата создания", info.CreationTime.ToString("dd.MM.yyyy HH:mm:ss"));
                dataGridView1.Rows.Add("Последнее изменение", info.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении файла теста: {ex.Message}");
            }
        }

        private void ShowReportInfo(string displayFileName)
        {
            dataGridView1.Columns.Add("Surname", "Фамилия");
            dataGridView1.Columns.Add("Name", "Имя");
            dataGridView1.Columns.Add("Group", "Группа");
            dataGridView1.Columns.Add("Correct", "Балл");
            dataGridView1.Columns.Add("Total", "Из");
            dataGridView1.Columns.Add("Percent", "Процент");
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string resultsFile = Path.Combine("reports", $"results_{displayFileName}");

            if (!File.Exists(resultsFile))
            {
                MessageBox.Show($"Файл результатов не найден: {resultsFile}");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(resultsFile);

                if (lines.Length == 0)
                {
                    dataGridView1.Rows.Add("Нет результатов", "", "", "", "", "");
                    return;
                }

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';');

                    if (parts.Length >= 5)
                    {
                        string name = parts[0];
                        string surname = parts[1];
                        string group = parts[2];

                        if (double.TryParse(parts[3].Replace('.', ','), out double correct) &&
                            double.TryParse(parts[4].Replace('.', ','), out double total) &&
                            total > 0)
                        {
                            double percent = (correct / total) * 100;
                            dataGridView1.Rows.Add(surname, name, group, correct, total, percent.ToString("F2") + "%");
                        }
                    }
                }

                if (dataGridView1.Rows.Count == 0)
                {
                    dataGridView1.Rows.Add("Нет корректных данных", "", "", "", "", "");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении файла результатов: {ex.Message}");
            }
        }

        string NameCheck(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "Поле имени не может быть пустым!";
            }
            foreach (char s in text)
            {
                if (char.IsDigit(s))
                {
                    return "В имени не может быть цифр!";
                }
                if (char.IsPunctuation(s))
                {
                    return "В имени не может быть знаков препинания!";
                }
                if (!char.IsLetter(s))
                {
                    return "В имени могут быть только буквы!";
                }
            }
            return "0";
        }

        string SurenameCheck(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "Поле фамилии не может быть пустым!";
            }
            foreach (char s in text)
            {
                if (char.IsDigit(s))
                {
                    return "В фамилии не может быть цифр!";
                }
                if (char.IsPunctuation(s))
                {
                    return "В фамилии не может быть знаков препинания!";
                }
                if (!char.IsLetter(s))
                {
                    return "В фамилии могут быть только буквы!";
                }
            }
            return "0";
        }

        string grupCheck(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "Поле группы не может быть пустым!";
            }
            int dashIndex = text.IndexOf('-');
            if (dashIndex == -1)
            {
                return "Группа должна содержать тире!";
            }
            string lettersPart = text.Substring(0, dashIndex);
            string numbersPart = text.Substring(dashIndex + 1);
            if (lettersPart.Length < 1 || lettersPart.Length > 3)
            {
                return "Название группы должно быть правильным!";
            }
            foreach (char c in lettersPart)
            {
                if (!char.IsLetter(c))
                {
                    return "В названии группы должны быть только буквы";
                }
            }
            if (numbersPart.Length != 2)
            {
                return "В номере курса должно быть 2 цифры!";
            }
            foreach (char c in numbersPart)
            {
                if (!char.IsDigit(c))
                {
                    return "В номере курса должно быть только цифры!";
                }
            }
            return "0";
        }

        private void SavePassword(string password)
        {
            char[] chars = password.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = (char)(chars[i] + 5);
            }
            string encoded = new string(chars);
            File.WriteAllText("password.txt", encoded);
        }

        private string LoadPassword()
        {
            if (!File.Exists("password.txt")) return "";
            string encoded = File.ReadAllText("password.txt");
            char[] chars = encoded.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = (char)(chars[i] - 5);
            }
            return new string(chars);
        }

        private void authorization_Load(object sender, EventArgs e)
        {

        }

        private void check_Click(object sender, EventArgs e)
        {
            if (Student.Checked)
            {
                bool w = false;
                string nametext = NameCheck(nametb.Text);
                if (nametext != "0")
                {
                    MessageBox.Show(nametext);
                    w = true;
                    return;
                }
                string surenametext = SurenameCheck(surenametb.Text);
                if (surenametext != "0")
                {
                    MessageBox.Show(surenametext);
                    w = true;
                    return;
                }
                string grouptext = grupCheck(gruptb.Text);
                if (grouptext != "0")
                {
                    MessageBox.Show(grouptext);
                    w = true;
                    return;
                }
                if (!w)
                {
                    string t = nametb.Text + ";" + surenametb.Text + ";" + gruptb.Text;
                    ThemeManagerForm Form1 = new ThemeManagerForm(t);
                    Form1.ShowDialog();
                }
            }
            if (Teacher.Checked)
            {
                if (password.Text == LoadPassword())
                {
                    ThemeManagerForm Form2 = new ThemeManagerForm();
                    Form2.Show();
                }
                else
                {
                    MessageBox.Show("Неверный пароль!");
                }
            }
        }

        private void Student_CheckedChanged_1(object sender, EventArgs e)
        {
            if (Student.Checked)
            {
                label3.Visible = false;
                password.Visible = false;
                check.Location = new System.Drawing.Point(566, 443);
                check.Text = "Авторизоватся";
                check.Visible = true;
                label2.Visible = true;
                namelb.Visible = true;
                nametb.Visible = true;
                surenamelb.Visible = true;
                surenametb.Visible = true;
                gruplb.Visible = true;
                gruptb.Visible = true;
                check.Visible = true;
            }
        }

        private void Teacher_CheckedChanged(object sender, EventArgs e)
        {
            if (Teacher.Checked)
            {
                label2.Visible = false;
                namelb.Visible = false;
                nametb.Visible = false;
                surenamelb.Visible = false;
                surenametb.Visible = false;
                gruplb.Visible = false;
                gruptb.Visible = false;
                check.Location = new System.Drawing.Point(566, 261);
                check.Text = "Проверить";
                check.Visible = true;
                label3.Visible = true;
                password.Visible = true;
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            LoadDataForCurrentTab();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}