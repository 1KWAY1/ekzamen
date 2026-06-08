using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.EquipStatus;
using WinFormsApp1.Forms;
using WinFormsApp1.Forms.EXPORT;
using WinFormsApp1.Forms.MoveHistory.DTO;
using WinFormsApp1.Models;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1.MoveHistory
{
    public partial class MoveHistoryForm : Form
    {
        MyDbContext context;
        int _historyId = -1;

        public MoveHistoryForm()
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

            var history = from h in context.MovementHistories
                          join equip in context.Equipment on h.EquipmentId equals equip.InventoryNumb
                          join emp in context.Employees on h.EmployeeId equals emp.Id
                          select new MoveHistoryDto
                          {
                              Id = h.Id,
                              EquipmentName = equip.Name,
                              EmployeeFIO = $"{emp.Surname} {emp.Name}",
                              Date = h.Date,
                              Description = h.Description
                          };

            dataGridView1.DataSource = history.ToList();
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _historyId = -1;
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
                string equipmentName = row.Cells["EquipmentName"].Value.ToString();
                string employeeFIO = row.Cells["EmployeeFIO"].Value.ToString();
                DateOnly date = (DateOnly)row.Cells["Date"].Value;

                string dateString = date.ToString("dd.MM.yyyy");

                selectLabel.Text = $"{equipmentName} (ID: {id}) Дата: {dateString}";

                _historyId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            context = new MyDbContext();

            var dto = from h in context.MovementHistories
                          join equip in context.Equipment on h.EquipmentId equals equip.InventoryNumb
                          join emp in context.Employees on h.EmployeeId equals emp.Id
                          select new MoveHistoryDto
                          {
                              Id = h.Id,
                              EquipmentName = equip.Name,
                              EmployeeFIO = $"{emp.Surname} {emp.Name}",
                              Date = h.Date,
                              Description = h.Description
                          };
            var history = dto.ToList();

            List<MoveHistoryDto> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = history.Where(x => x.Id.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Оборудование":
                    search = history.Where(x => x.EquipmentName == searchTextBox.Text).ToList();
                    break;
                case "Сотрудник":
                    search = history.Where(x => x.EmployeeFIO == searchTextBox.Text).ToList();
                    break;
                case "Дата":
                    search = history.Where(x => x.Date == DateOnly.Parse(searchTextBox.Text)).ToList();
                    break;
                case "Комментарий":
                    search = history.Where(x => x.Description == searchTextBox.Text).ToList();
                    break;
                    
            }
            if (search.Count != 0)
                dataGridView1.DataSource = search;
            else
                MessageBox.Show("По данному запросу не найдено ни 1 перемещения");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            DataGridCreate();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            var historyAdd = new AddMoveHistoryForm();
            this.Hide();
            historyAdd.ShowDialog();
            if (historyAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_historyId == -1)
            {
                MessageBox.Show("Выберите перемещение для удаления");
                return;
            }

            var history = context.MovementHistories.Find(_historyId);
            if (history != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить это перемещение?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.MovementHistories.Remove(history);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_historyId == -1)
            {
                MessageBox.Show("Выберите перемещение для редактирования");
                return;
            }

            var history = context.MovementHistories.Find(_historyId);
            if (history != null)
            {
                var historyEdit = new EditMoveHistoryForm(history);
                this.Hide();
                historyEdit.ShowDialog();
                if (historyEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (historyEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    history.EquipmentId = historyEdit._history.EquipmentId;
                    history.EmployeeId = historyEdit._history.EmployeeId;
                    history.Date = historyEdit._history.Date;
                    history.Description = historyEdit._history.Description;

                    context.SaveChanges();

                    MessageBox.Show($"Перемещение (ID: {history.Id}) обновлено");
                }
                DataGridCreate();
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
                    string reportTitle = "История перемещения";  // ← меняйте здесь
                    string fileName = $"История_перемещения_{DateTime.Now:yyyyMMdd_HHmmss}";  // ← и здесь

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
