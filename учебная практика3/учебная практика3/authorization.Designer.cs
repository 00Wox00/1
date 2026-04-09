namespace учебная_практика3
{
    partial class authorization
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            check = new Button();
            password = new TextBox();
            label3 = new Label();
            Student = new RadioButton();
            Teacher = new RadioButton();
            gruptb = new TextBox();
            surenamelb = new Label();
            surenametb = new TextBox();
            gruplb = new Label();
            nametb = new TextBox();
            namelb = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            label4 = new Label();
            listBox1 = new ListBox();
            dataGridView1 = new DataGridView();
            surename = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            group = new DataGridViewTextBoxColumn();
            bal = new DataGridViewTextBoxColumn();
            bal2 = new DataGridViewTextBoxColumn();
            procent = new DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1303, 590);
            tabControl1.TabIndex = 15;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(check);
            tabPage1.Controls.Add(password);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(Student);
            tabPage1.Controls.Add(Teacher);
            tabPage1.Controls.Add(gruptb);
            tabPage1.Controls.Add(surenamelb);
            tabPage1.Controls.Add(surenametb);
            tabPage1.Controls.Add(gruplb);
            tabPage1.Controls.Add(nametb);
            tabPage1.Controls.Add(namelb);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 35);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1295, 551);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // check
            // 
            check.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            check.Location = new Point(566, 261);
            check.Name = "check";
            check.Size = new Size(154, 43);
            check.TabIndex = 27;
            check.Text = "Проверить";
            check.UseVisualStyleBackColor = true;
            check.Click += check_Click;
            // 
            // password
            // 
            password.Location = new Point(595, 224);
            password.Name = "password";
            password.Size = new Size(100, 34);
            password.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(566, 192);
            label3.Name = "label3";
            label3.Size = new Size(172, 29);
            label3.TabIndex = 25;
            label3.Text = "Введите пароль";
            // 
            // Student
            // 
            Student.AutoSize = true;
            Student.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Student.Location = new Point(265, 89);
            Student.Name = "Student";
            Student.Size = new Size(101, 33);
            Student.TabIndex = 24;
            Student.Text = "Ученик";
            Student.UseVisualStyleBackColor = true;
            Student.CheckedChanged += Student_CheckedChanged_1;
            // 
            // Teacher
            // 
            Teacher.AutoSize = true;
            Teacher.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Teacher.Location = new Point(65, 89);
            Teacher.Name = "Teacher";
            Teacher.Size = new Size(113, 33);
            Teacher.TabIndex = 23;
            Teacher.Text = "Учитель";
            Teacher.UseVisualStyleBackColor = true;
            Teacher.CheckedChanged += Teacher_CheckedChanged;
            // 
            // gruptb
            // 
            gruptb.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            gruptb.Location = new Point(540, 401);
            gruptb.Name = "gruptb";
            gruptb.Size = new Size(203, 38);
            gruptb.TabIndex = 22;
            // 
            // surenamelb
            // 
            surenamelb.AutoSize = true;
            surenamelb.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            surenamelb.Location = new Point(588, 261);
            surenamelb.Name = "surenamelb";
            surenamelb.Size = new Size(107, 30);
            surenamelb.TabIndex = 21;
            surenamelb.Text = "Фамилия";
            // 
            // surenametb
            // 
            surenametb.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            surenametb.Location = new Point(540, 294);
            surenametb.Name = "surenametb";
            surenametb.Size = new Size(203, 38);
            surenametb.TabIndex = 20;
            // 
            // gruplb
            // 
            gruplb.AutoSize = true;
            gruplb.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            gruplb.Location = new Point(597, 368);
            gruplb.Name = "gruplb";
            gruplb.Size = new Size(89, 30);
            gruplb.TabIndex = 19;
            gruplb.Text = "Группа";
            // 
            // nametb
            // 
            nametb.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            nametb.Location = new Point(540, 188);
            nametb.Name = "nametb";
            nametb.Size = new Size(203, 38);
            nametb.TabIndex = 18;
            // 
            // namelb
            // 
            namelb.AutoSize = true;
            namelb.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            namelb.Location = new Point(616, 155);
            namelb.Name = "namelb";
            namelb.Size = new Size(56, 30);
            namelb.TabIndex = 17;
            namelb.Text = "Имя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(553, 89);
            label2.Name = "label2";
            label2.Size = new Size(185, 38);
            label2.TabIndex = 16;
            label2.Text = "Авторизация";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(65, 53);
            label1.Name = "label1";
            label1.Size = new Size(301, 33);
            label1.TabIndex = 15;
            label1.Text = "Вы учитель или ученик?";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(listBox1);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Location = new Point(4, 35);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1295, 551);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(650, 6);
            label4.Name = "label4";
            label4.Size = new Size(386, 26);
            label4.TabIndex = 2;
            label4.Text = "Выберите какой тест хотите посмотреть:";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 26;
            listBox1.Location = new Point(650, 35);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(639, 498);
            listBox1.TabIndex = 1;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonFace;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { surename, name, group, bal, bal2, procent });
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(644, 533);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // surename
            // 
            surename.HeaderText = "Фамилия";
            surename.MinimumWidth = 10;
            surename.Name = "surename";
            surename.ReadOnly = true;
            // 
            // name
            // 
            name.HeaderText = "Имя";
            name.MinimumWidth = 10;
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // group
            // 
            group.HeaderText = "Группа";
            group.Name = "group";
            group.ReadOnly = true;
            // 
            // bal
            // 
            bal.HeaderText = "Балл";
            bal.Name = "bal";
            bal.ReadOnly = true;
            // 
            // bal2
            // 
            bal2.HeaderText = "Из";
            bal2.Name = "bal2";
            bal2.ReadOnly = true;
            // 
            // procent
            // 
            procent.HeaderText = "Процент%";
            procent.Name = "procent";
            procent.ReadOnly = true;
            // 
            // authorization
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1303, 590);
            Controls.Add(tabControl1);
            Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "authorization";
            Text = "authorization";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Button check;
        private TextBox password;
        private Label label3;
        private RadioButton Student;
        private RadioButton Teacher;
        private TextBox gruptb;
        private Label surenamelb;
        private TextBox surenametb;
        private Label gruplb;
        private TextBox nametb;
        private Label namelb;
        private Label label2;
        private Label label1;
        private TabPage tabPage2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn surename;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn group;
        private DataGridViewTextBoxColumn bal;
        private DataGridViewTextBoxColumn bal2;
        private DataGridViewTextBoxColumn procent;
        private Label label4;
        private ListBox listBox1;
    }
}