namespace WinFormsApp1.equipment
{
    partial class EditEquipmentForm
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
            dateLabel = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            nameTBox = new TextBox();
            typeComboBox = new ComboBox();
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
            button1 = new Button();
            SuspendLayout();
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Segoe UI", 12F);
            dateLabel.Location = new Point(181, 403);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(44, 21);
            dateLabel.TabIndex = 42;
            dateLabel.Text = "Дата";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(120, 403);
            label8.Name = "label8";
            label8.Size = new Size(47, 21);
            label8.TabIndex = 41;
            label8.Text = "Дата:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(86, 358);
            label7.Name = "label7";
            label7.Size = new Size(81, 21);
            label7.TabIndex = 40;
            label7.Text = "Название:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(128, 84);
            label6.Name = "label6";
            label6.Size = new Size(39, 21);
            label6.TabIndex = 39;
            label6.Text = "Тип:";
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(181, 355);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(176, 29);
            nameTBox.TabIndex = 38;
            // 
            // typeComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.Font = new Font("Segoe UI", 12F);
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Location = new Point(181, 81);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(176, 29);
            typeComboBox.TabIndex = 37;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(107, 304);
            label5.Name = "label5";
            label5.Size = new Size(60, 21);
            label5.TabIndex = 36;
            label5.Text = "Статус:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(98, 251);
            label4.Name = "label4";
            label4.Size = new Size(69, 21);
            label4.TabIndex = 35;
            label4.Text = "Модель:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(83, 197);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 34;
            label3.Text = "Описание:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(30, 140);
            label2.Name = "label2";
            label2.Size = new Size(137, 21);
            label2.TabIndex = 33;
            label2.Text = "Серийный номер:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(53, 25);
            label1.Name = "label1";
            label1.Size = new Size(304, 28);
            label1.TabIndex = 32;
            label1.Text = "Редактирование оборудования";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(200, 452);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(157, 33);
            addBtn.TabIndex = 31;
            addBtn.Text = "Редактировать";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Edit_Click;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.Font = new Font("Segoe UI", 12F);
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Location = new Point(181, 301);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(176, 29);
            statusComboBox.TabIndex = 30;
            // 
            // modelTBox
            // 
            modelTBox.Font = new Font("Segoe UI", 12F);
            modelTBox.Location = new Point(181, 248);
            modelTBox.Name = "modelTBox";
            modelTBox.Size = new Size(176, 29);
            modelTBox.TabIndex = 29;
            // 
            // descTBox
            // 
            descTBox.Font = new Font("Segoe UI", 12F);
            descTBox.Location = new Point(181, 194);
            descTBox.Name = "descTBox";
            descTBox.Size = new Size(176, 29);
            descTBox.TabIndex = 28;
            // 
            // serTBox
            // 
            serTBox.Font = new Font("Segoe UI", 12F);
            serTBox.Location = new Point(181, 137);
            serTBox.Name = "serTBox";
            serTBox.Size = new Size(176, 29);
            serTBox.TabIndex = 27;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(30, 452);
            button1.Name = "button1";
            button1.Size = new Size(157, 33);
            button1.TabIndex = 43;
            button1.Text = "Сброс";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Clear_Click;
            // 
            // EditEquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(394, 512);
            Controls.Add(button1);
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
            Name = "EditEquipmentForm";
            Text = "EditEquipmentForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label dateLabel;
        private Label label8;
        private Label label7;
        private Label label6;
        private TextBox nameTBox;
        private ComboBox typeComboBox;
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
        private Button button1;
    }
}