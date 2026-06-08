using Microsoft.AspNetCore.Identity;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1.authorization
{
    public partial class AddAuthForm : Form
    {
        public AddAuthForm()
        {
            InitializeComponent();
            Loading();
        }
        private void Close(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void Loading()
        {
            var context = new MyDbContext();

            var emp = context.Employees
                .Where(e => !context.Authorizations.Any(a => a.EmployeeId == e.Id))
                .Select(e => new { e.Id, FullName = $"{e.Surname} {e.Name}" })
                .ToList();

            if (emp.Count == 0)
                MessageBox.Show("Сотрудников без данных не существует");

            fullNameComboBox.DataSource = emp;
            fullNameComboBox.DisplayMember = "fullName";
            fullNameComboBox.ValueMember = "Id";
            fullNameComboBox.SelectedIndex = -1;

            var post = context.Posts
                .OrderBy(d => d.Name)
                .Select(d => new { d.Id, d.Name })
                .ToList();

            postComboBox.DataSource = post;
            postComboBox.DisplayMember = "Name";
            postComboBox.ValueMember = "Id";
            postComboBox.SelectedIndex = -1;


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(logTBox.Text))
            {
                MessageBox.Show("Введите логин");
                return;
            }

            if (postComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность");
                return;
            }

            if (string.IsNullOrWhiteSpace(pswdTBox.Text))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            if (fullNameComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            var hasher = new PasswordHasher<IdentityUser>();

                string hashPswd = hasher.HashPassword(null, pswdTBox.Text.Trim());

            var newAuth = new Authorization
            {
                EmployeeId = (int)fullNameComboBox.SelectedValue,  
                Login = logTBox.Text.Trim(),
                Password = hashPswd,
                PostId = (int)postComboBox.SelectedValue  
            };
            if (newAuth != null)
            {
                var context = new MyDbContext();
                context.Authorizations.Add(newAuth);
                context.SaveChanges();
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
