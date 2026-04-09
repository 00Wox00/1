namespace учебная_практика3
{
    partial class ThemeManagerForm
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
            listBox1 = new ListBox();
            button1 = new Button();
            Addbt = new Button();
            textBox1 = new TextBox();
            Deletebt = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(24, 26);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(468, 329);
            listBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(653, 300);
            button1.Name = "button1";
            button1.Size = new Size(149, 55);
            button1.TabIndex = 1;
            button1.Text = "Выбрать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Addbt
            // 
            Addbt.Location = new Point(498, 87);
            Addbt.Name = "Addbt";
            Addbt.Size = new Size(149, 55);
            Addbt.TabIndex = 2;
            Addbt.Text = "Добавить";
            Addbt.UseVisualStyleBackColor = true;
            Addbt.Click += Addbt_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(498, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Введите название нового теста";
            textBox1.Size = new Size(304, 55);
            textBox1.TabIndex = 3;
            // 
            // Deletebt
            // 
            Deletebt.Location = new Point(653, 87);
            Deletebt.Name = "Deletebt";
            Deletebt.Size = new Size(149, 55);
            Deletebt.TabIndex = 4;
            Deletebt.Text = "Удалить";
            Deletebt.UseVisualStyleBackColor = true;
            Deletebt.Click += Deletebt_Click;
            // 
            // ThemeManagerForm
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(809, 377);
            Controls.Add(Deletebt);
            Controls.Add(textBox1);
            Controls.Add(Addbt);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(5);
            Name = "ThemeManagerForm";
            Text = "ThemeManagerForm";
            Load += ThemeManagerForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Button button1;
        private Button Addbt;
        private TextBox textBox1;
        private Button Deletebt;
    }
}