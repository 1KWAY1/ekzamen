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

namespace WinFormsApp1.authorization
{
    public partial class AuthForm : Form
    {
        MyDbContext context;
        int _selectedAuthId = -1;
        public AuthForm()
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

            var auth = from a in context.Authorizations
                       join e in context.Employees on a.EmployeeId equals e.Id
                       join p in context.Posts on a.PostId equals p.Id
                       select new AuthDto
                       {
                           EmployeeId = a.EmployeeId,
                           EmployeeFIO = $"{e.Surname} {e.Name}",
                           Login = a.Login,
                           Password = a.Password,
                           PostName = p.Name
                       };

            dataGridView1.DataSource = auth.ToList();
            searchTextBox.Text = "";
            selectLabel.Text = ""; 
            _selectedAuthId = -1;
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

                string fio = row.Cells["EmployeeFIO"].Value?.ToString() ?? "";
                string login = row.Cells["Login"].Value?.ToString() ?? "";
                int id = Convert.ToInt32(row.Cells["EmployeeId"].Value);

                selectLabel.Text = $"{fio} (Login: {login})";

                _selectedAuthId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var auth = from a in context.Authorizations
                       join emp in context.Employees on a.EmployeeId equals emp.Id
                       join p in context.Posts on a.PostId equals p.Id
                       select new AuthDto
                       {
                           EmployeeId = a.EmployeeId,
                           EmployeeFIO = $"{emp.Surname} {emp.Name}",
                           Login = a.Login,
                           Password = a.Password,
                           PostName = p.Name
                       };


            List<AuthDto> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = auth.Where(x => x.EmployeeId.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Сотрудник":
                    search = auth.Where(x => x.EmployeeFIO == searchTextBox.Text).ToList();
                    break;
                case "Логин":
                    search = auth.Where(x => x.Login == searchTextBox.Text).ToList();
                    break;
                case "Пароль":
                    search = auth.Where(x => x.Password == searchTextBox.Text).ToList();
                    break;
                case "Должность":
                    search = auth.Where(x => x.PostName == searchTextBox.Text).ToList();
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
            var AuthAdd = new AddAuthForm();
            this.Hide();
            AuthAdd.ShowDialog();
            if (AuthAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_selectedAuthId == -1)
            {
                MessageBox.Show("Выберите данные авторизации для удаления");
                return;
            }

            var auth = context.Authorizations.Find(_selectedAuthId);
            if (auth != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить данные этого сотрудника?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.Authorizations.Remove(auth);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_selectedAuthId == -1)
            {
                MessageBox.Show("Выберите сотрудника для редактирования");
                return;
            }

            var auth = context.Authorizations.Find(_selectedAuthId);
            if (auth != null)
            {
                var AuthEdit = new EditAuthForm(auth);
                this.Hide();
                AuthEdit.ShowDialog();
                if (AuthEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (AuthEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    auth.Login = AuthEdit._auth.Login;
                    auth.Password = AuthEdit._auth.Password;
                    auth.PostId = AuthEdit._auth.PostId;

                    context.SaveChanges();

                    MessageBox.Show($"Сотрудник {auth.Login} обновлен");
                }
                DataGridCreate();
            }
        }

    }
}
