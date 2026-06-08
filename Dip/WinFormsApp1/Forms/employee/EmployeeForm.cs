using Microsoft.EntityFrameworkCore;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Forms;
using WinFormsApp1.Forms.employee.DTO;
using WinFormsApp1.Forms.EXPORT;
using WinFormsApp1.Models;

namespace WinFormsApp1.employee
{
    public partial class EmployeeForm : Form
    {
        MyDbContext context;
        int _selectedEmployeeId = -1;

        public EmployeeForm()
        {
            InitializeComponent();

            DataGridCreate();

            var columnNames = dataGridView1.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).ToArray();

            searchComboBox1.Items.AddRange(columnNames);
            searchComboBox1.SelectedIndex = 0;

        }

        private void DataGridCreate()
        {
            context = new MyDbContext();

            var employees = context.Employees
            .Join(context.Departments,
                e => e.DepartmentId,
                d => d.Id,
                (e, d) => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Surname = e.Surname,
                    FatherName = e.FatherName,
                    DepartmentName = d.Name,
                    WorkshopNumber = d.WorkshopNumber
                })
            .ToList();

            dataGridView1.DataSource = employees;
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _selectedEmployeeId = -1;
        }


        private void Close(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void dataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                int id = Convert.ToInt32(row.Cells["Id"].Value);
                string name = row.Cells["Name"].Value?.ToString() ?? "";
                string surname = row.Cells["Surname"].Value?.ToString() ?? "";
                string fatherName = row.Cells["FatherName"].Value?.ToString() ?? "";
                string departmentName = row.Cells["DepartmentName"].Value?.ToString() ?? "";
                string workshopNumber = row.Cells["WorkshopNumber"].Value?.ToString() ?? "";

                selectLabel.Text = $"{surname} {name} {fatherName} (ID: {id})";

                _selectedEmployeeId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var employees = context.Employees
            .Join(context.Departments,
                e => e.DepartmentId,
                d => d.Id,
                (e, d) => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Surname = e.Surname,
                    FatherName = e.FatherName,
                    DepartmentName = d.Name,
                    WorkshopNumber = d.WorkshopNumber
                })
            .ToList();


            List<EmployeeDto> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = employees.Where(x => x.Id.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Имя":
                    search = employees.Where(x => x.Name == searchTextBox.Text).ToList();
                    break;
                case "Фамилия":
                    search = employees.Where(x => x.Surname == searchTextBox.Text).ToList();
                    break;
                case "Отчество":
                    search = employees.Where(x => x.FatherName == searchTextBox.Text).ToList();
                    break;
                case "Отдел":
                    search = employees.Where(x => x.DepartmentName == searchTextBox.Text).ToList();
                    break;
                case "Цех":
                    search = employees.Where(x => x.WorkshopNumber.ToString() == searchTextBox.Text).ToList();
                    break;
            }
            if (search.Count != 0)
                dataGridView1.DataSource = search;
            else
                MessageBox.Show("По данному запросу не найдено ни 1 сотрудника");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            DataGridCreate();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            var EmployeeAdd = new AddEmpForm();
            this.Hide();
            EmployeeAdd.ShowDialog();
            if (EmployeeAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == -1)
            {
                MessageBox.Show("Выберите сотрудника для удаления");
                return;
            }

            var employee = context.Employees.Find(_selectedEmployeeId);
            if (employee != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этого сотрудника?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.Employees.Remove(employee);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == -1)
            {
                MessageBox.Show("Выберите сотрудника для редактирования");
                return;
            }

            var employee = context.Employees.Find(_selectedEmployeeId);
            if (employee != null)
            {
                var EmployeeEdit = new EditEmpForm(employee);
                this.Hide();
                EmployeeEdit.ShowDialog();
                if (EmployeeEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (EmployeeEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    employee.Name = EmployeeEdit._emp.Name;
                    employee.Surname = EmployeeEdit._emp.Surname;
                    employee.FatherName = EmployeeEdit._emp.FatherName;
                    employee.DepartmentId = EmployeeEdit._emp.DepartmentId;

                    context.SaveChanges();

                    MessageBox.Show($"Сотрудник {employee.Name} (ID: {employee.Id}) обновлен");
                }
                DataGridCreate();
            }
        }

        private void About_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == -1)
            {
                MessageBox.Show("Выберите сотрудника для детального просмотра");
                return;
            }

            var employee = context.Employees.Find(_selectedEmployeeId);
            if (employee != null)
            {
                var EmployeeAbout = new AboutEmpForm(employee);
                this.Hide();
                EmployeeAbout.ShowDialog();
                if (EmployeeAbout.DialogResult == DialogResult.Cancel)
                    this.Show();

            }
        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (var formatForm = new ExportForm())
            {
                if (formatForm.ShowDialog() == DialogResult.OK)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();

                    // Задаём имя файла и заголовок отчёта
                    string reportTitle = "Список сотрудников";  // ← меняйте здесь
                    string fileName = $"Сотрудники_{DateTime.Now:yyyyMMdd_HHmmss}";  // ← и здесь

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
                            switch (formatForm.SelectedFormat)
                            {
                                case "CSV":
                                    ExportService.ExportToCsv(dataGridView1, saveFileDialog.FileName);
                                    break;
                                case "HTML":
                                    ExportService.ExportToHtml(dataGridView1, saveFileDialog.FileName, reportTitle);
                                    break;
                                case "PDF":
                                    ExportService.ExportToPdfFile(dataGridView1, saveFileDialog.FileName, reportTitle);
                                    break;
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
    }
}
