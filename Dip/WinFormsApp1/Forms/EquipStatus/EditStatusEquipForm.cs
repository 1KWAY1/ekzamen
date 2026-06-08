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

namespace WinFormsApp1.EquipStatus
{
    public partial class EditStatusEquipForm : Form
    {
        public EquipmentStatus _equipStatus = null;

        public EditStatusEquipForm(EquipmentStatus equipStatus)
        {
            InitializeComponent();
            _equipStatus = equipStatus;
            Loading();
        }

        private void Loading()
        {
            var context = new MyDbContext();
            nameTBox.Text = _equipStatus.Name;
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

            var newEquipStatus = new EquipmentStatus
            {
                Id = _equipStatus.Id,
                Name = nameTBox.Text.Trim()
            };

            if (_equipStatus != newEquipStatus)
            {
                _equipStatus = newEquipStatus;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }

    }
}
