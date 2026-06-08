using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.authorization;
using WinFormsApp1.Forms;
using WinFormsApp1.Forms.application.Dto;
using WinFormsApp1.Forms.EXPORT;
using WinFormsApp1.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1.application
{
    public partial class ApplicationForm : Form
    {
        private List<ApplicationListBoxDto> _applications;
        int _lvl = -1, _empId = -1;
        int start = -1;
        public ApplicationForm(int lvl, int empId)
        {
            InitializeComponent();

            var context = new MyDbContext();
            _lvl = lvl;
            _empId = empId;


            LoadApplications(lvl, empId);

            topicLabel.Text = "";
            descLabel.Text = "";
            empLabel.Text = "";
            depLabel.Text = "";
            dateLabel.Text = "";
            statusCBox.Enabled = false;

            start++;
        }
        private void indexChangedLBox(object sender, EventArgs e)
        {
            var context = new MyDbContext();

            if (start == 0)
            {
                if (_lvl == 1)
                    statusCBox.Enabled = true;
                statusCBox.SelectedIndexChanged -= cBoxIndexChanged;
                statusCBox.DataSource = context.ApplicationStatuses.ToList();
                statusCBox.DisplayMember = "Name";
                statusCBox.ValueMember = "ID";
                statusCBox.SelectedIndexChanged += cBoxIndexChanged;

            }

            int id = _applications[applicationListBox.SelectedIndex].Id;
            var application = context.Applications.Where(x => x.Id == id).FirstOrDefault();

            topicLabel.Text = application.Topic;
            descLabel.Text = application.Description;

            statusCBox.SelectedIndexChanged -= cBoxIndexChanged;
            statusCBox.SelectedValue = application.StatusId;
            statusCBox.SelectedIndexChanged += cBoxIndexChanged;

            var emp = context.Employees.Where(x => x.Id == application.EmployeeId).FirstOrDefault();
            empLabel.Text = $"{emp.Surname} {emp.Name}";

            depLabel.Text = context.Departments.Where(x => x.Id == emp.DepartmentId).Select(x => x.WorkshopNumber).FirstOrDefault().ToString();
            dateLabel.Text = application.Date.ToString();
        }
        private void cBoxIndexChanged(object sender, EventArgs e)
        {
            var context = new MyDbContext();
            int id = _applications[applicationListBox.SelectedIndex].Id;
            var application = context.Applications.Where(x => x.Id == id).FirstOrDefault();

            application.StatusId = (int)statusCBox.SelectedValue;
            context.SaveChanges();

            LoadApplications(_lvl, _empId, applicationListBox.SelectedIndex);
        }

        private void LoadApplications(int lvl, int empId, int selectIndx = -1)
        {
            var context = new MyDbContext();


            if (lvl == 1)
            {
                mainLabel.Text = "Заявки";

                _applications = context.Applications
                    .Select(a => new ApplicationListBoxDto
                    {
                        Id = a.Id,
                        Topic = a.Topic,
                        StatusId = a.StatusId
                    })
                    .ToList();
            }
            else
            {
                mainLabel.Text = "Ваши заявки";

                _applications = context.Applications
                    .Where(x => x.EmployeeId == empId)
                    .Select(a => new ApplicationListBoxDto
                    {
                        Id = a.Id,
                        Topic = a.Topic,
                        StatusId = a.StatusId
                    })
                    .ToList();
            }
            applicationListBox.DataSource = _applications;

            applicationListBox.DisplayMember = "Topic";

            applicationListBox.SelectedIndexChanged -= indexChangedLBox;
            applicationListBox.SelectedIndex = selectIndx;
            applicationListBox.SelectedIndexChanged += indexChangedLBox;

        }
        private void Add_Click(object sender, EventArgs e)
        {

            var AuthAdd = new AddApplicationForm(_empId);
            this.Hide();
            AuthAdd.ShowDialog();
            if (AuthAdd.DialogResult == DialogResult.OK)
                this.Show();
            LoadApplications(_lvl, _empId);
        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (var formatForm = new ExportForm())
            {
                if (formatForm.ShowDialog() == DialogResult.OK)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    string reportTitle = "Список заявок";
                    string fileName = $"Заявки_{DateTime.Now:yyyyMMdd_HHmmss}";

                    switch (formatForm.SelectedFormat)
                    {
                        case "CSV":
                            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                            saveFileDialog.FileName = fileName + ".csv";
                            break;
                        case "HTML":
                            saveFileDialog.Filter = "HTML files (*.html)|*.html";
                            saveFileDialog.FileName = fileName + ".html";
                            break;
                        case "PDF":
                            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                            saveFileDialog.FileName = fileName + ".pdf";
                            break;
                    }

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            //СОЗДАЁМ ВРЕМЕННЫЙ DataGridView В ПАМЯТИ
                            using (var tempDgv = new DataGridView())
                            {
                                // Добавляем колонки
                                tempDgv.Columns.Add("Id", "ID");
                                tempDgv.Columns.Add("Topic", "Тема");
                                tempDgv.Columns.Add("StatusId", "ID статуса");

                                // Добавляем строки из _applications
                                foreach (var app in _applications)
                                {
                                    tempDgv.Rows.Add(app.Id, app.Topic, app.StatusId);
                                }


                                // Вызываем существующие методы экспорта
                                switch (formatForm.SelectedFormat)
                                {
                                    case "CSV":
                                        ExportService.ExportToCsv(tempDgv, saveFileDialog.FileName);
                                        break;
                                    case "HTML":
                                        ExportService.ExportToHtml(tempDgv, saveFileDialog.FileName, reportTitle);
                                        break;
                                    case "PDF":
                                        ExportService.ExportToPdfFile(tempDgv, saveFileDialog.FileName, reportTitle);
                                        break;
                                }
                            }

                            MessageBox.Show($"Экспорт в {formatForm.SelectedFormat} завершён!", "Успех");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
                        }
                    }
                }
            }
        }


        private void ApplicationListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            // e.Index = индекс строки, которую нужно нарисовать
            // e.Bounds = прямоугольник, где нужно рисовать (координаты X, Y, ширина, высота)
            // e.Graphics = инструмент для рисования (как кисть)
            // e.Font = шрифт ListBox
            // e.ForeColor = цвет текста ListBox
            // e.BackColor = цвет фона ListBox

            // ШАГ 1: Проверяем, что индекс валидный
            if (e.Index < 0 || _applications == null || e.Index >= _applications.Count)
                return;

            // ШАГ 2: Получаем заявку для этой строки
            var application = _applications[e.Index];

            // ШАГ 3: Рисуем стандартный фон (как у обычного ListBox)
            e.DrawBackground();

            // ШАГ 4: Определяем, какой символ и цвет рисовать
            string symbol;
            Brush symbolBrush;
            Brush textBrush;

            switch (application.StatusId)
            {
                case 2: // Выполнена
                    symbol = "✓";
                    symbolBrush = Brushes.Green;
                    textBrush = Brushes.Gray;
                    break;

                case 1: // В работе
                    symbol = "●";
                    symbolBrush = Brushes.Orange;
                    textBrush = Brushes.Black;
                    break;

                default: // Новая
                    symbol = "○";
                    symbolBrush = Brushes.Black;
                    textBrush = Brushes.Black;
                    break;
            }

            // Текст слева
            var textRect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y, e.Bounds.Width - 45, e.Bounds.Height);
            e.Graphics.DrawString(application.Topic, e.Font ?? Font, textBrush, textRect);

            // Маркер справа (в конце текста)
            var symbolRect = new Rectangle(e.Bounds.Width - 30, e.Bounds.Y, 25, e.Bounds.Height);
            e.Graphics.DrawString(symbol, e.Font ?? Font, symbolBrush, symbolRect);

            // ШАГ 7: Рисуем рамку фокуса (если строка выделена)
            e.DrawFocusRectangle();
        }

        
    }
}
