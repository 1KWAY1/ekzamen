namespace WinFormsApp1.employee
{
    partial class EmployeeForm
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
            dataGridView1 = new DataGridView();
            NameFormLabel = new Label();
            addBtn = new Button();
            editBtn = new Button();
            aboutBtn = new Button();
            deleteBtn = new Button();
            searchBtn = new Button();
            clearBtn = new Button();
            searchComboBox1 = new ComboBox();
            searchTextBox = new TextBox();
            label1 = new Label();
            selectLabel = new Label();
            printBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.Menu;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(97, 135);
            dataGridView1.MaximumSize = new Size(518, 250);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(518, 250);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGrid_CellClick;
            // 
            // NameFormLabel
            // 
            NameFormLabel.AutoSize = true;
            NameFormLabel.Font = new Font("Segoe UI", 15F);
            NameFormLabel.Location = new Point(247, 21);
            NameFormLabel.Name = "NameFormLabel";
            NameFormLabel.Size = new Size(209, 28);
            NameFormLabel.TabIndex = 1;
            NameFormLabel.Text = "Таблица: Сотрудники";
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(97, 450);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(117, 31);
            addBtn.TabIndex = 2;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Add_Click;
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(220, 450);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(125, 31);
            editBtn.TabIndex = 3;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // aboutBtn
            // 
            aboutBtn.Font = new Font("Segoe UI", 12F);
            aboutBtn.Location = new Point(351, 450);
            aboutBtn.Name = "aboutBtn";
            aboutBtn.Size = new Size(82, 31);
            aboutBtn.TabIndex = 4;
            aboutBtn.Text = "Детали";
            aboutBtn.UseVisualStyleBackColor = true;
            aboutBtn.Click += About_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Font = new Font("Segoe UI", 12F);
            deleteBtn.Location = new Point(439, 450);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(83, 31);
            deleteBtn.TabIndex = 5;
            deleteBtn.Text = "Удалить";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += delete_Click;
            // 
            // searchBtn
            // 
            searchBtn.Font = new Font("Segoe UI", 12F);
            searchBtn.Location = new Point(447, 90);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(75, 29);
            searchBtn.TabIndex = 6;
            searchBtn.Text = "Поиск";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += search_Click;
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(528, 90);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(87, 29);
            clearBtn.TabIndex = 7;
            clearBtn.Text = "Очистить";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // searchComboBox1
            // 
            searchComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            searchComboBox1.Font = new Font("Segoe UI", 12F);
            searchComboBox1.FormattingEnabled = true;
            searchComboBox1.Location = new Point(97, 91);
            searchComboBox1.Name = "searchComboBox1";
            searchComboBox1.Size = new Size(144, 29);
            searchComboBox1.TabIndex = 8;
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Segoe UI", 12F);
            searchTextBox.Location = new Point(247, 91);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(194, 29);
            searchTextBox.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(97, 405);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 10;
            label1.Text = "Выбран:";
            // 
            // selectLabel
            // 
            selectLabel.AutoSize = true;
            selectLabel.Font = new Font("Segoe UI", 12F);
            selectLabel.Location = new Point(173, 405);
            selectLabel.Name = "selectLabel";
            selectLabel.Size = new Size(0, 21);
            selectLabel.TabIndex = 11;
            // 
            // printBtn
            // 
            printBtn.Font = new Font("Segoe UI", 12F);
            printBtn.Location = new Point(535, 450);
            printBtn.Name = "printBtn";
            printBtn.Size = new Size(80, 31);
            printBtn.TabIndex = 12;
            printBtn.Text = "Печать";
            printBtn.UseVisualStyleBackColor = true;
            printBtn.Click += btnExport_Click;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(707, 538);
            Controls.Add(printBtn);
            Controls.Add(selectLabel);
            Controls.Add(label1);
            Controls.Add(searchTextBox);
            Controls.Add(searchComboBox1);
            Controls.Add(clearBtn);
            Controls.Add(searchBtn);
            Controls.Add(deleteBtn);
            Controls.Add(aboutBtn);
            Controls.Add(editBtn);
            Controls.Add(addBtn);
            Controls.Add(NameFormLabel);
            Controls.Add(dataGridView1);
            Name = "EmployeeForm";
            Text = "Employee";
            FormClosed += Close;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label NameFormLabel;
        private Button addBtn;
        private Button editBtn;
        private Button aboutBtn;
        private Button deleteBtn;
        private Button searchBtn;
        private Button clearBtn;
        private ComboBox searchComboBox1;
        private TextBox searchTextBox;
        private Label label1;
        private Label selectLabel;
        private Button printBtn;
    }
}