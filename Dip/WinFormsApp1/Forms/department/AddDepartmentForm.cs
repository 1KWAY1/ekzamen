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

namespace WinFormsApp1.department
{
    public partial class AddDepartmentForm : Form
    {
        public AddDepartmentForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTBox.Text))
            {
                MessageBox.Show("Введите имя");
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


            var newDepartment = new Department
            {
                Name = nameTBox.Text.Trim(),
                WorkshopNumber = Int32.Parse(workshopTBox.Text.Trim())
            };

            using (var context = new MyDbContext())
            {
                context.Departments.Add(newDepartment);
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
