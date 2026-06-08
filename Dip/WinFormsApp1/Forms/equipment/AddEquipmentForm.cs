using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1.equipment
{
    public partial class AddEquipmentForm : Form
    {
        public AddEquipmentForm()
        {
            InitializeComponent();
            Loading();
        }
        private void Loading()
        {
            var context = new MyDbContext();

            var type = context.TypeOfEquipments
                .OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name })
                .ToList();

            typeComboBox.DataSource = type;
            typeComboBox.DisplayMember = "Name";
            typeComboBox.ValueMember = "Id";


            var status = context.EquipmentStatuses
                .OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name })
                .ToList();

            statusComboBox.DataSource = status;
            statusComboBox.DisplayMember = "Name";
            statusComboBox.ValueMember = "Id";

            dateLabel.Text = DateTime.Now.ToString("dd.MM.yyyy");

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(serTBox.Text))
            {
                MessageBox.Show("Введите серийный номер");
                return;
            }
            if (string.IsNullOrWhiteSpace(modelTBox.Text))
            {
                MessageBox.Show("Введите модель");
                return;
            }
            if (string.IsNullOrWhiteSpace(nameTBox.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }

            if (typeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип");
                return;
            }
            if (statusComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус");
                return;
            }

            // Создаём Entity - сохраняем ID отдела!
            var newEquip = new Equipment
            {
                TypeId = (int)typeComboBox.SelectedValue,
                SerialNumber = serTBox.Text.Trim(),
                Description = descTBox.Text.Trim(),
                Date = DateOnly.Parse(dateLabel.Text),
                Model = modelTBox.Text.Trim(),
                StatusId = (int)statusComboBox.SelectedValue,
                Name = nameTBox.Text.Trim()
            };

            using (var context = new MyDbContext())
            {
                context.Equipment.Add(newEquip);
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
