using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace учебная_практика3
{
    public partial class Form1 : Form
    {
        string FileName;
        private string ww = "0";
        private int currQuestion = 0;
        private double currAns = 0;
        private List<int> numbers = new List<int>();
        private Random rnd = new Random();
        private List<CheckBox> checkBoxes = new List<CheckBox>();
        private List<RadioButton> radioButtons = new List<RadioButton>();

        private void LoadQuestion()
        {
            if (numbers.Count == 0) return;

            Text = "Вопрос " + (currQuestion + 1);
            Question q = Question.QuestionsList[numbers[0]];

            textBox1.Text = q.Text;
            List<string> validAnswers = new List<string>();
            for (int i = 0; i < q.Answers.Count; i++)
            {
                if (q.Answers[i] != "+")
                {
                    validAnswers.Add(q.Answers[i]);
                }
            }
            List<string> shuffledAnswers = new List<string>();
            for (int i = 0; i < validAnswers.Count; i++)
            {
                shuffledAnswers.Add(validAnswers[i]);
            }

            for (int i = shuffledAnswers.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                string temp = shuffledAnswers[i];
                shuffledAnswers[i] = shuffledAnswers[j];
                shuffledAnswers[j] = temp;
            }
            bool isMultiple = false;
            if (q.CorrectAnswers.Count > 1)
            {
                isMultiple = true;
            }
            for (int i = 0; i < checkBoxes.Count; i++)
            {
                checkBoxes[i].Visible = false;
            }
            for (int i = 0; i < radioButtons.Count; i++)
            {
                radioButtons[i].Visible = false;
            }

            if (isMultiple)
            {
                for (int i = 0; i < shuffledAnswers.Count && i < checkBoxes.Count; i++)
                {
                    checkBoxes[i].Visible = true;
                    checkBoxes[i].Text = shuffledAnswers[i];
                    checkBoxes[i].Checked = false;
                }
            }
            else
            {
                for (int i = 0; i < shuffledAnswers.Count && i < radioButtons.Count; i++)
                {
                    radioButtons[i].Visible = true;
                    radioButtons[i].Text = shuffledAnswers[i];
                    radioButtons[i].Checked = false;
                }
            }

            if (q.ImagePath != "*" && q.ImagePath != null && q.ImagePath != "")
            {
                pictureBox1.Visible = true;
                try
                {
                    pictureBox1.Image = Image.FromFile("images\\" + q.ImagePath);
                }
                catch
                {
                    MessageBox.Show("Ошибка вывода картинки!");
                }
            }
            else
            {
                pictureBox1.Visible = false;
            }
        }

        public Form1()
        {
            InitializeComponent();

            checkBoxes.Add(checkBox1);
            checkBoxes.Add(checkBox2);
            checkBoxes.Add(checkBox3);
            checkBoxes.Add(checkBox4);
            checkBoxes.Add(checkBox5);
            checkBoxes.Add(checkBox6);

            radioButtons.Add(radioButton1);
            radioButtons.Add(radioButton2);
            radioButtons.Add(radioButton3);
            radioButtons.Add(radioButton4);
            radioButtons.Add(radioButton5);
            radioButtons.Add(radioButton6);
        }

        public Form1(string selectedFileName, string t)
        {
            InitializeComponent();

            checkBoxes.Add(checkBox1);
            checkBoxes.Add(checkBox2);
            checkBoxes.Add(checkBox3);
            checkBoxes.Add(checkBox4);
            checkBoxes.Add(checkBox5);
            checkBoxes.Add(checkBox6);

            radioButtons.Add(radioButton1);
            radioButtons.Add(radioButton2);
            radioButtons.Add(radioButton3);
            radioButtons.Add(radioButton4);
            radioButtons.Add(radioButton5);
            radioButtons.Add(radioButton6);

            ww = t;
            FileName = selectedFileName;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string filePath = Path.Combine("themes", FileName);
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл не найден!");
                this.Close();
                return;
            }

            Question.DecryptFile(filePath);

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length % 9 != 0)
            {
                MessageBox.Show("Структура файла нарушена!");
                this.Close();
                return;
            }

            Question.LoadFromFile(filePath);

            if (Question.QuestionsList.Count == 0)
            {
                MessageBox.Show("В файле нет вопросов!");
                this.Close();
                return;
            }

            for (int i = 0; i < Question.QuestionsList.Count; i++)
            {
                numbers.Add(i);
            }

            for (int i = numbers.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }

            LoadQuestion();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Question q = Question.QuestionsList[numbers[0]];

            if (q.CorrectAnswers.Count == 1)
            {
                bool anyChecked = false;
                string selectedAnswer = "";

                for (int i = 0; i < radioButtons.Count; i++)
                {
                    if (radioButtons[i].Visible && radioButtons[i].Checked)
                    {
                        anyChecked = true;
                        selectedAnswer = radioButtons[i].Text;
                        break;
                    }
                }

                if (!anyChecked)
                {
                    MessageBox.Show("Пожалуйста, выберите вариант ответа!");
                    return;
                }

                if (selectedAnswer == q.CorrectAnswers[0])
                {
                    currAns = currAns + 1;
                }

                for (int i = 0; i < radioButtons.Count; i++)
                {
                    radioButtons[i].Checked = false;
                }
            }
            else
            {
                double pointans = 1.0 / q.CorrectAnswers.Count;
                double questionPoints = 0;
                bool anyChecked = false;

                for (int i = 0; i < checkBoxes.Count; i++)
                {
                    if (checkBoxes[i].Visible && checkBoxes[i].Checked)
                    {
                        anyChecked = true;
                        bool isCorrect = false;
                        for (int k = 0; k < q.CorrectAnswers.Count; k++)
                        {
                            if (checkBoxes[i].Text == q.CorrectAnswers[k])
                            {
                                questionPoints = questionPoints + pointans;
                                isCorrect = true;
                                break;
                            }
                        }
                        if (!isCorrect)
                        {
                            questionPoints = questionPoints - pointans;
                        }
                    }
                }

                if (!anyChecked)
                {
                    MessageBox.Show("Пожалуйста, выберите хотя бы один вариант ответа!");
                    return;
                }

                if (questionPoints < 0)
                {
                    questionPoints = 0;
                }

                currAns = currAns + questionPoints;

                for (int i = 0; i < checkBoxes.Count; i++)
                {
                    checkBoxes[i].Checked = false;
                }
            }

            numbers.RemoveAt(0);
            currQuestion = currQuestion + 1;

            if (numbers.Count > 0)
            {
                LoadQuestion();
            }
            else
            {
                button1.Enabled = false;
                if (ww != "0")
                {
                    if (!Directory.Exists("reports"))
                        Directory.CreateDirectory("reports");
                    string resultsFile = Path.Combine("reports", $"results_{FileName}");

                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(resultsFile, true))
                    {
                        string[] studentInfo = ww.Split(';');
                        writer.WriteLine($"{studentInfo[0]};{studentInfo[1]};{studentInfo[2]};{Math.Round(currAns, 2)};{Question.QuestionsList.Count}");
                    }

                    MessageBox.Show($"Тест завершен!\nВаш результат: {Math.Round(currAns, 2)} из {Question.QuestionsList.Count}", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            string filePath = Path.Combine("themes", FileName);
            Question.EncryptFile(filePath);
        }
    }
}