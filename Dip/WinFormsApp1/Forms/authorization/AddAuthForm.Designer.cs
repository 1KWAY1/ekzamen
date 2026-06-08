namespace WinFormsApp1.authorization
{
    partial class AddAuthForm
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
            addBtn = new Button();
            postComboBox = new ComboBox();
            pswdTBox = new TextBox();
            logTBox = new TextBox();
            fullNameComboBox = new ComboBox();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(58, 301);
            label5.Name = "label5";
            label5.Size = new Size(93, 21);
            label5.TabIndex = 20;
            label5.Text = "Должность:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(58, 248);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 19;
            label4.Text = "Пароль:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(58, 194);
            label3.Name = "label3";
            label3.Size = new Size(57, 21);
            label3.TabIndex = 18;
            label3.Text = "Логин:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(58, 137);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 17;
            label2.Text = "Сотрудник:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(166, 53);
            label1.Name = "label1";
            label1.Size = new Size(251, 28);
            label1.TabIndex = 16;
            label1.Text = "Добавление авторизации";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(229, 360);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 15;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // postComboBox
            // 
            postComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            postComboBox.Font = new Font("Segoe UI", 12F);
            postComboBox.FormattingEnabled = true;
            postComboBox.Location = new Point(166, 298);
            postComboBox.Name = "postComboBox";
            postComboBox.Size = new Size(313, 29);
            postComboBox.TabIndex = 14;
            // 
            // pswdTBox
            // 
            pswdTBox.Font = new Font("Segoe UI", 12F);
            pswdTBox.Location = new Point(166, 245);
            pswdTBox.Name = "pswdTBox";
            pswdTBox.Size = new Size(313, 29);
            pswdTBox.TabIndex = 13;
            // 
            // logTBox
            // 
            logTBox.Font = new Font("Segoe UI", 12F);
            logTBox.Location = new Point(166, 191);
            logTBox.Name = "logTBox";
            logTBox.Size = new Size(313, 29);
            logTBox.TabIndex = 12;
            // 
            // fullNameComboBox
            // 
            fullNameComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            fullNameComboBox.Font = new Font("Segoe UI", 12F);
            fullNameComboBox.FormattingEnabled = true;
            fullNameComboBox.Location = new Point(166, 134);
            fullNameComboBox.Name = "fullNameComboBox";
            fullNameComboBox.Size = new Size(313, 29);
            fullNameComboBox.TabIndex = 21;
            // 
            // AddAuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(541, 450);
            Controls.Add(fullNameComboBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(postComboBox);
            Controls.Add(pswdTBox);
            Controls.Add(logTBox);
            Name = "AddAuthForm";
            Text = "AddAuthForm";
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
        private Button addBtn;
        private ComboBox postComboBox;
        private TextBox pswdTBox;
        private TextBox logTBox;
        private ComboBox fullNameComboBox;
    }
}