namespace WinFormsApp1.equipment
{
    partial class EquipmentForm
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
            aboutBtn = new Button();
            editBtn = new Button();
            addBtn = new Button();
            NameFormLabel = new Label();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // selectLabel
            // 
            selectLabel.AutoSize = true;
            selectLabel.Font = new Font("Segoe UI", 12F);
            selectLabel.Location = new Point(105, 405);
            selectLabel.Name = "selectLabel";
            selectLabel.Size = new Size(0, 21);
            selectLabel.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(29, 405);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 22;
            label1.Text = "Выбран:";
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Segoe UI", 12F);
            searchTextBox.Location = new Point(291, 90);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(396, 29);
            searchTextBox.TabIndex = 21;
            // 
            // searchComboBox1
            // 
            searchComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            searchComboBox1.Font = new Font("Segoe UI", 12F);
            searchComboBox1.FormattingEnabled = true;
            searchComboBox1.Location = new Point(29, 91);
            searchComboBox1.Name = "searchComboBox1";
            searchComboBox1.Size = new Size(256, 29);
            searchComboBox1.TabIndex = 20;
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 12F);
            clearBtn.Location = new Point(821, 90);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(122, 29);
            clearBtn.TabIndex = 19;
            clearBtn.Text = "Очистить";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += Clear_Click;
            // 
            // searchBtn
            // 
            searchBtn.Font = new Font("Segoe UI", 12F);
            searchBtn.Location = new Point(693, 90);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(122, 29);
            searchBtn.TabIndex = 18;
            searchBtn.Text = "Поиск";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += search_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Font = new Font("Segoe UI", 12F);
            deleteBtn.Location = new Point(587, 450);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(180, 31);
            deleteBtn.TabIndex = 17;
            deleteBtn.Text = "Удалить";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += delete_Click;
            // 
            // aboutBtn
            // 
            aboutBtn.Font = new Font("Segoe UI", 12F);
            aboutBtn.Location = new Point(401, 450);
            aboutBtn.Name = "aboutBtn";
            aboutBtn.Size = new Size(180, 31);
            aboutBtn.TabIndex = 16;
            aboutBtn.Text = "Детали";
            aboutBtn.UseVisualStyleBackColor = true;
            aboutBtn.Click += About_Click;
            // 
            // editBtn
            // 
            editBtn.Font = new Font("Segoe UI", 12F);
            editBtn.Location = new Point(215, 450);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(180, 31);
            editBtn.TabIndex = 15;
            editBtn.Text = "Редактировать";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += Edit_Click;
            // 
            // addBtn
            // 
            addBtn.Font = new Font("Segoe UI", 12F);
            addBtn.Location = new Point(29, 450);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(180, 31);
            addBtn.TabIndex = 14;
            addBtn.Text = "Добавить";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += Add_Click;
            // 
            // NameFormLabel
            // 
            NameFormLabel.AutoSize = true;
            NameFormLabel.Font = new Font("Segoe UI", 15F);
            NameFormLabel.Location = new Point(380, 31);
            NameFormLabel.Name = "NameFormLabel";
            NameFormLabel.Size = new Size(237, 28);
            NameFormLabel.TabIndex = 13;
            NameFormLabel.Text = "Таблица: Оборудование";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.Menu;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(29, 135);
            dataGridView1.MaximumSize = new Size(0, 250);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(914, 250);
            dataGridView1.TabIndex = 12;
            dataGridView1.CellClick += dataGrid_CellClick;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(773, 450);
            button1.Name = "button1";
            button1.Size = new Size(170, 31);
            button1.TabIndex = 24;
            button1.Text = "Печать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnExport_Click;
            // 
            // EquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 510);
            Controls.Add(button1);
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
            Name = "EquipmentForm";
            Text = "EquipmentForm";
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
        private Button aboutBtn;
        private Button editBtn;
        private Button addBtn;
        private Label NameFormLabel;
        private DataGridView dataGridView1;
        private Button button1;
    }
}