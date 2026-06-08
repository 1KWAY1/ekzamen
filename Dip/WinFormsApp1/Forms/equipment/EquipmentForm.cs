using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.employee;
using WinFormsApp1.Forms;
using WinFormsApp1.Forms.employee.DTO;
using WinFormsApp1.Forms.equipment.DTO;
using WinFormsApp1.Forms.EXPORT;
using WinFormsApp1.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1.equipment
{
    public partial class EquipmentForm : Form
    {

        MyDbContext context;
        int _selectedEquipId = -1;
        public EquipmentForm()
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

            var equip = from e in context.Equipment
                        join t in context.TypeOfEquipments on e.TypeId equals t.Id
                        join s in context.EquipmentStatuses on e.StatusId equals s.Id
                        select new EquipmentDto
                        {
                            InventoryNumb = e.InventoryNumb,
                            TypeName = t.Name,
                            SerialNumber = e.SerialNumber,
                            Description = e.Description,
                            DateIn = e.Date,
                            Model = e.Model,
                            StatusName = s.Name,
                            Name = e.Name
                        };

            dataGridView1.DataSource = equip.ToList();
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _selectedEquipId = -1;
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

                int id = Convert.ToInt32(row.Cells["InventoryNumb"].Value);
                string name = row.Cells["Name"].Value?.ToString() ?? "";
                string serialNumber = row.Cells["SerialNumber"].Value?.ToString() ?? "";
                string model = row.Cells["Model"].Value?.ToString() ?? "";

                selectLabel.Text = $"{name} {model}  ({serialNumber})";

                _selectedEquipId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            context = new MyDbContext();
            var dto = from eq in context.Equipment
                        join t in context.TypeOfEquipments on eq.TypeId equals t.Id
                        join s in context.EquipmentStatuses on eq.StatusId equals s.Id
                        select new EquipmentDto
                        {
                            InventoryNumb = eq.InventoryNumb,
                            TypeName = t.Name,
                            SerialNumber = eq.SerialNumber,
                            Description = eq.Description,
                            DateIn = eq.Date,
                            Model = eq.Model,
                            StatusName = s.Name,
                            Name = eq.Name
                        };
            var equip = dto.ToList();

            List<EquipmentDto> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "Инвентраный номер":
                    search = equip.Where(x => x.InventoryNumb.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Тип":
                    search = equip.Where(x => x.TypeName == searchTextBox.Text).ToList();
                    break;
                case "Серийный номер":
                    search = equip.Where(x => x.SerialNumber == searchTextBox.Text).ToList();
                    break;
                case "Описание":
                    search = equip.Where(x => x.Description == searchTextBox.Text).ToList();
                    break;
                case "Дата":
                    search = equip.Where(x => x.DateIn == DateOnly.Parse(searchTextBox.Text)).ToList();
                    break;
                case "Модель":
                    search = equip.Where(x => x.Model.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Статус":
                    search = equip.Where(x => x.StatusName == searchTextBox.Text).ToList();
                    break;
                case "Название":
                    search = equip.Where(x => x.Name.ToString() == searchTextBox.Text).ToList();
                    break;
            }
            if (search.Count != 0)
                dataGridView1.DataSource = search;
            else
                MessageBox.Show("По данному запросу не найдено ни 1 оборудования");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            DataGridCreate();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            var EquipAdd = new AddEquipmentForm();
            this.Hide();
            EquipAdd.ShowDialog();
            if (EquipAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_selectedEquipId == -1)
            {
                MessageBox.Show("Выберите оборудование для удаления");
                return;
            }

            var equip = context.Equipment.Find(_selectedEquipId);
            if (equip != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить это оборудование?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.Equipment.Remove(equip);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_selectedEquipId == -1)
            {
                MessageBox.Show("Выберите оборудование для редактирования");
                return;
            }

            var equip = context.Equipment.Find(_selectedEquipId);
            if (equip != null)
            {
                var EquipEdit = new EditEquipmentForm(equip);
                this.Hide();
                EquipEdit.ShowDialog();
                if (EquipEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (EquipEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    equip.TypeId = EquipEdit._equip.TypeId;
                    equip.SerialNumber = EquipEdit._equip.SerialNumber;
                    equip.Description = EquipEdit._equip.Description;
                    equip.Date = EquipEdit._equip.Date;
                    equip.Model = EquipEdit._equip.Model;
                    equip.StatusId = EquipEdit._equip.StatusId;
                    equip.Name = EquipEdit._equip.Name;

                    context.SaveChanges();

                    MessageBox.Show($"{equip.Name} {equip.Model} ({equip.SerialNumber}) обновлен");
                }
                DataGridCreate();
            }
        }

        private void About_Click(object sender, EventArgs e)
        {
            if (_selectedEquipId == -1)
            {
                MessageBox.Show("Выберите оборудование для детального просмотра");
                return;
            }

            var equip = context.Equipment.Find(_selectedEquipId);
            if (equip != null)
            {
                var EmployeeAbout = new AboutEquipmentForm(equip);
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
                    string reportTitle = "Список оборудования";  // ← меняйте здесь
                    string fileName = $"Оборудование_{DateTime.Now:yyyyMMdd_HHmmss}";  // ← и здесь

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
