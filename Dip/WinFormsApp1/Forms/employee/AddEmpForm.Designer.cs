namespace WinFormsApp1.employee
{
    partial class AddEmpForm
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
            nameTBox = new TextBox();
            snameTBox = new TextBox();
            fnameTBox = new TextBox();
            depComboBox = new ComboBox();
            addBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(207, 130);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(176, 29);
            nameTBox.TabIndex = 0;
            // 
            // snameTBox
            // 
            snameTBox.Font = new Font("Segoe UI", 12F);
            snameTBox.Location = new Point(207, 187);
            snameTBox.Name = "snameTBox";
            snameTBox.Size = new Size(176, 29);
            snameTBox.TabIndex = 1;
            // 
            // fnameTBox
            // 
            fnameTBox.Font = new Font("Segoe UI", 12F);
            fnameTBox.Location = new Point(207, 241);
            fnameTBox.Name = "fnameTBox";
            fnameTBox.Size = new Size(176, 29);
            fnameTBox.TabIndex = 2;
            // 
            // depComboBox
            // 
            depComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            depComboBox.Font = new Font("Segoe UI", 12F);
            depComboBox.FormattingEnabled = true;
            depComboBox.Location = new Point(207, 294);
            depComboBox.Name = "depComboBox";
            depComboBox.Size = new Size(176, 29);
            depComboBox.TabIndex = 3;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(182, 350);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 5;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(133, 40);
            label1.Name = "label1";
            label1.Size = new Size(250, 28);
            label1.TabIndex = 6;
            label1.Text = "Добавление сотрудников";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(99, 133);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 7;
            label2.Text = "Имя:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(99, 190);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.TabIndex = 8;
            label3.Text = "Фамилия:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(99, 244);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 9;
            label4.Text = "Отчество:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(99, 297);
            label5.Name = "label5";
            label5.Size = new Size(57, 21);
            label5.TabIndex = 10;
            label5.Text = "Отдел:";
            // 
            // AddEmpForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(depComboBox);
            Controls.Add(fnameTBox);
            Controls.Add(snameTBox);
            Controls.Add(nameTBox);
            Name = "AddEmpForm";
            Text = "AddEmpForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox nameTBox;
        private TextBox snameTBox;
        private TextBox fnameTBox;
        private ComboBox depComboBox;
        private ComboBox workshopComboBox;
        private Button addBtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}