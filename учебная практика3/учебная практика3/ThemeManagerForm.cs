using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace учебная_практика3
{
    public partial class ThemeManagerForm : Form
    {
        string t;
        public ThemeManagerForm()
        {
            InitializeComponent();
            Addbt.Visible = true;
        }
        public ThemeManagerForm(string t)
        {
            InitializeComponent();
            this.t = t;
            Addbt.Visible = false;
        }
        private void ThemeManagerForm_Load(object sender, EventArgs e)
        {
            string folderPath = "themes";
            listBox1.Items.Clear();

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string[] files = Directory.GetFiles(folderPath, "*.txt");
            foreach (string filePath in files)
            {
                string fileName = Path.GetFileName(filePath);
                listBox1.Items.Add(fileName);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                if (!string.IsNullOrEmpty(t))
                {
                    string selectedFileName = listBox1.SelectedItem.ToString();
                    Form1 teacherForm = new Form1(selectedFileName, t);
                    teacherForm.ShowDialog();
                }
                else
                {
                    string selectedFileName = listBox1.SelectedItem.ToString();
                    TeacherForm teacherForm = new TeacherForm(selectedFileName);
                    teacherForm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Вы не выбрали файл из списка!");
            }
        }
        private void Addbt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название нового теста!");
                return;
            }

            string fileName = textBox1.Text;
            if (!fileName.EndsWith(".txt"))
            {
                fileName += ".txt";
            }

            string filePath = Path.Combine("themes", fileName);
            if (File.Exists(filePath))
            {
                MessageBox.Show("Тест с таким названием уже существует!");
                return;
            }

            using (StreamWriter file = new StreamWriter(filePath))
            {
                file.WriteLine("Новый вопрос");
                file.WriteLine("Ответ 1");
                file.WriteLine("Ответ 2");
                file.WriteLine("Ответ 3");
                file.WriteLine("+");
                file.WriteLine("+");
                file.WriteLine("+");
                file.WriteLine("Ответ 1");
                file.WriteLine("*");
            }

            Question.EncryptFile(filePath);
            listBox1.Items.Clear();
            string[] files = Directory.GetFiles("themes", "*.txt");
            foreach (string f in files)
                listBox1.Items.Add(Path.GetFileName(f));
            textBox1.Text = "";
        }
        private void Deletebt_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string selectedFileName = listBox1.SelectedItem.ToString();
                string themeFilePath = Path.Combine("themes", selectedFileName);
                string reportFilePath = Path.Combine("reports", "results_" + selectedFileName);

                DialogResult result = MessageBox.Show(
                    $"Вы действительно хотите удалить тест \"{selectedFileName}\" и все связанные с ним результаты?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (File.Exists(themeFilePath))
                        {
                            File.Delete(themeFilePath);
                        }

                        if (File.Exists(reportFilePath))
                        {
                            File.Delete(reportFilePath);
                        }

                        listBox1.Items.Clear();
                        string[] files = Directory.GetFiles("themes", "*.txt");
                        foreach (string f in files)
                            listBox1.Items.Add(Path.GetFileName(f));

                        MessageBox.Show("Тест успешно удален!", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Вы не выбрали файл из списка!");
            }
        }
    }
}
