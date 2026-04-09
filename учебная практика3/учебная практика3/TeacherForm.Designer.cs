namespace учебная_практика3
{
    partial class TeacherForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelNumber = new Label();
            textBoxQuestion = new TextBox();
            textBoxAnswer3 = new TextBox();
            textBoxImage = new TextBox();
            pictureBox = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            fileSystemWatcher1 = new FileSystemWatcher();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            textBoxAnswer2 = new TextBox();
            textBoxAnswer1 = new TextBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            addanswer = new Button();
            checkBox4 = new CheckBox();
            textBoxAnswer4 = new TextBox();
            checkBox5 = new CheckBox();
            textBoxAnswer5 = new TextBox();
            checkBox6 = new CheckBox();
            textBoxAnswer6 = new TextBox();
            button7 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            DeleteImage = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // labelNumber
            // 
            labelNumber.AutoSize = true;
            labelNumber.Location = new Point(339, 38);
            labelNumber.Name = "labelNumber";
            labelNumber.Size = new Size(68, 29);
            labelNumber.TabIndex = 0;
            labelNumber.Text = "label1";
            // 
            // textBoxQuestion
            // 
            textBoxQuestion.Location = new Point(12, 87);
            textBoxQuestion.Multiline = true;
            textBoxQuestion.Name = "textBoxQuestion";
            textBoxQuestion.Size = new Size(770, 296);
            textBoxQuestion.TabIndex = 1;
            // 
            // textBoxAnswer3
            // 
            textBoxAnswer3.Location = new Point(12, 475);
            textBoxAnswer3.Name = "textBoxAnswer3";
            textBoxAnswer3.Size = new Size(627, 37);
            textBoxAnswer3.TabIndex = 4;
            // 
            // textBoxImage
            // 
            textBoxImage.Location = new Point(1040, 400);
            textBoxImage.Name = "textBoxImage";
            textBoxImage.Size = new Size(277, 37);
            textBoxImage.TabIndex = 6;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(916, 87);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(401, 296);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 7;
            pictureBox.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(500, 33);
            button1.Name = "button1";
            button1.Size = new Size(38, 38);
            button1.TabIndex = 8;
            button1.Text = ">>";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(295, 33);
            button2.Name = "button2";
            button2.Size = new Size(38, 38);
            button2.TabIndex = 9;
            button2.Text = "<<";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(1224, 533);
            button3.Name = "button3";
            button3.Size = new Size(125, 196);
            button3.TabIndex = 10;
            button3.Text = "Сохранить";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // button4
            // 
            button4.Location = new Point(1066, 635);
            button4.Name = "button4";
            button4.Size = new Size(152, 94);
            button4.TabIndex = 11;
            button4.Text = "Добавить вопрос";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(908, 635);
            button5.Name = "button5";
            button5.Size = new Size(152, 94);
            button5.TabIndex = 12;
            button5.Text = "Удалить вопрос";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(916, 383);
            button6.Name = "button6";
            button6.Size = new Size(118, 69);
            button6.TabIndex = 13;
            button6.Text = "Добавить картинку";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // textBoxAnswer2
            // 
            textBoxAnswer2.Location = new Point(12, 432);
            textBoxAnswer2.Name = "textBoxAnswer2";
            textBoxAnswer2.Size = new Size(627, 37);
            textBoxAnswer2.TabIndex = 3;
            textBoxAnswer2.TextChanged += textBoxAnswer2_TextChanged;
            // 
            // textBoxAnswer1
            // 
            textBoxAnswer1.Location = new Point(12, 389);
            textBoxAnswer1.Name = "textBoxAnswer1";
            textBoxAnswer1.Size = new Size(627, 37);
            textBoxAnswer1.TabIndex = 2;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(645, 400);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 15;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged_1;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(645, 443);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(15, 14);
            checkBox2.TabIndex = 16;
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged_1;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(645, 486);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(15, 14);
            checkBox3.TabIndex = 17;
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged_1;
            // 
            // addanswer
            // 
            addanswer.Location = new Point(1066, 533);
            addanswer.Name = "addanswer";
            addanswer.Size = new Size(152, 94);
            addanswer.TabIndex = 18;
            addanswer.Text = "Добавить ответ";
            addanswer.UseVisualStyleBackColor = true;
            addanswer.Click += addanswer_Click;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(645, 529);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(15, 14);
            checkBox4.TabIndex = 20;
            checkBox4.UseVisualStyleBackColor = true;
            checkBox4.CheckedChanged += checkBox4_CheckedChanged_1;
            // 
            // textBoxAnswer4
            // 
            textBoxAnswer4.Location = new Point(12, 518);
            textBoxAnswer4.Name = "textBoxAnswer4";
            textBoxAnswer4.Size = new Size(627, 37);
            textBoxAnswer4.TabIndex = 19;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(645, 572);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(15, 14);
            checkBox5.TabIndex = 22;
            checkBox5.UseVisualStyleBackColor = true;
            checkBox5.CheckedChanged += checkBox5_CheckedChanged;
            // 
            // textBoxAnswer5
            // 
            textBoxAnswer5.Location = new Point(12, 561);
            textBoxAnswer5.Name = "textBoxAnswer5";
            textBoxAnswer5.Size = new Size(627, 37);
            textBoxAnswer5.TabIndex = 21;
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(645, 615);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(15, 14);
            checkBox6.TabIndex = 24;
            checkBox6.UseVisualStyleBackColor = true;
            checkBox6.CheckedChanged += checkBox6_CheckedChanged_1;
            // 
            // textBoxAnswer6
            // 
            textBoxAnswer6.Location = new Point(12, 604);
            textBoxAnswer6.Name = "textBoxAnswer6";
            textBoxAnswer6.Size = new Size(627, 37);
            textBoxAnswer6.TabIndex = 23;
            // 
            // button7
            // 
            button7.Location = new Point(908, 532);
            button7.Name = "button7";
            button7.Size = new Size(152, 96);
            button7.TabIndex = 25;
            button7.Text = "Удалить ответ";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(666, 392);
            label1.Name = "label1";
            label1.Size = new Size(222, 29);
            label1.TabIndex = 26;
            label1.Text = "-> правильный ответ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(666, 435);
            label2.Name = "label2";
            label2.Size = new Size(222, 29);
            label2.TabIndex = 27;
            label2.Text = "-> правильный ответ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(666, 478);
            label3.Name = "label3";
            label3.Size = new Size(222, 29);
            label3.TabIndex = 28;
            label3.Text = "-> правильный ответ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(666, 521);
            label4.Name = "label4";
            label4.Size = new Size(222, 29);
            label4.TabIndex = 29;
            label4.Text = "-> правильный ответ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(666, 564);
            label5.Name = "label5";
            label5.Size = new Size(222, 29);
            label5.TabIndex = 30;
            label5.Text = "-> правильный ответ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(666, 607);
            label6.Name = "label6";
            label6.Size = new Size(222, 29);
            label6.TabIndex = 31;
            label6.Text = "-> правильный ответ";
            // 
            // DeleteImage
            // 
            DeleteImage.Location = new Point(916, 458);
            DeleteImage.Name = "DeleteImage";
            DeleteImage.Size = new Size(118, 68);
            DeleteImage.TabIndex = 33;
            DeleteImage.Text = "Удалить картинку";
            DeleteImage.UseVisualStyleBackColor = true;
            DeleteImage.Click += DeleteImage_Click;
            // 
            // TeacherForm
            // 
            AutoScaleDimensions = new SizeF(13F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1360, 747);
            Controls.Add(DeleteImage);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button7);
            Controls.Add(checkBox6);
            Controls.Add(textBoxAnswer6);
            Controls.Add(checkBox5);
            Controls.Add(textBoxAnswer5);
            Controls.Add(checkBox4);
            Controls.Add(textBoxAnswer4);
            Controls.Add(addanswer);
            Controls.Add(checkBox3);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox);
            Controls.Add(textBoxImage);
            Controls.Add(textBoxAnswer3);
            Controls.Add(textBoxAnswer2);
            Controls.Add(textBoxAnswer1);
            Controls.Add(textBoxQuestion);
            Controls.Add(labelNumber);
            Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(5, 6, 5, 6);
            Name = "TeacherForm";
            Text = "TeacherForm";
            FormClosed += TeacherForm_FormClosed;
            Load += TeacherForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelNumber;
        private TextBox textBoxQuestion;
        private TextBox textBoxAnswer3;
        private TextBox textBoxImage;
        private PictureBox pictureBox;
        private Button button1;
        private Button button2;
        private Button button3;
        private FileSystemWatcher fileSystemWatcher1;
        private Button button4;
        private Button button5;
        private Button button6;
        private TextBox textBoxAnswer2;
        private TextBox textBoxAnswer1;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Button addanswer;
        private CheckBox checkBox6;
        private TextBox textBoxAnswer6;
        private CheckBox checkBox5;
        private TextBox textBoxAnswer5;
        private CheckBox checkBox4;
        private TextBox textBoxAnswer4;
        private Button button7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button DeleteImage;
    }
}