namespace WinFormsApp1.applicationStatus
{
    partial class ApplicationStatusForm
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
            selectLabel = new Label();
            label1 = new Label();
            searchTextBox = new TextBox();
            searchComboBox1 = new ComboBox();
            clearBtn = new Button();
            searchBtn = new Button();
            deleteBtn = new Button();
            editBtn = new Button();
            addBtn = new Button();
            NameFormLabel = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // selectLabel
            // 
            selectLabel.AutoSize = true;
            selectLabel.Font = new Font("Segoe UI", 12F);
            selectLabel.Location = new Point(98, 378);
            selectLabel.Name = "selectLabel";
            selectLabel.Size = new Size(0, 21);
            selectLabel.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(22, 378);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 33;
            label1.Text = "Выбран:";
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Segoe UI", 12F);
            searchTextBox.Location = new Point(172, 64);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(194, 29);
            searchTextBox.TabIndex = 32;
            // 
            // searchComboBox1
            // 
            searchComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            searchComboBox1.Font = new Font("Segoe UI", 12F);
            searchComboBox1.FormattingEnabled = true;
            searchComboBox1.Location = new Point(22, 64);
            searchComboBox1.Name = "searchComboBox1";
            searchComboBox1.Size = new Size(144, 29);
            searchComboBox1.TabIndex = 31;
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(453, 63);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(87, 29);
            clearBtn.TabIndex = 30;
            clearBtn.Text = "Очистить";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // searchBtn
            // 
            searchBtn.Font = new Font("Segoe UI", 12F);
            searchBtn.Location = new Point(372, 63);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(75, 29);
            searchBtn.TabIndex = 29;
            searchBtn.Text = "Поиск";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += search_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Font = new Font("Segoe UI", 12F);
            deleteBtn.Location = new Point(415, 423);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(125, 31);
            deleteBtn.TabIndex = 28;
            deleteBtn.Text = "Удалить";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += delete_Click;
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(153, 423);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(125, 31);
            editBtn.TabIndex = 27;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(22, 423);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(125, 31);
            addBtn.TabIndex = 26;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Add_Click;
            // 
            // NameFormLabel
            // 
            NameFormLabel.AutoSize = true;
            NameFormLabel.Font = new Font("Segoe UI", 15F);
            NameFormLabel.Location = new Point(153, 18);
            NameFormLabel.Name = "NameFormLabel";
            NameFormLabel.Size = new Size(236, 28);
            NameFormLabel.TabIndex = 25;
            NameFormLabel.Text = "Таблица: Статусы заявок";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.Menu;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 108);
            dataGridView1.MaximumSize = new Size(518, 250);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(518, 250);
            dataGridView1.TabIndex = 24;
            dataGridView1.CellClick += dataGrid_CellClick;
            // 
            // ApplicationStatusForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 480);
            Controls.Add(selectLabel);
            Controls.Add(label1);
            Controls.Add(searchTextBox);
            Controls.Add(searchComboBox1);
            Controls.Add(clearBtn);
            Controls.Add(searchBtn);
            Controls.Add(deleteBtn);
            Controls.Add(editBtn);
            Controls.Add(addBtn);
            Controls.Add(NameFormLabel);
            Controls.Add(dataGridView1);
            Name = "ApplicationStatusForm";
            Text = "ApplicationStatusForm";
            FormClosed += Close;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label selectLabel;
        private Label label1;
        private TextBox searchTextBox;
        private ComboBox searchComboBox1;
        private Button clearBtn;
        private Button searchBtn;
        private Button deleteBtn;
        private Button editBtn;
        private Button addBtn;
        private Label NameFormLabel;
        private DataGridView dataGridView1;
    }
}