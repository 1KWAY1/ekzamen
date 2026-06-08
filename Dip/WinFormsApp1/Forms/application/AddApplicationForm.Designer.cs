namespace WinFormsApp1.application
{
    partial class AddApplicationForm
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            addBtn = new Button();
            descTBox = new TextBox();
            topicTBox = new TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(42, 133);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 18;
            label3.Text = "Описание:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(42, 76);
            label2.Name = "label2";
            label2.Size = new Size(48, 21);
            label2.TabIndex = 17;
            label2.Text = "Тема:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(150, 17);
            label1.Name = "label1";
            label1.Size = new Size(134, 28);
            label1.TabIndex = 16;
            label1.Text = "Новая заявка";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(164, 258);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 15;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // descTBox
            // 
            descTBox.Font = new Font("Segoe UI", 12F);
            descTBox.Location = new Point(150, 130);
            descTBox.Multiline = true;
            descTBox.Name = "descTBox";
            descTBox.Size = new Size(253, 111);
            descTBox.TabIndex = 12;
            // 
            // topicTBox
            // 
            topicTBox.Font = new Font("Segoe UI", 12F);
            topicTBox.Location = new Point(150, 73);
            topicTBox.Name = "topicTBox";
            topicTBox.Size = new Size(253, 29);
            topicTBox.TabIndex = 11;
            // 
            // AddApplicationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 309);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(descTBox);
            Controls.Add(topicTBox);
            Name = "AddApplicationForm";
            Text = "AddApplicationForm";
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
        private TextBox fnameTBox;
        private TextBox snameTBox;
        private TextBox topicTBox;
        private TextBox descTBox;
    }
}