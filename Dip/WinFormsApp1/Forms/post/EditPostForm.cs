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

namespace WinFormsApp1.post
{
    public partial class EditPostForm : Form
    {
        public Post _post = null;
        public EditPostForm(Post post)
        {
            InitializeComponent();
            _post = post;
            accessLvlcomboBox.Items.AddRange(new object[] { 1, 2, 3 });
            Loading();
        }

        private void Loading()
        {
            var context = new MyDbContext();
            nameTBox.Text = _post.Name;
            accessLvlcomboBox.SelectedItem = _post.AccessLevel;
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

            var newPost = new Post
            {
                Id = _post.Id,
                Name = nameTBox.Text.Trim(),
                AccessLevel = Int32.Parse(accessLvlcomboBox.SelectedItem.ToString())
            };

            if (_post != newPost)
            {
                _post = newPost;
                this.DialogResult = DialogResult.OK;
            }
            Close();
        }

    }
}
