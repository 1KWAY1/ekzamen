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

namespace WinFormsApp1.typeOfEquip
{
    public partial class AddTypeForm : Form
    {
        public AddTypeForm()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTBox.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }

            var newType = new TypeOfEquipment
            {
                Name = nameTBox.Text.Trim(),
                Description = descriptionTBox.Text.Trim()
            };

            using (var context = new MyDbContext())
            {
                context.TypeOfEquipments.Add(newType);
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
