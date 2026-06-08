using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.department;
using WinFormsApp1.Models;

namespace WinFormsApp1.post
{
    public partial class PostForm : Form
    {
        int _postId = -1;
        MyDbContext context;
        public PostForm()
        {
            InitializeComponent();
            DataGridCreate();

            var columnNames = dataGridView1.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).ToArray();

            searchComboBox1.Items.AddRange(columnNames);
            searchComboBox1.SelectedIndex = 0;
        }


        private void DataGridCreate()
        {
            context = new MyDbContext();

            dataGridView1.DataSource = context.Posts.ToList();
            searchTextBox.Text = "";
            selectLabel.Text = "";
            _postId = -1;
        }


        private void Close(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void dataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                int id = Convert.ToInt32(row.Cells["Id"].Value);
                string name = row.Cells["Name"].Value?.ToString() ?? "";
                int access_Level = Convert.ToInt32(row.Cells["AccessLevel"].Value);

                selectLabel.Text = $"{name} (Уровень доступа: {access_Level})";

                _postId = id;

                //MessageBox.Show($"Выбран сотрудник: {surname} {name}\nID: {id}");
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            var post = context.Posts.ToList();


            List<Post> search = null;

            switch (searchComboBox1.SelectedItem.ToString())
            {
                case "ID":
                    search = post.Where(x => x.Id.ToString() == searchTextBox.Text).ToList();
                    break;
                case "Имя":
                    search = post.Where(x => x.Name == searchTextBox.Text).ToList();
                    break;
                case "Уровень доступа":
                    search = post.Where(x => x.AccessLevel.ToString() == searchTextBox.Text).ToList();
                    break;
            }
            if (search.Count != 0)
                dataGridView1.DataSource = search;
            else
                MessageBox.Show("По данному запросу не найдено ни 1 должности");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            DataGridCreate();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            var PostAdd = new AddPostForm();
            this.Hide();
            PostAdd.ShowDialog();
            if (PostAdd.DialogResult == DialogResult.OK)
                this.Show();
            DataGridCreate();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (_postId == -1)
            {
                MessageBox.Show("Выберите должность для удаления");
                return;
            }

            var post = context.Posts.Find(_postId);
            if (post != null)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту должность?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    context.Posts.Remove(post);
                    context.SaveChanges();
                }

                DataGridCreate();
            }
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            if (_postId == -1)
            {
                MessageBox.Show("Выберите должность для редактирования");
                return;
            }

            var post = context.Posts.Find(_postId);
            if (post != null)
            {
                var PsotEdit = new EditPostForm(post);
                this.Hide();
                PsotEdit.ShowDialog();
                if (PsotEdit.DialogResult == DialogResult.Cancel)
                    this.Show();
                if (PsotEdit.DialogResult == DialogResult.OK)
                {
                    this.Show();
                    post.Name = PsotEdit._post.Name;
                    post.AccessLevel = PsotEdit._post.AccessLevel;

                    context.SaveChanges();

                    MessageBox.Show($"Должность: {post.Name} (Уровень доступа: {post.AccessLevel}) обновлен");
                }
                DataGridCreate();
            }
        }
    }
}
