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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1.application
{
    public partial class AddApplicationForm : Form
    {
        int _empId = -1;
        public AddApplicationForm(int empId)
        {
            InitializeComponent();
            _empId = empId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(topicTBox.Text))
            {
                MessageBox.Show("Введите тему");
                return;
            }

            // Создаём Entity - сохраняем ID отдела!
            var newApplication = new Models.Application
            {
                Date = DateOnly.Parse(DateTime.Now.ToString("dd.MM.yyyy")),
                StatusId = 13,
                Topic = topicTBox.Text.Trim(),
                EmployeeId = _empId,
                Description = descTBox.Text.Trim()
            };

            using (var context = new MyDbContext())
            {
                context.Applications.Add(newApplication);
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
