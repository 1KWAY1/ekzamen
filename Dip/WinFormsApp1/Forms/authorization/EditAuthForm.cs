using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Forms.authorization.DTO;
using WinFormsApp1.Models;

namespace WinFormsApp1.authorization
{
    public partial class EditAuthForm : Form
    {
        public Authorization _auth = null;
        public EditAuthForm(Authorization auth)
        {
            InitializeComponent();
            _auth = auth;
            Loading();
        }

        private void Loading()
        {
            var context = new MyDbContext();
            var post = context.Posts
                .OrderBy(d => d.Name)
                .Select(d => new { d.Id, d.Name })
                .ToList();

            postComboBox.DataSource = post;
            postComboBox.DisplayMember = "Name";
            postComboBox.ValueMember = "Id";
            postComboBox.SelectedValue = _auth.PostId;

            var fullName = context.Employees.Where(x => x.Id == _auth.EmployeeId).Select(x => new { x.Surname, x.Name }).First();
            fullNameLabel.Text = $"{fullName.Surname} {fullName.Name}";
            logTBox.Text = _auth.Login;
            pswdTBox.Text = _auth.Password;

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
            var hasher = new PasswordHasher<IdentityUser>();

            var result = hasher.VerifyHashedPassword(null, _auth.Password, pswdTBox.Text.Trim());

            string pswd = "";
            if (result == PasswordVerificationResult.Success)
                pswd = _auth.Password;
            else
                pswd = hasher.HashPassword(null, pswdTBox.Text.Trim());

            var newAuthorization = new Authorization
            {
                EmployeeId = _auth.EmployeeId,
                Login = logTBox.Text.Trim(),
                Password = pswd,
                PostId = (int)postComboBox.SelectedValue
            };

            if (_auth != newAuthorization)
            {
                _auth = newAuthorization;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }
    }
}
