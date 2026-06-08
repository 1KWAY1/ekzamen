using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp1.Models;

namespace WinFormsApp1.employee
{
    public partial class AddEmpForm : Form
    {
        public AddEmpForm()
        {
            InitializeComponent();
            Loading();
        }

        private void Loading()
        {
            var context = new MyDbContext();
            var departments = context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new { d.Id, d.Name })
                .ToList();

            depComboBox.DataSource = departments;
            depComboBox.DisplayMember = "Name";
            depComboBox.ValueMember = "Id";

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTBox.Text))
            {
                MessageBox.Show("Введите имя");
                return;
            }

            if (depComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите отдел");
                return;
            }

            // Создаём Entity - сохраняем ID отдела!
            var newEmployee = new Employee
            {
                Name = nameTBox.Text.Trim(),
                Surname = snameTBox.Text.Trim(),
                FatherName = string.IsNullOrWhiteSpace(fnameTBox.Text)
                    ? null
                    : fnameTBox.Text.Trim(),
                DepartmentId = (int)depComboBox.SelectedValue  // ← Берём ID
            };

            using (var context = new MyDbContext())
            {
                context.Employees.Add(newEmployee);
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
