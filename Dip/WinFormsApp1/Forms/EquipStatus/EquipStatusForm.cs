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
using WinFormsApp1.typeOfEquip;

namespace WinFormsApp1.EquipStatus
{
    public partial class EquipStatusForm : Form
    {
        MyDbContext context;
        int _statusId = -1;
        public EquipStatusForm()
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

            dataGridView1.DataSource = context.EquipmentStatuses.OrderBy(x => x.Id).ToList();
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _statusId = -1;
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

                selectLabel.Text = $"{name} (ID: {id})";

                _statusId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var statusEquip = context.EquipmentStatuses.ToList();

            List<EquipmentStatus> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = statusEquip.Where(x => x.Id.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Статус":
                    search = statusEquip.Where(x => x.Name == searchTextBox.Text).ToList();
                    break;
            }
            if (search.Count != 0)
                dataGridView1.DataSource = search;
            else
                MessageBox.Show("По данному запросу не найдено ни 1 статуса");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            DataGridCreate();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            var statusEquipAdd = new AddStatusEquipForm();
            this.Hide();
            statusEquipAdd.ShowDialog();
            if (statusEquipAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_statusId == -1)
            {
                MessageBox.Show("Выберите статус для удаления");
                return;
            }

            var type = context.EquipmentStatuses.Find(_statusId);
            if (type != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот статус?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.EquipmentStatuses.Remove(type);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_statusId == -1)
            {
                MessageBox.Show("Выберите статус для редактирования");
                return;
            }

            var statusEquip = context.EquipmentStatuses.Find(_statusId);
            if (statusEquip != null)
            {
                var statusEquipEdit = new EditStatusEquipForm(statusEquip);
                this.Hide();
                statusEquipEdit.ShowDialog();
                if (statusEquipEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (statusEquipEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    statusEquip.Name = statusEquipEdit._equipStatus.Name;

                    context.SaveChanges();

                    MessageBox.Show($"Название: {statusEquip.Name} (ID: {statusEquip.Id}) обновлен");
                }
                DataGridCreate();
            }
        }

    }
}
