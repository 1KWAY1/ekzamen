using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.department;
using WinFormsApp1.employee;
using WinFormsApp1.Forms.employee.DTO;
using WinFormsApp1.Models;

namespace WinFormsApp1.depatment
{
    public partial class DepartmentForm : Form
    {
        MyDbContext context;
        int _depId = -1;
        public DepartmentForm()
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

            dataGridView1.DataSource = context.Departments.ToList();
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _depId = -1;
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
                int workshopNumb = Convert.ToInt32(row.Cells["Id"].Value);

                selectLabel.Text = $"{name} (ID: {id})";

                _depId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var dep = context.Departments.ToList();


            List<Department> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = dep.Where(x => x.Id.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Имя":
                    search = dep.Where(x => x.Name == searchTextBox.Text).ToList();
                    break;
                case "Номер цеха":
                    search = dep.Where(x => x.WorkshopNumber.ToString() == searchTextBox.Text).ToList();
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
            var DepartmentAdd = new AddDepartmentForm();
            this.Hide();
            DepartmentAdd.ShowDialog();
            if (DepartmentAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_depId == -1)
            {
                MessageBox.Show("Выберите отдел для удаления");
                return;
            }

            var dep = context.Departments.Find(_depId);
            if (dep != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот отдел?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.Departments.Remove(dep);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_depId == -1)
            {
                MessageBox.Show("Выберите отдел для редактирования");
                return;
            }

            var dep = context.Departments.Find(_depId);
            if (dep != null)
            {
                var DepEdit = new EditDepartmentForm(dep);
                this.Hide();
                DepEdit.ShowDialog();
                if (DepEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (DepEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    dep.Name = DepEdit._dep.Name;
                    dep.WorkshopNumber = DepEdit._dep.WorkshopNumber;

                    context.SaveChanges();

                    MessageBox.Show($"Отдел {dep.Name} (Цех: {dep.WorkshopNumber}) обновлен");
                }
                DataGridCreate();
            }
        }

    }

}

