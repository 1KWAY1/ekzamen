namespace WinFormsApp1.post
{
    partial class EditPostForm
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
            clearBtn = new Button();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            editBtn = new Button();
            nameTBox = new TextBox();
            accessLvlcomboBox = new ComboBox();
            SuspendLayout();
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(166, 217);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(132, 33);
            clearBtn.TabIndex = 50;
            clearBtn.Text = "Сброс";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(26, 167);
            label4.Name = "label4";
            label4.Size = new Size(134, 21);
            label4.TabIndex = 49;
            label4.Text = "Уровень доступа:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(67, 113);
            label3.Name = "label3";
            label3.Size = new Size(93, 21);
            label3.TabIndex = 48;
            label3.Text = "Должность:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(127, 43);
            label1.Name = "label1";
            label1.Size = new Size(270, 28);
            label1.TabIndex = 47;
            label1.Text = "Редактирование должности";
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(347, 217);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(132, 33);
            editBtn.TabIndex = 46;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(166, 110);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 44;
            // 
            // accessLvlcomboBox
            // 
            accessLvlcomboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            accessLvlcomboBox.Font = new Font("Segoe UI", 12F);
            accessLvlcomboBox.FormattingEnabled = true;
            accessLvlcomboBox.Location = new Point(166, 164);
            accessLvlcomboBox.Name = "accessLvlcomboBox";
            accessLvlcomboBox.Size = new Size(121, 29);
            accessLvlcomboBox.TabIndex = 51;
            // 
            // EditPostForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(511, 272);
            Controls.Add(accessLvlcomboBox);
            Controls.Add(clearBtn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(editBtn);
            Controls.Add(nameTBox);
            Name = "EditPostForm";
            Text = "EditPostForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button clearBtn;
        private Label label4;
        private Label label3;
        private Label label1;
        private Button editBtn;
        private TextBox nameTBox;
        private ComboBox accessLvlcomboBox;
    }
}