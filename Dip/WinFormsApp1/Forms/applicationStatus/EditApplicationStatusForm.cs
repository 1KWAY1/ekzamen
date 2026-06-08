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

namespace WinFormsApp1.applicationStatus
{
    public partial class EditApplicationStatusForm : Form
    {
        public ApplicationStatus _status = null;
        public EditApplicationStatusForm(ApplicationStatus status)
        {
            InitializeComponent();
            _status = status;
            Loading();
        }

        private void Loading()
        {
            nameTBox.Text = _status.Name;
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

            var newStatus = new ApplicationStatus
            {
                Id = _status.Id,
                Name = nameTBox.Text.Trim()
            };

            if (_status != newStatus)
            {
                _status = newStatus;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }

    }
}
