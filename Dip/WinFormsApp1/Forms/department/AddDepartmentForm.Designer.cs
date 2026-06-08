namespace WinFormsApp1.department
{
    partial class AddDepartmentForm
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
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            addBtn = new Button();
            workshopTBox = new TextBox();
            nameTBox = new TextBox();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(55, 187);
            label4.Name = "label4";
            label4.Size = new Size(98, 21);
            label4.TabIndex = 29;
            label4.Text = "Номер цеха:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(55, 133);
            label3.Name = "label3";
            label3.Size = new Size(44, 21);
            label3.TabIndex = 28;
            label3.Text = "Имя:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(192, 52);
            label1.Name = "label1";
            label1.Size = new Size(193, 28);
            label1.TabIndex = 26;
            label1.Text = "Добавление отдела";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(227, 252);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 25;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // workshopTBox
            // 
            workshopTBox.Font = new Font("Segoe UI", 12F);
            workshopTBox.Location = new Point(163, 184);
            workshopTBox.Name = "workshopTBox";
            workshopTBox.Size = new Size(313, 29);
            workshopTBox.TabIndex = 23;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(163, 130);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 22;
            // 
            // AddDepartmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 339);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(workshopTBox);
            Controls.Add(nameTBox);
            Name = "AddDepartmentForm";
            Text = "AddDepartmentForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private Label label3;
        private Label label1;
        private Button addBtn;
        private TextBox workshopTBox;
        private TextBox nameTBox;
    }
}