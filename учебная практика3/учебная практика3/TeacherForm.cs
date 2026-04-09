    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Windows.Forms;

    namespace учебная_практика3
    {
    public partial class TeacherForm : Form
    {
        int currentQuestion = 0;
        int answersCount = 3;
        string currentThemeFile;
        public TeacherForm(string selectedFileName)
        {
            InitializeComponent();
            currentThemeFile = selectedFileName;
            string filePath = Path.Combine("themes", selectedFileName);

            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Файл '{selectedFileName}' не найден в папке 'themes'!");
                Question.QuestionsList = new List<Question>();
            }
            else
            {
                try
                {
                    Question.DecryptFile(filePath);
                    string[] lines = File.ReadAllLines(filePath);
                    if (lines.Length % 9 != 0)
                    {
                        MessageBox.Show("Структура файла нарушена! Количество строк не кратно 9. Каждый вопрос должен занимать 9 строк: текст вопроса, 6 ответов, правильные ответы, путь к картинке.");
                        Question.QuestionsList = new List<Question>();
                    }
                    else
                    {
                        Question.LoadFromFile(filePath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки файла: {ex.Message}");
                    Question.QuestionsList = new List<Question>();
                }
            }

            textBoxAnswer4.Visible = false;
            textBoxAnswer5.Visible = false;
            textBoxAnswer6.Visible = false;
            checkBox4.Visible = false;
            checkBox5.Visible = false;
            checkBox6.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;

            ShowQuestion();
        }
        void SaveCurrent()
        {
            if (checkBox1.Checked || checkBox2.Checked || checkBox3.Checked || checkBox4.Checked || checkBox5.Checked || checkBox6.Checked)
            {
                if (string.IsNullOrWhiteSpace(textBoxAnswer1.Text))
                {
                    MessageBox.Show("Ответ 1 не может быть пустым!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxAnswer2.Text))
                {
                    MessageBox.Show("Ответ 2 не может быть пустым!");
                    return;
                }
                if (textBoxAnswer3.Visible && string.IsNullOrWhiteSpace(textBoxAnswer3.Text))
                {
                    MessageBox.Show("Ответ 3 не может быть пустым!");
                    return;
                }
                if (textBoxAnswer4.Visible && string.IsNullOrWhiteSpace(textBoxAnswer4.Text))
                {
                    MessageBox.Show("Ответ 4 не может быть пустым!");
                    return;
                }
                if (textBoxAnswer5.Visible && string.IsNullOrWhiteSpace(textBoxAnswer5.Text))
                {
                    MessageBox.Show("Ответ 5 не может быть пустым!");
                    return;
                }
                if (textBoxAnswer6.Visible && string.IsNullOrWhiteSpace(textBoxAnswer6.Text))
                {
                    MessageBox.Show("Ответ 6 не может быть пустым!");
                    return;
                }

                if (Question.QuestionsList.Count == 0) return;
                Question q = Question.QuestionsList[currentQuestion];
                q.Text = textBoxQuestion.Text;
                q.Answers.Clear();

                q.Answers.Add(textBoxAnswer1.Text);
                q.Answers.Add(textBoxAnswer2.Text);
                q.Answers.Add(textBoxAnswer3.Text);

                if (answersCount >= 4)
                    q.Answers.Add(string.IsNullOrEmpty(textBoxAnswer4.Text) ? "" : textBoxAnswer4.Text);
                if (answersCount >= 5)
                    q.Answers.Add(string.IsNullOrEmpty(textBoxAnswer5.Text) ? "" : textBoxAnswer5.Text);
                if (answersCount >= 6)
                    q.Answers.Add(string.IsNullOrEmpty(textBoxAnswer6.Text) ? "" : textBoxAnswer6.Text);

                while (q.Answers.Count < 6)
                {
                    q.Answers.Add("");
                }

                q.CorrectAnswers.Clear();

                if (checkBox1.Checked && !string.IsNullOrEmpty(textBoxAnswer1.Text))
                    q.CorrectAnswers.Add(textBoxAnswer1.Text);
                if (checkBox2.Checked && !string.IsNullOrEmpty(textBoxAnswer2.Text))
                    q.CorrectAnswers.Add(textBoxAnswer2.Text);
                if (checkBox3.Checked && !string.IsNullOrEmpty(textBoxAnswer3.Text))
                    q.CorrectAnswers.Add(textBoxAnswer3.Text);
                if (answersCount >= 4 && checkBox4.Checked && !string.IsNullOrEmpty(textBoxAnswer4.Text))
                    q.CorrectAnswers.Add(textBoxAnswer4.Text);
                if (answersCount >= 5 && checkBox5.Checked && !string.IsNullOrEmpty(textBoxAnswer5.Text))
                    q.CorrectAnswers.Add(textBoxAnswer5.Text);
                if (answersCount >= 6 && checkBox6.Checked && !string.IsNullOrEmpty(textBoxAnswer6.Text))
                    q.CorrectAnswers.Add(textBoxAnswer6.Text);

                if (textBoxImage.Text == "")
                    q.ImagePath = "*";
                else
                    q.ImagePath = textBoxImage.Text;
            }
            else
            {
                MessageBox.Show("Выберите хотя бы один правильный вариант ответа!");
            }
        }
        void ShowQuestion()
        {
            labelNumber.Text = "Вопрос " + (currentQuestion + 1) + " из " + Question.QuestionsList.Count;

            if (Question.QuestionsList.Count == 0)
            {
                textBoxQuestion.Text = "";
                textBoxAnswer1.Text = "";
                textBoxAnswer2.Text = "";
                textBoxAnswer3.Text = "";
                textBoxAnswer4.Text = "";
                textBoxAnswer5.Text = "";
                textBoxAnswer6.Text = "";
                textBoxImage.Text = "";
                pictureBox.Image = null;
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;
                checkBox6.Checked = false;
                return;
            }

            Question q = Question.QuestionsList[currentQuestion];
            textBoxQuestion.Text = q.Text;

            int nonEmptyCount = 0;
            for (int i = 0; i < q.Answers.Count && i < 6; i++)
            {
                if (q.Answers[i] != "+" && !string.IsNullOrEmpty(q.Answers[i]))
                {
                    nonEmptyCount++;
                }
            }

            if (nonEmptyCount == 0)
            {
                answersCount = 3;
                nonEmptyCount = 3;
            }
            else
            {
                answersCount = nonEmptyCount;
            }

            textBoxAnswer4.Visible = false;
            textBoxAnswer5.Visible = false;
            textBoxAnswer6.Visible = false;
            checkBox4.Visible = false;
            checkBox5.Visible = false;
            checkBox6.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;

            if (answersCount >= 4)
            {
                textBoxAnswer4.Visible = true;
                checkBox4.Visible = true;
            }
            if (answersCount >= 5)
            {
                textBoxAnswer5.Visible = true;
                checkBox5.Visible = true;
            }
            if (answersCount >= 6)
            {
                textBoxAnswer6.Visible = true;
                checkBox6.Visible = true;
            }

            if (q.Answers.Count > 0)
                textBoxAnswer1.Text = (q.Answers[0] == "+") ? "" : q.Answers[0];
            if (q.Answers.Count > 1)
                textBoxAnswer2.Text = (q.Answers[1] == "+") ? "" : q.Answers[1];
            if (q.Answers.Count > 2)
                textBoxAnswer3.Text = (q.Answers[2] == "+") ? "" : q.Answers[2];
            if (q.Answers.Count > 3 && answersCount >= 4)
                textBoxAnswer4.Text = (q.Answers[3] == "+") ? "" : q.Answers[3];
            if (q.Answers.Count > 4 && answersCount >= 5)
                textBoxAnswer5.Text = (q.Answers[4] == "+") ? "" : q.Answers[4];
            if (q.Answers.Count > 5 && answersCount >= 6)
                textBoxAnswer6.Text = (q.Answers[5] == "+") ? "" : q.Answers[5];

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;

            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;

            for (int i = 0; i < q.CorrectAnswers.Count; i++)
            {
                string correctAnswer = q.CorrectAnswers[i];
                if (correctAnswer == textBoxAnswer1.Text && !string.IsNullOrEmpty(textBoxAnswer1.Text))
                {
                    checkBox1.Checked = true;
                    label1.Visible = true;
                }
                else if (correctAnswer == textBoxAnswer2.Text && !string.IsNullOrEmpty(textBoxAnswer2.Text))
                {
                    checkBox2.Checked = true;
                    label2.Visible = true;
                }
                else if (correctAnswer == textBoxAnswer3.Text && !string.IsNullOrEmpty(textBoxAnswer3.Text))
                {
                    checkBox3.Checked = true;
                    label3.Visible = true;
                }
                else if (answersCount >= 4 && correctAnswer == textBoxAnswer4.Text && !string.IsNullOrEmpty(textBoxAnswer4.Text))
                {
                    checkBox4.Checked = true;
                    label4.Visible = true;
                }
                else if (answersCount >= 5 && correctAnswer == textBoxAnswer5.Text && !string.IsNullOrEmpty(textBoxAnswer5.Text))
                {
                    checkBox5.Checked = true;
                    label5.Visible = true;
                }
                else if (answersCount >= 6 && correctAnswer == textBoxAnswer6.Text && !string.IsNullOrEmpty(textBoxAnswer6.Text))
                {
                    checkBox6.Checked = true;
                    label6.Visible = true;
                }
            }

            if (q.ImagePath != "*" && q.ImagePath != null && q.ImagePath != "")
                textBoxImage.Text = q.ImagePath;
            else
                textBoxImage.Text = "";

            string imageFile = textBoxImage.Text;

            if (imageFile == "")
            {
                pictureBox.Image = null;
                return;
            }

            string fullPath = Path.Combine("images", imageFile);

            if (File.Exists(fullPath))
            {
                pictureBox.Image = Image.FromFile(fullPath);
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pictureBox.Image = null;
                MessageBox.Show("Не найден файл: " + imageFile);
            }
        }
        private void TeacherForm_Load(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (currentQuestion > 0)
            {
                SaveCurrent();
                currentQuestion--;
                ShowQuestion();
            }
            else
            {
                MessageBox.Show("Это первый вопрос!");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (currentQuestion < Question.QuestionsList.Count - 1)
            {
                SaveCurrent();
                currentQuestion++;
                ShowQuestion();
            }
            else
            {
                MessageBox.Show("Это последний вопрос!");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            SaveCurrent();
            MessageBox.Show("Изменения сохранены!");
        }
        private void TeacherForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            string filePath = Path.Combine("themes", currentThemeFile);

            using (StreamWriter file = new StreamWriter(filePath))
            {
                for (int i = 0; i < Question.QuestionsList.Count; i++)
                {
                    Question q = Question.QuestionsList[i];
                    file.WriteLine(q.Text);

                    for (int j = 0; j < 6; j++)
                    {
                        if (j < q.Answers.Count && !string.IsNullOrEmpty(q.Answers[j]))
                            file.WriteLine(q.Answers[j]);
                        else
                            file.WriteLine("+");
                    }

                    string correct = "";
                    for (int j = 0; j < q.CorrectAnswers.Count; j++)
                    {
                        correct += q.CorrectAnswers[j];
                        if (j < q.CorrectAnswers.Count - 1)
                            correct += "~";
                    }
                    file.WriteLine(correct);
                    file.WriteLine(q.ImagePath);
                }
            }

            Question.EncryptFile(filePath);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Question newQ = new Question();
            newQ.Text = "Новый вопрос";
            newQ.Answers = new List<string>();
            newQ.Answers.Add("");
            newQ.Answers.Add("");
            newQ.Answers.Add("");
            newQ.Answers.Add("");
            newQ.Answers.Add("");
            newQ.Answers.Add("");
            newQ.CorrectAnswers = new List<string>();
            newQ.ImagePath = "*";
            Question.QuestionsList.Add(newQ);
            currentQuestion = Question.QuestionsList.Count - 1;
            ShowQuestion();
            MessageBox.Show("Вопрос добавлен!");
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (Question.QuestionsList.Count == 1)
            {
                MessageBox.Show("Нельзя удалить последний вопрос!");
                return;
            }

            DialogResult res = MessageBox.Show("Удалить вопрос?", "Подтверждение",
                MessageBoxButtons.YesNo);

            if (res == DialogResult.Yes)
            {
                Question.QuestionsList.RemoveAt(currentQuestion);

                if (Question.QuestionsList.Count == 0)
                {
                    textBoxQuestion.Text = "";
                    textBoxAnswer1.Text = "";
                    textBoxAnswer2.Text = "";
                    textBoxAnswer3.Text = "";
                    textBoxAnswer4.Text = "";
                    textBoxAnswer5.Text = "";
                    textBoxAnswer6.Text = "";
                    textBoxImage.Text = "";
                    pictureBox.Image = null;
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                    checkBox4.Checked = false;
                    checkBox5.Checked = false;
                    checkBox6.Checked = false;
                }
                else
                {
                    if (currentQuestion >= Question.QuestionsList.Count)
                        currentQuestion = Question.QuestionsList.Count - 1;
                    ShowQuestion();
                }
                MessageBox.Show("Вопрос удален!");
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Картинки|*.jpg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(open.FileName);
                string imagesPath = Path.Combine(Application.StartupPath, "images");

                if (!Directory.Exists(imagesPath))
                    Directory.CreateDirectory(imagesPath);

                string destPath = Path.Combine(imagesPath, fileName);
                File.Copy(open.FileName, destPath, true);
                textBoxImage.Text = fileName;

                string imageFile = textBoxImage.Text;
                if (imageFile == "")
                {
                    pictureBox.Image = null;
                    return;
                }

                string fullPath = Path.Combine("images", imageFile);
                if (File.Exists(fullPath))
                {
                    pictureBox.Image = Image.FromFile(fullPath);
                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pictureBox.Image = null;
                    MessageBox.Show("Не найден файл: " + imageFile);
                }
                MessageBox.Show("Картинка добавлена!");
            }
        }
        private void textBoxAnswer_TextChanged(object sender, EventArgs e)
        {
            SaveCurrent();
        }
        private void addanswer_Click(object sender, EventArgs e)
        {
            if (answersCount < 6)
            {
                if (textBoxAnswer1.Text == "" || textBoxAnswer2.Text == "")
                {
                    MessageBox.Show("Сначала заполните обязательные ответы 1 и 2!");
                    return;
                }

                if (textBoxAnswer3.Visible && textBoxAnswer3.Text == "")
                {
                    MessageBox.Show("Заполните ответ 3 перед добавлением нового!");
                    return;
                }

                if (textBoxAnswer4.Visible && textBoxAnswer4.Text == "")
                {
                    MessageBox.Show("Заполните ответ 4 перед добавлением нового!");
                    return;
                }

                if (textBoxAnswer5.Visible && textBoxAnswer5.Text == "")
                {
                    MessageBox.Show("Заполните ответ 5 перед добавлением нового!");
                    return;
                }

                answersCount++;
                if (answersCount == 3)
                {
                    textBoxAnswer3.Visible = true;
                    checkBox3.Visible = true;
                    textBoxAnswer3.Text = "";
                    checkBox3.Checked = false;
                }
                else if (answersCount == 4)
                {
                    textBoxAnswer4.Visible = true;
                    checkBox4.Visible = true;
                    textBoxAnswer4.Text = "";
                    checkBox4.Checked = false;
                }
                else if (answersCount == 5)
                {
                    textBoxAnswer5.Visible = true;
                    checkBox5.Visible = true;
                    textBoxAnswer5.Text = "";
                    checkBox5.Checked = false;
                }
                else if (answersCount == 6)
                {
                    textBoxAnswer6.Visible = true;
                    checkBox6.Visible = true;
                    textBoxAnswer6.Text = "";
                    checkBox6.Checked = false;
                }
            }
            else
            {
                MessageBox.Show("Ответов не может быть больше 6!");
            }
        }//добавить ответ на вопрос
        private void button7_Click(object sender, EventArgs e)//удалить ответ на вопрос
        {
            if (answersCount > 2)
            {
                if (answersCount == 6)
                {
                    textBoxAnswer6.Visible = false;
                    checkBox6.Visible = false;
                    label6.Visible = false;
                    textBoxAnswer6.Text = "";
                    checkBox6.Checked = false;
                }
                else if (answersCount == 5)
                {
                    textBoxAnswer5.Visible = false;
                    checkBox5.Visible = false;
                    label5.Visible = false;
                    textBoxAnswer5.Text = "";
                    checkBox5.Checked = false;
                }
                else if (answersCount == 4)
                {
                    textBoxAnswer4.Visible = false;
                    checkBox4.Visible = false;
                    label4.Visible = false;
                    textBoxAnswer4.Text = "";
                    checkBox4.Checked = false;
                }
                else if (answersCount == 3)
                {
                    textBoxAnswer3.Visible = false;
                    checkBox3.Visible = false;
                    label3.Visible = false;
                    textBoxAnswer3.Text = "";
                    checkBox3.Checked = false;
                }

                answersCount--;
                SaveCurrent();
            }
            else
            {
                MessageBox.Show("Нельзя удалить меньше 2 ответов!");
            }
        }
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                label1.ForeColor = Color.Green;
                label1.Visible = true;
            }
            else
            {
                label1.Visible = false;
            }
        }
        private void checkBox6_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                label6.ForeColor = Color.Green;
                label6.Visible = true;
            }
            else
            {
                label6.Visible = false;
            }
        }
        private void checkBox2_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                label2.ForeColor = Color.Green;
                label2.Visible = true;
            }
            else
            {
                label2.Visible = false;
            }
        }
        private void checkBox3_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                label3.ForeColor = Color.Green;
                label3.Visible = true;
            }
            else
            {
                label3.Visible = false;
            }
        }
        private void checkBox4_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                label4.ForeColor = Color.Green;
                label4.Visible = true;
            }
            else
            {
                label4.Visible = false;
            }
        }
        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                label5.ForeColor = Color.Green;
                label5.Visible = true;

            }
            else
            {
                label5.Visible = false;
            }
        }
        private void textBoxAnswer2_TextChanged(object sender, EventArgs e)
        {
        }
        private void DeleteImage_Click(object sender, EventArgs e)
        {
            textBoxImage.Text = "";
            if (pictureBox.Image != null)
            {
                pictureBox.Image.Dispose();
                pictureBox.Image = null;
            }
            SaveCurrent();
        }
    }
}