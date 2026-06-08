namespace WinFormsApp1.Forms
{
    partial class ExportForm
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
            label1 = new Label();
            csvBtn = new Button();
            htmlBtn = new Button();
            pdfBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(65, 26);
            label1.Name = "label1";
            label1.Size = new Size(245, 28);
            label1.TabIndex = 0;
            label1.Text = "Выбор формата экспорта";
            // 
            // csvBtn
            // 
            csvBtn.Font = new Font("Segoe UI", 12F);
            csvBtn.Location = new Point(33, 91);
            csvBtn.Name = "csvBtn";
            csvBtn.Size = new Size(96, 35);
            csvBtn.TabIndex = 1;
            csvBtn.Text = "CSV";
            csvBtn.UseVisualStyleBackColor = true;
            csvBtn.Click += btnCsv_Click;
            // 
            // htmlBtn
            // 
            htmlBtn.Font = new Font("Segoe UI", 12F);
            htmlBtn.Location = new Point(135, 91);
            htmlBtn.Name = "htmlBtn";
            htmlBtn.Size = new Size(96, 35);
            htmlBtn.TabIndex = 2;
            htmlBtn.Text = "HTML";
            htmlBtn.UseVisualStyleBackColor = true;
            htmlBtn.Click += btnHtml_Click;
            // 
            // pdfBtn
            // 
            pdfBtn.Font = new Font("Segoe UI", 12F);
            pdfBtn.Location = new Point(237, 91);
            pdfBtn.Name = "pdfBtn";
            pdfBtn.Size = new Size(96, 35);
            pdfBtn.TabIndex = 3;
            pdfBtn.Text = "PDF";
            pdfBtn.UseVisualStyleBackColor = true;
            pdfBtn.Click += btnPdf_Click;
            // 
            // ExportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(367, 160);
            Controls.Add(pdfBtn);
            Controls.Add(htmlBtn);
            Controls.Add(csvBtn);
            Controls.Add(label1);
            Name = "ExportForm";
            Text = "ExportForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button csvBtn;
        private Button htmlBtn;
        private Button pdfBtn;
    }
}