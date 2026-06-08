namespace WinFormsApp1.employee
{
    partial class EditEmpForm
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
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            editBtn = new Button();
            depComboBox = new ComboBox();
            fnameTBox = new TextBox();
            snameTBox = new TextBox();
            nameTBox = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(64, 304);
            label5.Name = "label5";
            label5.Size = new Size(57, 21);
            label5.TabIndex = 20;
            label5.Text = "Отдел:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(64, 251);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 19;
            label4.Text = "Отчество:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(64, 197);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.TabIndex = 18;
            label3.Text = "Фамилия:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(64, 140);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 17;
            label2.Text = "Имя:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(64, 45);
            label1.Name = "label1";
            label1.Size = new Size(274, 28);
            label1.TabIndex = 16;
            label1.Text = "Редактирование сотрудника";
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(206, 351);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(132, 33);
            editBtn.TabIndex = 15;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // depComboBox
            // 
            depComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            depComboBox.Font = new Font("Segoe UI", 12F);
            depComboBox.FormattingEnabled = true;
            depComboBox.Location = new Point(162, 301);
            depComboBox.Name = "depComboBox";
            depComboBox.Size = new Size(176, 29);
            depComboBox.TabIndex = 14;
            // 
            // fnameTBox
            // 
            fnameTBox.Font = new Font("Segoe UI", 12F);
            fnameTBox.Location = new Point(162, 248);
            fnameTBox.Name = "fnameTBox";
            fnameTBox.Size = new Size(176, 29);
            fnameTBox.TabIndex = 13;
            // 
            // snameTBox
            // 
            snameTBox.Font = new Font("Segoe UI", 12F);
            snameTBox.Location = new Point(162, 194);
            snameTBox.Name = "snameTBox";
            snameTBox.Size = new Size(176, 29);
            snameTBox.TabIndex = 12;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(162, 137);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(176, 29);
            nameTBox.TabIndex = 11;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(64, 351);
            button1.Name = "button1";
            button1.Size = new Size(132, 33);
            button1.TabIndex = 21;
            button1.Text = "Сброс";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Clear_Click;
            // 
            // EditEmpForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 450);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(editBtn);
            Controls.Add(depComboBox);
            Controls.Add(fnameTBox);
            Controls.Add(snameTBox);
            Controls.Add(nameTBox);
            Name = "EditEmpForm";
            Text = "EditEmpForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button editBtn;
        private ComboBox depComboBox;
        private TextBox fnameTBox;
        private TextBox snameTBox;
        private TextBox nameTBox;
        private Button button1;
    }
}