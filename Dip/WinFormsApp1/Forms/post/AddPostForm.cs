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

namespace WinFormsApp1.post
{
    public partial class AddPostForm : Form
    {
        public AddPostForm()
        {
            InitializeComponent();

            accessLvlcomboBox.Items.AddRange(new object[] { 1, 2, 3 });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTBox.Text))
            {
                MessageBox.Show("Введите имя");
                return;
            }
            if (string.IsNullOrWhiteSpace(accessLvlcomboBox.SelectedItem.ToString()))
            {
                MessageBox.Show("Введите уровень доступа");
                return;
            }


            var newPost = new Post
            {
                Name = nameTBox.Text.Trim(),
                AccessLevel = Int32.Parse(accessLvlcomboBox.SelectedItem.ToString())
            };

            using (var context = new MyDbContext())
            {
                context.Posts.Add(newPost);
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
