namespace WinFormsApp1
{
    partial class MainForm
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
            groupBox1 = new GroupBox();
            departmentBtn = new Button();
            postBtn = new Button();
            authBtn = new Button();
            employeeBtn = new Button();
            groupBox2 = new GroupBox();
            moveHistoryBtn = new Button();
            statusEquipBtn = new Button();
            typeEquipBtn = new Button();
            equipBtn = new Button();
            groupBox3 = new GroupBox();
            statusApplicationBtn = new Button();
            applicationBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            NameLabel = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(departmentBtn);
            groupBox1.Controls.Add(postBtn);
            groupBox1.Controls.Add(authBtn);
            groupBox1.Controls.Add(employeeBtn);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.Location = new Point(101, 191);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(222, 280);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Сотрудники и авторизация";
            // 
            // departmentBtn
            // 
            departmentBtn.Location = new Point(37, 201);
            departmentBtn.Name = "departmentBtn";
            departmentBtn.Size = new Size(155, 31);
            departmentBtn.TabIndex = 3;
            departmentBtn.Text = "Отделы";
            departmentBtn.UseVisualStyleBackColor = true;
            departmentBtn.Click += department_click;
            // 
            // postBtn
            // 
            postBtn.Location = new Point(37, 152);
            postBtn.Name = "postBtn";
            postBtn.Size = new Size(155, 31);
            postBtn.TabIndex = 2;
            postBtn.Text = "Должности";
            postBtn.UseVisualStyleBackColor = true;
            postBtn.Click += post_click;
            // 
            // authBtn
            // 
            authBtn.Location = new Point(37, 109);
            authBtn.Name = "authBtn";
            authBtn.Size = new Size(155, 31);
            authBtn.TabIndex = 1;
            authBtn.Text = "Авторизация";
            authBtn.UseVisualStyleBackColor = true;
            authBtn.Click += auth_click;
            // 
            // employeeBtn
            // 
            employeeBtn.Location = new Point(37, 62);
            employeeBtn.Name = "employeeBtn";
            employeeBtn.Size = new Size(155, 31);
            employeeBtn.TabIndex = 0;
            employeeBtn.Text = "Сотрудники";
            employeeBtn.UseVisualStyleBackColor = true;
            employeeBtn.Click += employee_click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(moveHistoryBtn);
            groupBox2.Controls.Add(statusEquipBtn);
            groupBox2.Controls.Add(typeEquipBtn);
            groupBox2.Controls.Add(equipBtn);
            groupBox2.Font = new Font("Segoe UI", 12F);
            groupBox2.Location = new Point(359, 191);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(222, 280);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Оборудование";
            // 
            // moveHistoryBtn
            // 
            moveHistoryBtn.Location = new Point(34, 109);
            moveHistoryBtn.Name = "moveHistoryBtn";
            moveHistoryBtn.Size = new Size(155, 31);
            moveHistoryBtn.TabIndex = 3;
            moveHistoryBtn.Text = "История перемещения";
            moveHistoryBtn.UseVisualStyleBackColor = true;
            moveHistoryBtn.Click += moveHistory_click;
            // 
            // statusEquipBtn
            // 
            statusEquipBtn.Location = new Point(34, 152);
            statusEquipBtn.Name = "statusEquipBtn";
            statusEquipBtn.Size = new Size(155, 31);
            statusEquipBtn.TabIndex = 2;
            statusEquipBtn.Text = "Статусы оборудования";
            statusEquipBtn.UseVisualStyleBackColor = true;
            statusEquipBtn.Click += statusEquip_click;
            // 
            // typeEquipBtn
            // 
            typeEquipBtn.Location = new Point(34, 201);
            typeEquipBtn.Name = "typeEquipBtn";
            typeEquipBtn.Size = new Size(155, 31);
            typeEquipBtn.TabIndex = 1;
            typeEquipBtn.Text = "Типы оборудования";
            typeEquipBtn.UseVisualStyleBackColor = true;
            typeEquipBtn.Click += typeEquip_click;
            // 
            // equipBtn
            // 
            equipBtn.Location = new Point(34, 62);
            equipBtn.Name = "equipBtn";
            equipBtn.Size = new Size(155, 31);
            equipBtn.TabIndex = 0;
            equipBtn.Text = "Оборудование";
            equipBtn.UseVisualStyleBackColor = true;
            equipBtn.Click += equip_click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(statusApplicationBtn);
            groupBox3.Controls.Add(applicationBtn);
            groupBox3.Font = new Font("Segoe UI", 12F);
            groupBox3.Location = new Point(618, 191);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(222, 280);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Заявки";
            // 
            // statusApplicationBtn
            // 
            statusApplicationBtn.Location = new Point(35, 156);
            statusApplicationBtn.Name = "statusApplicationBtn";
            statusApplicationBtn.Size = new Size(155, 31);
            statusApplicationBtn.TabIndex = 1;
            statusApplicationBtn.Text = "Статусы заявок";
            statusApplicationBtn.UseVisualStyleBackColor = true;
            statusApplicationBtn.Click += statusApplication_click;
            // 
            // applicationBtn
            // 
            applicationBtn.Location = new Point(35, 109);
            applicationBtn.Name = "applicationBtn";
            applicationBtn.Size = new Size(155, 31);
            applicationBtn.TabIndex = 0;
            applicationBtn.Text = "Заявки";
            applicationBtn.UseVisualStyleBackColor = true;
            applicationBtn.Click += application_click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(264, 27);
            label1.Name = "label1";
            label1.Size = new Size(415, 37);
            label1.TabIndex = 6;
            label1.Text = "Система учета IT-оборудования";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(359, 109);
            label2.Name = "label2";
            label2.Size = new Size(112, 21);
            label2.TabIndex = 7;
            label2.Text = "Вы вошли как:";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Font = new Font("Segoe UI", 12F);
            NameLabel.Location = new Point(475, 109);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(52, 21);
            NameLabel.TabIndex = 8;
            NameLabel.Text = "label3";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 541);
            Controls.Add(NameLabel);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "MainForm";
            Text = "MainForm";
            FormClosed += Close;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button departmentBtn;
        private Button postBtn;
        private Button authBtn;
        private Button employeeBtn;
        private GroupBox groupBox2;
        private Button moveHistoryBtn;
        private Button statusEquipBtn;
        private Button typeEquipBtn;
        private Button equipBtn;
        private GroupBox groupBox3;
        private Button statusApplicationBtn;
        private Button applicationBtn;
        private Label label1;
        private Label label2;
        private Label NameLabel;
    }
}