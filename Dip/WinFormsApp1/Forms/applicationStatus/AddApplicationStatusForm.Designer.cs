namespace WinFormsApp1.applicationStatus
{
    partial class AddApplicationStatusForm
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
            label1 = new Label();
            addBtn = new Button();
            nameTBox = new TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(21, 109);
            label3.Name = "label3";
            label3.Size = new Size(81, 21);
            label3.TabIndex = 34;
            label3.Text = "Название:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(114, 35);
            label1.Name = "label1";
            label1.Size = new Size(262, 28);
            label1.TabIndex = 33;
            label1.Text = "Добавление статуса заявки";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(190, 159);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 32;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(129, 106);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 30;
            // 
            // AddApplicationStatusForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 225);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(nameTBox);
            Name = "AddApplicationStatusForm";
            Text = "AddApplicationStatusForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label1;
        private Button addBtn;
        private TextBox nameTBox;
    }
}