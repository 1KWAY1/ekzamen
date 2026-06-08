namespace WinFormsApp1.MoveHistory
{
    partial class MoveHistoryForm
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
            addBtn = new Button();
            NameFormLabel = new Label();
            dataGridView1 = new DataGridView();
            editBtn = new Button();
            printBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // selectLabel
            // 
            selectLabel.AutoSize = true;
            selectLabel.Font = new Font("Segoe UI", 12F);
            selectLabel.Location = new Point(104, 393);
            selectLabel.Name = "selectLabel";
            selectLabel.Size = new Size(0, 21);
            selectLabel.TabIndex = 56;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(28, 393);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 55;
            label1.Text = "Выбран:";
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Segoe UI", 12F);
            searchTextBox.Location = new Point(178, 79);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(194, 29);
            searchTextBox.TabIndex = 54;
            // 
            // searchComboBox1
            // 
            searchComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            searchComboBox1.Font = new Font("Segoe UI", 12F);
            searchComboBox1.FormattingEnabled = true;
            searchComboBox1.Location = new Point(28, 79);
            searchComboBox1.Name = "searchComboBox1";
            searchComboBox1.Size = new Size(144, 29);
            searchComboBox1.TabIndex = 53;
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(459, 78);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(87, 29);
            clearBtn.TabIndex = 52;
            clearBtn.Text = "Очистить";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // searchBtn
            // 
            searchBtn.Font = new Font("Segoe UI", 12F);
            searchBtn.Location = new Point(378, 78);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(75, 29);
            searchBtn.TabIndex = 51;
            searchBtn.Text = "Поиск";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += search_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Font = new Font("Segoe UI", 12F);
            deleteBtn.Location = new Point(421, 438);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(125, 31);
            deleteBtn.TabIndex = 50;
            deleteBtn.Text = "Удалить";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += delete_Click;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(28, 438);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(125, 31);
            addBtn.TabIndex = 48;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Add_Click;
            // 
            // NameFormLabel
            // 
            NameFormLabel.AutoSize = true;
            NameFormLabel.Font = new Font("Segoe UI", 15F);
            NameFormLabel.Location = new Point(130, 27);
            NameFormLabel.Name = "NameFormLabel";
            NameFormLabel.Size = new Size(309, 28);
            NameFormLabel.TabIndex = 47;
            NameFormLabel.Text = "Таблица: История перемещения";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.Menu;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(28, 123);
            dataGridView1.MaximumSize = new Size(518, 250);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(518, 250);
            dataGridView1.TabIndex = 46;
            dataGridView1.CellClick += dataGrid_CellClick;
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(159, 438);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(125, 31);
            editBtn.TabIndex = 49;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // printBtn
            // 
            printBtn.Font = new Font("Segoe UI", 12F);
            printBtn.Location = new Point(290, 438);
            printBtn.Name = "printBtn";
            printBtn.Size = new Size(125, 31);
            printBtn.TabIndex = 57;
            printBtn.Text = "Печать";
            printBtn.UseVisualStyleBackColor = true;
            printBtn.Click += btnExport_Click;
            // 
            // MoveHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(569, 490);
            Controls.Add(printBtn);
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
            Name = "MoveHistoryForm";
            Text = "MoveHistoryForm";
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
        private Button addBtn;
        private Label NameFormLabel;
        private DataGridView dataGridView1;
        private Button editBtn;
        private Button printBtn;
    }
}