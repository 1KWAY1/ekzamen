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

namespace WinFormsApp1.MoveHistory
{
    public partial class EditMoveHistoryForm : Form
    {
        public MovementHistory _history = null;
        public EditMoveHistoryForm(MovementHistory move)
        {
            InitializeComponent();
            _history = move;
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
            empComboBox.SelectedValue = _history.EmployeeId;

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
            equipComboBox.SelectedValue = _history.EquipmentId;

            if (_history.Description != null)
                descriptionTBox.Text = _history.Description.ToString();

            dateLabel.Text = _history.Date.ToString();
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
            if (string.IsNullOrWhiteSpace(descriptionTBox.Text))
            {
                MessageBox.Show("Введите комментарий");
                return;
            }

            var newHistory = new MovementHistory
            {
                Id = _history.Id,
                EquipmentId = (int)equipComboBox.SelectedValue,
                EmployeeId = (int)empComboBox.SelectedValue,
                Date = DateOnly.Parse(dateLabel.Text),
                Description = descriptionTBox.Text
            };

            if (_history != newHistory)
            {
                _history = newHistory;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }

    }
}
