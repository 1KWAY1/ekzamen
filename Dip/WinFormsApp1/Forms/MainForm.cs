using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.application;
using WinFormsApp1.applicationStatus;
using WinFormsApp1.authorization;
using WinFormsApp1.depatment;
using WinFormsApp1.employee;
using WinFormsApp1.equipment;
using WinFormsApp1.EquipStatus;
using WinFormsApp1.Models;
using WinFormsApp1.MoveHistory;
using WinFormsApp1.post;
using WinFormsApp1.TypeOfEquip;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        MyDbContext context;
        int _lvl = -1;
        int _empId;
        public MainForm(int lvl, int empId)
        {
            InitializeComponent();

            context = new MyDbContext();

            NameLabel.Text = context.Employees.Where(x => x.Id == empId).Select(x => x.Name).FirstOrDefault();
            _lvl = lvl;
            _empId = empId;

            switch (lvl)
            {
                case 2:
                    authBtn.Visible = false;
                    departmentBtn.Visible = false;
                    postBtn.Visible = false;
                    typeEquipBtn.Visible = false;
                    statusEquipBtn.Visible = false;
                    statusApplicationBtn.Visible = false;
                    break;
                case 3:
                    employeeBtn.Visible = false;
                    authBtn.Visible = false;
                    departmentBtn.Visible = false;
                    postBtn.Visible = false;
                    typeEquipBtn.Visible = false;
                    statusEquipBtn.Visible = false;
                    moveHistoryBtn.Visible = false;
                    statusApplicationBtn.Visible = false;
                    break;
            }
        }

        private void Close(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        //---------------------------------------------------------

        private void employee_click(object sender, EventArgs e)
        {
            var Employee = new EmployeeForm();
            this.Hide();
            Employee.ShowDialog();
            if (Employee.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void auth_click(object sender, EventArgs e)
        {
            var Auth = new AuthForm();
            this.Hide();
            Auth.ShowDialog();
            if (Auth.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void post_click(object sender, EventArgs e)
        {
            var post = new PostForm();
            this.Hide();
            post.ShowDialog();
            if (post.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void department_click(object sender, EventArgs e)
        {
            var dep = new DepartmentForm();
            this.Hide();
            dep.ShowDialog();
            if (dep.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        //---------------------------------------------------------

        private void equip_click(object sender, EventArgs e)
        {
            var equip = new EquipmentForm();
            this.Hide();
            equip.ShowDialog();
            if (equip.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void typeEquip_click(object sender, EventArgs e)
        {
            var type = new TypeOfEquipForm();
            this.Hide();
            type.ShowDialog();
            if (type.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void statusEquip_click(object sender, EventArgs e)
        {
            var equipStatus = new EquipStatusForm();
            this.Hide();
            equipStatus.ShowDialog();
            if (equipStatus.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void moveHistory_click(object sender, EventArgs e)
        {
            var moveHistory = new MoveHistoryForm();
            this.Hide();
            moveHistory.ShowDialog();
            if (moveHistory.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        //---------------------------------------------------------------------

        private void application_click(object sender, EventArgs e)
        {
            var application = new ApplicationForm(_lvl, _empId);
            this.Hide();
            application.ShowDialog();
            if (application.DialogResult == DialogResult.Cancel)
                this.Show();
        }

        private void statusApplication_click(object sender, EventArgs e)
        {
            var appStatus = new ApplicationStatusForm();
            this.Hide();
            appStatus.ShowDialog();
            if (appStatus.DialogResult == DialogResult.Cancel)
                this.Show();
        }
    }
}
