namespace WinFormsApp1.employee
{
    partial class AboutEmpForm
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
            nameLabel = new Label();
            sNameLabel = new Label();
            fNameLabel = new Label();
            depLabel = new Label();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(82, 299);
            label5.Name = "label5";
            label5.Size = new Size(57, 21);
            label5.TabIndex = 20;
            label5.Text = "Отдел:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(82, 246);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 19;
            label4.Text = "Отчество:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(82, 192);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.TabIndex = 18;
            label3.Text = "Фамилия:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(82, 135);
            label2.Name = "label2";
            label2.Size = new Size(44, 21);
            label2.TabIndex = 17;
            label2.Text = "Имя:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(82, 65);
            label1.Name = "label1";
            label1.Size = new Size(188, 28);
            label1.TabIndex = 16;
            label1.Text = "Детали сотрудника";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 12F);
            nameLabel.Location = new Point(191, 135);
            nameLabel.MaximumSize = new Size(200, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(52, 21);
            nameLabel.TabIndex = 21;
            nameLabel.Text = "label6";
            // 
            // sNameLabel
            // 
            sNameLabel.AutoSize = true;
            sNameLabel.Font = new Font("Segoe UI", 12F);
            sNameLabel.Location = new Point(191, 192);
            sNameLabel.Name = "sNameLabel";
            sNameLabel.Size = new Size(52, 21);
            sNameLabel.TabIndex = 22;
            sNameLabel.Text = "label7";
            // 
            // fNameLabel
            // 
            fNameLabel.AutoSize = true;
            fNameLabel.Font = new Font("Segoe UI", 12F);
            fNameLabel.Location = new Point(191, 246);
            fNameLabel.Name = "fNameLabel";
            fNameLabel.Size = new Size(52, 21);
            fNameLabel.TabIndex = 23;
            fNameLabel.Text = "label8";
            // 
            // depLabel
            // 
            depLabel.AutoSize = true;
            depLabel.Font = new Font("Segoe UI", 12F);
            depLabel.Location = new Point(191, 299);
            depLabel.Name = "depLabel";
            depLabel.Size = new Size(52, 21);
            depLabel.TabIndex = 24;
            depLabel.Text = "label9";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(418, 135);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(747, 185);
            dataGridView1.TabIndex = 25;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F);
            label6.Location = new Point(651, 65);
            label6.Name = "label6";
            label6.Size = new Size(285, 28);
            label6.TabIndex = 26;
            label6.Text = "Закрепленное оборудование";
            // 
            // AboutEmpForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1215, 450);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            Controls.Add(depLabel);
            Controls.Add(fNameLabel);
            Controls.Add(sNameLabel);
            Controls.Add(nameLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AboutEmpForm";
            Text = "AboutEmpForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label nameLabel;
        private Label sNameLabel;
        private Label fNameLabel;
        private Label depLabel;
        private DataGridView dataGridView1;
        private Label label6;
    }
}