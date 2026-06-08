using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Forms.authorization.DTO;
using WinFormsApp1.Models;
using WinFormsApp1.Forms.MoveHistory.DTO;

namespace WinFormsApp1.MoveHistory
{
    public partial class AddMoveHistoryForm : Form
    {
        public AddMoveHistoryForm()
        {
            InitializeComponent();
            Loading();
        }
        private void Loading()
        {
            var context = new MyDbContext();

            var employees = context.Employees
            .OrderBy(e => e.Surname)
            .Select(e => new
            {
                e.Id,
                FullName = $"{e.Surname} {e.Name}".Trim()
            })
            .ToList();

            empComboBox.DataSource = employees;
            empComboBox.DisplayMember = "FullName";
            empComboBox.ValueMember = "Id";

            var equipment = context.Equipment
            .OrderBy(e => e.Name)
            .Select(e => new
            {
                e.InventoryNumb,
                DisplayName = $"{e.Name} (Инв. №{e.InventoryNumb})"
            })
            .ToList();

            equipComboBox.DataSource = equipment;
            equipComboBox.DisplayMember = "DisplayName";
            equipComboBox.ValueMember = "InventoryNumb";

            dateLabel.Text = DateTime.Now.ToString("dd.MM.yyyy");

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(descriptionTBox.Text))
            {
                MessageBox.Show("Введите комментарий");
                return;
            }

            if (empComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }
            if (equipComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите оборудование");
                return;
            }

            // Создаём Entity - сохраняем ID отдела! (int)depComboBox.SelectedValue
            var newHistory = new MovementHistory
            {
                EquipmentId = (int)equipComboBox.SelectedValue,
                EmployeeId = (int)empComboBox.SelectedValue,
                Date = DateOnly.Parse(dateLabel.Text),
                Description = descriptionTBox.Text  
            };

            using (var context = new MyDbContext())
            {
                context.MovementHistories.Add(newHistory);
                context.SaveChanges();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void Close(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
