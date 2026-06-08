namespace WinFormsApp1.EquipStatus
{
    partial class EditStatusEquipForm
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
            label3 = new Label();
            label1 = new Label();
            editBtn = new Button();
            nameTBox = new TextBox();
            SuspendLayout();
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(125, 163);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(132, 33);
            clearBtn.TabIndex = 57;
            clearBtn.Text = "Сброс";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(35, 110);
            label3.Name = "label3";
            label3.Size = new Size(81, 21);
            label3.TabIndex = 55;
            label3.Text = "Название:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(50, 33);
            label1.Name = "label1";
            label1.Size = new Size(386, 28);
            label1.TabIndex = 54;
            label1.Text = "Редактирование статусов оборудования";
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(306, 163);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(132, 33);
            editBtn.TabIndex = 53;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(125, 107);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 51;
            // 
            // EditStatusEquipForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(465, 222);
            Controls.Add(clearBtn);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(editBtn);
            Controls.Add(nameTBox);
            Name = "EditStatusEquipForm";
            Text = "EditStatusEquipForm";
            FormClosed += Close;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button clearBtn;
        private Label label3;
        private Label label1;
        private Button editBtn;
        private TextBox nameTBox;
    }
}