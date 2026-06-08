namespace WinFormsApp1.equipment
{
    partial class AddEquipmentForm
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
            statusComboBox = new ComboBox();
            modelTBox = new TextBox();
            descTBox = new TextBox();
            serTBox = new TextBox();
            typeComboBox = new ComboBox();
            nameTBox = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            dateLabel = new Label();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(99, 313);
            label5.Name = "label5";
            label5.Size = new Size(60, 21);
            label5.TabIndex = 20;
            label5.Text = "Статус:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(90, 260);
            label4.Name = "label4";
            label4.Size = new Size(69, 21);
            label4.TabIndex = 19;
            label4.Text = "Модель:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(75, 206);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 18;
            label3.Text = "Описание:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(22, 149);
            label2.Name = "label2";
            label2.Size = new Size(137, 21);
            label2.TabIndex = 17;
            label2.Text = "Серийный номер:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(75, 31);
            label1.Name = "label1";
            label1.Size = new Size(267, 28);
            label1.TabIndex = 16;
            label1.Text = "Добавление оборудования";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(151, 462);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(103, 33);
            addBtn.TabIndex = 15;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += btnSave_Click;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.Font = new Font("Segoe UI", 12F);
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Location = new Point(173, 310);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(176, 29);
            statusComboBox.TabIndex = 14;
            // 
            // modelTBox
            // 
            modelTBox.Font = new Font("Segoe UI", 12F);
            modelTBox.Location = new Point(173, 257);
            modelTBox.Name = "modelTBox";
            modelTBox.Size = new Size(176, 29);
            modelTBox.TabIndex = 13;
            // 
            // descTBox
            // 
            descTBox.Font = new Font("Segoe UI", 12F);
            descTBox.Location = new Point(173, 203);
            descTBox.Name = "descTBox";
            descTBox.Size = new Size(176, 29);
            descTBox.TabIndex = 12;
            // 
            // serTBox
            // 
            serTBox.Font = new Font("Segoe UI", 12F);
            serTBox.Location = new Point(173, 146);
            serTBox.Name = "serTBox";
            serTBox.Size = new Size(176, 29);
            serTBox.TabIndex = 11;
            // 
            // typeComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.Font = new Font("Segoe UI", 12F);
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Location = new Point(173, 90);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(176, 29);
            typeComboBox.TabIndex = 21;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(173, 364);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(176, 29);
            nameTBox.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(120, 93);
            label6.Name = "label6";
            label6.Size = new Size(39, 21);
            label6.TabIndex = 23;
            label6.Text = "Тип:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(78, 367);
            label7.Name = "label7";
            label7.Size = new Size(81, 21);
            label7.TabIndex = 24;
            label7.Text = "Название:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(112, 412);
            label8.Name = "label8";
            label8.Size = new Size(47, 21);
            label8.TabIndex = 25;
            label8.Text = "Дата:";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Segoe UI", 12F);
            dateLabel.Location = new Point(173, 412);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(44, 21);
            dateLabel.TabIndex = 26;
            dateLabel.Text = "Дата";
            // 
            // AddEquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 531);
            Controls.Add(dateLabel);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(nameTBox);
            Controls.Add(typeComboBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(statusComboBox);
            Controls.Add(modelTBox);
            Controls.Add(descTBox);
            Controls.Add(serTBox);
            Name = "AddEquipmentForm";
            Text = "AddEquipmentForm";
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
        private ComboBox statusComboBox;
        private TextBox modelTBox;
        private TextBox descTBox;
        private TextBox serTBox;
        private ComboBox typeComboBox;
        private TextBox nameTBox;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label dateLabel;
    }
}