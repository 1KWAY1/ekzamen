using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.typeOfEquip;
using WinFormsApp1.Models;

namespace WinFormsApp1.TypeOfEquip
{
    public partial class TypeOfEquipForm : Form
    {
        MyDbContext context;
        int _typeId = -1;
        public TypeOfEquipForm()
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

            dataGridView1.DataSource = context.TypeOfEquipments.ToList();
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _typeId = -1;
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
                string descripty = row.Cells["Description"].Value.ToString();

                selectLabel.Text = $"{name} (ID: {id})";

                _typeId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var type = context.TypeOfEquipments.ToList();

            List<TypeOfEquipment> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = type.Where(x => x.Id.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Имя":
                    search = type.Where(x => x.Name == searchTextBox.Text).ToList();
                    break;
                case "Описание":
                    search = type.Where(x => x.Description.ToString() == searchTextBox.Text).ToList();
                    break;
            }
            if (search.Count != 0)
                dataGridView1.DataSource = search;
            else
                MessageBox.Show("По данному запросу не найдено ни 1 типа");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            DataGridCreate();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            var TypeAdd = new AddTypeForm();
            this.Hide();
            TypeAdd.ShowDialog();
            if (TypeAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_typeId == -1)
            {
                MessageBox.Show("Выберите отдел для удаления");
                return;
            }

            var type = context.TypeOfEquipments.Find(_typeId);
            if (type != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот тип оборудования?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.TypeOfEquipments.Remove(type);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_typeId == -1)
            {
                MessageBox.Show("Выберите тип оборудования для редактирования");
                return;
            }

            var type = context.TypeOfEquipments.Find(_typeId);
            if (type != null)
            {
                var TypeEdit = new EditTypeForm(type);
                this.Hide();
                TypeEdit.ShowDialog();
                if (TypeEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (TypeEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    type.Name = TypeEdit._type.Name;
                    type.Description = TypeEdit._type.Description;

                    context.SaveChanges();

                    MessageBox.Show($"Название: {type.Name} (ID: {type.Id}) обновлен");
                }
                DataGridCreate();
            }
        }
    }
}
