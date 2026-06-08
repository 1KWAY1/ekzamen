namespace WinFormsApp1.authorization
{
    partial class EditAuthForm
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
            editBtn = new Button();
            postComboBox = new ComboBox();
            pswdTBox = new TextBox();
            logTBox = new TextBox();
            fullNameLabel = new Label();
            clearBtn = new Button();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(43, 297);
            label5.Name = "label5";
            label5.Size = new Size(93, 21);
            label5.TabIndex = 30;
            label5.Text = "Должность:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(43, 244);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 29;
            label4.Text = "Пароль:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(43, 190);
            label3.Name = "label3";
            label3.Size = new Size(57, 21);
            label3.TabIndex = 28;
            label3.Text = "Логин:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(43, 133);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 27;
            label2.Text = "Сотрудник:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(151, 49);
            label1.Name = "label1";
            label1.Size = new Size(288, 28);
            label1.TabIndex = 26;
            label1.Text = "Редактирование авторизации";
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(332, 357);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(132, 33);
            editBtn.TabIndex = 25;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // postComboBox
            // 
            postComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            postComboBox.Font = new Font("Segoe UI", 12F);
            postComboBox.FormattingEnabled = true;
            postComboBox.Location = new Point(151, 294);
            postComboBox.Name = "postComboBox";
            postComboBox.Size = new Size(313, 29);
            postComboBox.TabIndex = 24;
            // 
            // pswdTBox
            // 
            pswdTBox.Font = new Font("Segoe UI", 12F);
            pswdTBox.Location = new Point(151, 241);
            pswdTBox.Name = "pswdTBox";
            pswdTBox.Size = new Size(313, 29);
            pswdTBox.TabIndex = 23;
            // 
            // logTBox
            // 
            logTBox.Font = new Font("Segoe UI", 12F);
            logTBox.Location = new Point(151, 187);
            logTBox.Name = "logTBox";
            logTBox.Size = new Size(313, 29);
            logTBox.TabIndex = 22;
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.Font = new Font("Segoe UI", 12F);
            fullNameLabel.Location = new Point(151, 133);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(52, 21);
            fullNameLabel.TabIndex = 31;
            fullNameLabel.Text = "label6";
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(151, 357);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(132, 33);
            clearBtn.TabIndex = 32;
            clearBtn.Text = "Сброс";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // EditAuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(549, 450);
            Controls.Add(clearBtn);
            Controls.Add(fullNameLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(editBtn);
            Controls.Add(postComboBox);
            Controls.Add(pswdTBox);
            Controls.Add(logTBox);
            Name = "EditAuthForm";
            Text = "EditAuthForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button editBtn;
        private ComboBox postComboBox;
        private TextBox pswdTBox;
        private TextBox logTBox;
        private Label fullNameLabel;
        private Button clearBtn;
    }
}