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

namespace WinFormsApp1.employee
{
    public partial class EditEmpForm : Form
    {
        public Employee _emp = null;
        public EditEmpForm(Employee emp)
        {
            InitializeComponent();
            _emp = emp;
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
            depComboBox.SelectedValue = _emp.DepartmentId;

            nameTBox.Text = _emp.Name;
            fnameTBox.Text = _emp.FatherName;
            snameTBox.Text = _emp.Surname;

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
            var newEmployee = new Employee
            {
                Name = nameTBox.Text.Trim(),
                Surname = snameTBox.Text.Trim(),
                FatherName = string.IsNullOrWhiteSpace(fnameTBox.Text)
                    ? null
                    : fnameTBox.Text.Trim(),
                DepartmentId = (int)depComboBox.SelectedValue  
            };

            if (_emp.Name != newEmployee.Name || _emp.Surname != newEmployee.Surname || _emp.FatherName != newEmployee.FatherName ||
                _emp.DepartmentId != newEmployee.DepartmentId)
            {
                _emp = newEmployee;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }
    }
}
