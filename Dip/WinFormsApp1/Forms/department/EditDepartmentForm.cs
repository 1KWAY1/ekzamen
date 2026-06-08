using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1.department
{
    public partial class EditDepartmentForm : Form
    {
        public Department _dep = null;
        public EditDepartmentForm(Department dep)
        {
            InitializeComponent();
            _dep = dep;
            Loading();
        }


        private void Loading()
        {
            var context = new MyDbContext();
            nameTBox.Text = _dep.Name;
            workshopTBox.Text = _dep.WorkshopNumber.ToString();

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
            if (string.IsNullOrWhiteSpace(nameTBox.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (string.IsNullOrWhiteSpace(workshopTBox.Text))
            {
                MessageBox.Show("Введите номер цеха");
                return;
            }
            if (!int.TryParse(workshopTBox.Text, out _))
            {
                MessageBox.Show("Номер цеха должен быть в виде числа");
                return;
            }

            var newAuthorization = new Department
            {
                Id = _dep.Id,
                Name = nameTBox.Text.Trim(),
                WorkshopNumber = Int32.Parse(workshopTBox.Text.Trim())
            };

            if (_dep != newAuthorization)
            {
                _dep = newAuthorization;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }
    }
}
