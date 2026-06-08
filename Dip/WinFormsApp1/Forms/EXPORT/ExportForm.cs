using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    public partial class ExportForm : Form
    {
        public string SelectedFormat { get; private set; }
        public ExportForm()
        {
            InitializeComponent();
        }
        private void btnCsv_Click(object sender, EventArgs e)
        {
            SelectedFormat = "CSV";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHtml_Click(object sender, EventArgs e)
        {
            SelectedFormat = "HTML";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            SelectedFormat = "PDF";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
