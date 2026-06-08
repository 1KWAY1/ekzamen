namespace WinFormsApp1.post
{
    partial class AddPostForm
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
            nameTBox = new TextBox();
            accessLvlcomboBox = new ComboBox();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(11, 166);
            label4.Name = "label4";
            label4.Size = new Size(134, 21);
            label4.TabIndex = 35;
            label4.Text = "Уровень доступа:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(52, 112);
            label3.Name = "label3";
            label3.Size = new Size(93, 21);
            label3.TabIndex = 34;
            label3.Text = "Должность:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(136, 39);
            label1.Name = "label1";
            label1.Size = new Size(233, 28);
            label1.TabIndex = 33;
            label1.Text = "Добавление должности";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(215, 231);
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
            nameTBox.Location = new Point(151, 109);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 30;
            // 
            // accessLvlcomboBox
            // 
            accessLvlcomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            accessLvlcomboBox.Font = new Font("Segoe UI", 12F);
            accessLvlcomboBox.FormattingEnabled = true;
            accessLvlcomboBox.Location = new Point(151, 163);
            accessLvlcomboBox.Name = "accessLvlcomboBox";
            accessLvlcomboBox.Size = new Size(121, 29);
            accessLvlcomboBox.TabIndex = 36;
            // 
            // AddPostForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(489, 293);
            Controls.Add(accessLvlcomboBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(addBtn);
            Controls.Add(nameTBox);
            Name = "AddPostForm";
            Text = "AddPostForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label1;
        private Button addBtn;
        private TextBox nameTBox;
        private ComboBox accessLvlcomboBox;
    }
}