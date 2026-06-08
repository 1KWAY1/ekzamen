namespace WinFormsApp1.department
{
    partial class EditDepartmentForm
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
            workshopTBox = new TextBox();
            nameTBox = new TextBox();
            SuspendLayout();
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(168, 240);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(132, 33);
            clearBtn.TabIndex = 43;
            clearBtn.Text = "Сброс";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(60, 190);
            label4.Name = "label4";
            label4.Size = new Size(98, 21);
            label4.TabIndex = 40;
            label4.Text = "Номер цеха:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(60, 136);
            label3.Name = "label3";
            label3.Size = new Size(57, 21);
            label3.TabIndex = 39;
            label3.Text = "Отдел:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(168, 50);
            label1.Name = "label1";
            label1.Size = new Size(230, 28);
            label1.TabIndex = 37;
            label1.Text = "Редактирование отдела";
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(349, 240);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(132, 33);
            editBtn.TabIndex = 36;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // workshopTBox
            // 
            workshopTBox.Font = new Font("Segoe UI", 12F);
            workshopTBox.Location = new Point(168, 187);
            workshopTBox.Name = "workshopTBox";
            workshopTBox.Size = new Size(313, 29);
            workshopTBox.TabIndex = 34;
            // 
            // nameTBox
            // 
            nameTBox.Font = new Font("Segoe UI", 12F);
            nameTBox.Location = new Point(168, 133);
            nameTBox.Name = "nameTBox";
            nameTBox.Size = new Size(313, 29);
            nameTBox.TabIndex = 33;
            // 
            // EditDepartmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 326);
            Controls.Add(clearBtn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(editBtn);
            Controls.Add(workshopTBox);
            Controls.Add(nameTBox);
            Name = "EditDepartmentForm";
            Text = "EditDepartmentForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button clearBtn;
        private Label label4;
        private Label label3;
        private Label label1;
        private Button editBtn;
        private TextBox workshopTBox;
        private TextBox nameTBox;
    }
}