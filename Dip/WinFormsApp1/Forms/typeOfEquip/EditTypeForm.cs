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

namespace WinFormsApp1.typeOfEquip
{
    public partial class EditTypeForm : Form
    {
        public TypeOfEquipment _type = null;
        public EditTypeForm(TypeOfEquipment type)
        {
            InitializeComponent();
            _type = type;
            Loading();
        }

        private void Loading()
        {
            var context = new MyDbContext();
            nameTBox.Text = _type.Name;
            if (_type.Description != null) 
                descriptionTBox.Text = _type.Description.ToString();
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

            var newType = new TypeOfEquipment
            {
                Id = _type.Id,
                Name = nameTBox.Text.Trim(),
                Description = descriptionTBox.Text.Trim(),
            };

            if (_type != newType)
            {
                _type = newType;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }
    }
}
