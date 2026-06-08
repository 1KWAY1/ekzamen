namespace WinFormsApp1.typeOfEquip
{
    partial class AddTypeForm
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
            descriptionTBox = new TextBox();
            nameTBox = new TextBox();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(53, 170);
            label4.Name = "label4";
            label4.Size = new Size(84, 21);
            label4.TabIndex = 35;
            label4.Text = "Описание:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(53, 116);
            label3.Name = "label3";
            label3.Size = new Size(81, 21);
            label3.TabIndex = 34;
            label3.Text = "Название:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(102, 36);
            label1.Name = "label1";
            label1.Size = new Size(314, 28);
            label1.TabIndex = 33;
            label1.Text = "Добавление типа оборудования";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(207, 235);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 32;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // descriptionTBox
            // 
            descriptionTBox.Font = new Font("Segoe UI", 12F);
            descriptionTBox.Location = new Point(143, 167);
            descriptionTBox.Name = "descriptionTBox";
            descriptionTBox.Size = new Size(313, 29);
            descriptionTBox.TabIndex = 31;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(143, 113);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 30;
            // 
            // AddTypeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 296);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(descriptionTBox);
            Controls.Add(nameTBox);
            Name = "AddTypeForm";
            Text = "AddTypeForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label1;
        private Button addBtn;
        private TextBox descriptionTBox;
        private TextBox nameTBox;
    }
}