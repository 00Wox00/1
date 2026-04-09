using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace учебная_практика3
{
    public class Question
    {
        public string Text { get; set; }
        public List<string> Answers { get; set; }
        public List<string> CorrectAnswers { get; set; }
        public string ImagePath { get; set; }
        public static List<Question> QuestionsList = new List<Question>();
        public static void LoadFromFile(string filename)
        {
            QuestionsList.Clear();

            if (!File.Exists(filename)) return;

            using (StreamReader file = new StreamReader(filename))
            {
                while (!file.EndOfStream)
                {
                    Question q = new Question();
                    q.Text = file.ReadLine();
                    if (string.IsNullOrEmpty(q.Text)) break;

                    q.Answers = new List<string>();
                    for (int i = 0; i < 6; i++)
                    {
                        string answer = file.ReadLine();
                        q.Answers.Add(string.IsNullOrEmpty(answer) ? "+" : answer);
                    }

                    q.CorrectAnswers = new List<string>();
                    string correctLine = file.ReadLine();
                    if (!string.IsNullOrEmpty(correctLine))
                    {
                        if (correctLine.Contains("~"))
                            q.CorrectAnswers.AddRange(correctLine.Split('~'));
                        else
                            q.CorrectAnswers.Add(correctLine);
                    }

                    q.ImagePath = file.ReadLine();
                    if (string.IsNullOrEmpty(q.ImagePath)) q.ImagePath = "*";

                    if (q.Answers.Count == 6 && q.CorrectAnswers.Count > 0)
                        QuestionsList.Add(q);
                }
            }
        }
        public static void EncryptFile(string path)
        {
            string content = File.ReadAllText(path);
            char[] chars = content.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = (char)(chars[i] + 5);
            }
            File.WriteAllText(path, new string(chars));
        }
        public static void DecryptFile(string path)
        {
            string content = File.ReadAllText(path);
            char[] chars = content.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = (char)(chars[i] - 5);
            }
            File.WriteAllText(path, new string(chars));
        }
    }
}