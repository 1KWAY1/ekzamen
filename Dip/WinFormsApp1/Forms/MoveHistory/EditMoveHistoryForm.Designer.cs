namespace WinFormsApp1.MoveHistory
{
    partial class EditMoveHistoryForm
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
            empComboBox = new ComboBox();
            equipComboBox = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            addBtn = new Button();
            descriptionTBox = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Segoe UI", 12F);
            dateLabel.Location = new Point(168, 252);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(42, 21);
            dateLabel.TabIndex = 33;
            dateLabel.Text = "дата";
            // 
            // empComboBox
            // 
            empComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            empComboBox.Font = new Font("Segoe UI", 12F);
            empComboBox.FormattingEnabled = true;
            empComboBox.Location = new Point(168, 142);
            empComboBox.Name = "empComboBox";
            empComboBox.Size = new Size(303, 29);
            empComboBox.TabIndex = 32;
            // 
            // equipComboBox
            // 
            equipComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            equipComboBox.Font = new Font("Segoe UI", 12F);
            equipComboBox.FormattingEnabled = true;
            equipComboBox.Location = new Point(168, 85);
            equipComboBox.Name = "equipComboBox";
            equipComboBox.Size = new Size(303, 29);
            equipComboBox.TabIndex = 31;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(60, 252);
            label5.Name = "label5";
            label5.Size = new Size(47, 21);
            label5.TabIndex = 30;
            label5.Text = "Дата:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(42, 199);
            label4.Name = "label4";
            label4.Size = new Size(112, 21);
            label4.TabIndex = 29;
            label4.Text = "Комментарий:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(42, 145);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 28;
            label3.Text = "Сотрудник:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(42, 88);
            label2.Name = "label2";
            label2.Size = new Size(120, 21);
            label2.TabIndex = 27;
            label2.Text = "Оборудование:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(134, 31);
            label1.Name = "label1";
            label1.Size = new Size(259, 28);
            label1.TabIndex = 26;
            label1.Text = "Добавление перемещения";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(168, 296);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(138, 33);
            addBtn.TabIndex = 25;
            addBtn.Text = "Сброс";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Clear_Click;
            // 
            // descriptionTBox
            // 
            descriptionTBox.Font = new Font("Segoe UI", 12F);
            descriptionTBox.Location = new Point(168, 196);
            descriptionTBox.Name = "descriptionTBox";
            descriptionTBox.Size = new Size(303, 29);
            descriptionTBox.TabIndex = 24;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(333, 296);
            button1.Name = "button1";
            button1.Size = new Size(138, 33);
            button1.TabIndex = 34;
            button1.Text = "Редактировать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Edit_Click;
            // 
            // EditMoveHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 359);
            Controls.Add(button1);
            Controls.Add(dateLabel);
            Controls.Add(empComboBox);
            Controls.Add(equipComboBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(descriptionTBox);
            Name = "EditMoveHistoryForm";
            Text = "EditMoveHistoryForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label dateLabel;
        private ComboBox empComboBox;
        private ComboBox equipComboBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button addBtn;
        private TextBox descriptionTBox;
        private Button button1;
    }
}