using Microsoft.AspNetCore.Identity;
using WinFormsApp1.employee;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        MyDbContext context;
        public Form1()
        {
            InitializeComponent();
            context = new MyDbContext();
        }

        private void Enter_Click(object sender, EventArgs e)
        {
            var hasher = new PasswordHasher<IdentityUser>();


            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show($"Заполните пустые поля");
                /*var main = new MainForm(1, 1);
                //var main = new EmployeeForm();
                *//*this.Hide();
                main.ShowDialog();
                if (main.DialogResult == DialogResult.OK)
                    this.Show();*/
                return;
            }
            Authorization root = context.Authorizations.FirstOrDefault(x => x.Login == textBox1.Text);
            if (root == null)
            {
                MessageBox.Show("Введен неверный логин или пароль");
                return;
            }


            var result = hasher.VerifyHashedPassword(null, root.Password, textBox2.Text);

            if (root != null && result == PasswordVerificationResult.Success)
            {
                var emp = context.Employees.Where(x => x.Id == root.EmployeeId).FirstOrDefault();

                MessageBox.Show($"Здравствуйте, {emp.Name}");

                int lvl = context.Posts.Where(x => x.Id == root.PostId).Select(x => x.AccessLevel).FirstOrDefault();

                var main = new MainForm(lvl, emp.Id);
                this.Hide();
                main.ShowDialog();
                if (main.DialogResult == DialogResult.OK)
                    this.Show();
            }
            else
                MessageBox.Show("Введен неверный логин или пароль");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
        }
    }
}
