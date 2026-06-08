namespace WinFormsApp1.application
{
    partial class ApplicationForm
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
            applicationListBox = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            mainLabel = new Label();
            label7 = new Label();
            topicLabel = new Label();
            descLabel = new Label();
            empLabel = new Label();
            dateLabel = new Label();
            depLabel = new Label();
            statusCBox = new ComboBox();
            addBtn = new Button();
            printBtn = new Button();
            SuspendLayout();
            // 
            // applicationListBox
            // 
            applicationListBox.DrawMode = DrawMode.OwnerDrawFixed;
            applicationListBox.Font = new Font("Segoe UI", 12F);
            applicationListBox.FormattingEnabled = true;
            applicationListBox.ItemHeight = 30;
            applicationListBox.Location = new Point(12, 17);
            applicationListBox.Name = "applicationListBox";
            applicationListBox.Size = new Size(289, 424);
            applicationListBox.TabIndex = 0;
            applicationListBox.DrawItem += ApplicationListBox_DrawItem;
            applicationListBox.SelectedIndexChanged += indexChangedLBox;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(307, 390);
            label1.Name = "label1";
            label1.Size = new Size(47, 21);
            label1.TabIndex = 1;
            label1.Text = "Дата:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(307, 276);
            label2.Name = "label2";
            label2.Size = new Size(60, 21);
            label2.TabIndex = 2;
            label2.Text = "Статус:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(307, 72);
            label3.Name = "label3";
            label3.Size = new Size(48, 21);
            label3.TabIndex = 3;
            label3.Text = "Тема:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(307, 314);
            label4.Name = "label4";
            label4.Size = new Size(91, 21);
            label4.TabIndex = 4;
            label4.Text = "Сотрудник:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(307, 123);
            label5.Name = "label5";
            label5.Size = new Size(84, 21);
            label5.TabIndex = 5;
            label5.Text = "Описание:";
            // 
            // mainLabel
            // 
            mainLabel.AutoSize = true;
            mainLabel.Font = new Font("Segoe UI", 15F);
            mainLabel.Location = new Point(528, 21);
            mainLabel.Name = "mainLabel";
            mainLabel.Size = new Size(76, 28);
            mainLabel.TabIndex = 6;
            mainLabel.Text = "Заявки";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(307, 352);
            label7.Name = "label7";
            label7.Size = new Size(40, 21);
            label7.TabIndex = 7;
            label7.Text = "Цех:";
            // 
            // topicLabel
            // 
            topicLabel.AutoSize = true;
            topicLabel.Font = new Font("Segoe UI", 12F);
            topicLabel.Location = new Point(361, 72);
            topicLabel.Name = "topicLabel";
            topicLabel.Size = new Size(0, 21);
            topicLabel.TabIndex = 8;
            // 
            // descLabel
            // 
            descLabel.Font = new Font("Segoe UI", 12F);
            descLabel.Location = new Point(397, 123);
            descLabel.Name = "descLabel";
            descLabel.Size = new Size(391, 134);
            descLabel.TabIndex = 9;
            // 
            // empLabel
            // 
            empLabel.AutoSize = true;
            empLabel.Font = new Font("Segoe UI", 12F);
            empLabel.Location = new Point(404, 314);
            empLabel.Name = "empLabel";
            empLabel.Size = new Size(0, 21);
            empLabel.TabIndex = 11;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Segoe UI", 12F);
            dateLabel.Location = new Point(360, 390);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(0, 21);
            dateLabel.TabIndex = 12;
            // 
            // depLabel
            // 
            depLabel.AutoSize = true;
            depLabel.Font = new Font("Segoe UI", 12F);
            depLabel.Location = new Point(353, 352);
            depLabel.Name = "depLabel";
            depLabel.Size = new Size(0, 21);
            depLabel.TabIndex = 13;
            // 
            // statusCBox
            // 
            statusCBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCBox.Font = new Font("Segoe UI", 12F);
            statusCBox.FormattingEnabled = true;
            statusCBox.Location = new Point(373, 273);
            statusCBox.Name = "statusCBox";
            statusCBox.Size = new Size(188, 29);
            statusCBox.TabIndex = 14;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(404, 417);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(166, 33);
            addBtn.TabIndex = 15;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Add_Click;
            // 
            // printBtn
            // 
            printBtn.Font = new Font("Segoe UI", 12F);
            printBtn.Location = new Point(576, 417);
            printBtn.Name = "printBtn";
            printBtn.Size = new Size(166, 33);
            printBtn.TabIndex = 16;
            printBtn.Text = "Печать";
            printBtn.UseVisualStyleBackColor = true;
            printBtn.Click += btnExport_Click;
            // 
            // ApplicationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 462);
            Controls.Add(printBtn);
            Controls.Add(addBtn);
            Controls.Add(statusCBox);
            Controls.Add(depLabel);
            Controls.Add(dateLabel);
            Controls.Add(empLabel);
            Controls.Add(descLabel);
            Controls.Add(topicLabel);
            Controls.Add(label7);
            Controls.Add(mainLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(applicationListBox);
            Name = "ApplicationForm";
            Text = "ApplicationForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox applicationListBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label mainLabel;
        private Label label7;
        private Label topicLabel;
        private Label descLabel;
        private Label empLabel;
        private Label dateLabel;
        private Label depLabel;
        private ComboBox statusCBox;
        private Button addBtn;
        private Button printBtn;
    }
}