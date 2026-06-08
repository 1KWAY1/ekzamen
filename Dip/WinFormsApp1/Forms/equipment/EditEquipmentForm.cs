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
    public partial class EditEquipmentForm : Form
    {
        public Equipment _equip = null;
        public EditEquipmentForm(Equipment equip)
        {
            InitializeComponent();
            _equip = equip;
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
            typeComboBox.SelectedValue = _equip.TypeId;


            var status = context.EquipmentStatuses
                .OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name })
                .ToList();

            statusComboBox.DataSource = status;
            statusComboBox.DisplayMember = "Name";
            statusComboBox.ValueMember = "Id";
            statusComboBox.SelectedValue = _equip.StatusId;

            serTBox.Text = _equip.SerialNumber;
            descTBox.Text = _equip.Description;
            modelTBox.Text = _equip.Model;
            nameTBox.Text = _equip.Name;

            dateLabel.Text = _equip.Date.ToString();
        }

        private void Close(object sender, FormClosedEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
                this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            Loading();
        }

        private void Edit_Click(object sender, EventArgs e)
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

            var newEquip = new Equipment
            {
                InventoryNumb = _equip.InventoryNumb,
                TypeId = (int)typeComboBox.SelectedValue,
                SerialNumber = serTBox.Text.Trim(),
                Description = descTBox.Text.Trim(),
                Model = modelTBox.Text.Trim(),
                Date = DateOnly.Parse(dateLabel.Text),
                StatusId = (int)statusComboBox.SelectedValue,
                Name = nameTBox.Text.Trim()
            };

            if (_equip != newEquip)
            {
                _equip = newEquip;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }

    }
}
