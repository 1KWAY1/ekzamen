using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Forms.employee.DTO;
using WinFormsApp1.Models;

namespace WinFormsApp1.equipment
{
    public partial class AboutEquipmentForm : Form
    {
        MyDbContext context;
        public AboutEquipmentForm(Equipment _equip)
        {
            InitializeComponent();

            context = new MyDbContext();

            typeLabel.Text = context.TypeOfEquipments.Where(x => x.Id == _equip.TypeId).Select(x => x.Name).FirstOrDefault();
            serLabel.Text = _equip.SerialNumber;
            descLabel.Text = _equip.Description;
            dateLabel.Text = _equip.Date.ToString();
            modelLabel.Text = _equip.Model;
            statusLabel.Text = context.EquipmentStatuses.Where(x => x.Id == _equip.StatusId).Select(x => x.Name).FirstOrDefault();
            nameLabel.Text = _equip.Name;

            var lastMovement = context.MovementHistories
            .Where(m => m.EquipmentId == _equip.InventoryNumb)
            .OrderByDescending(m => m.Date)
            .ThenByDescending(m => m.Id)  
            .FirstOrDefault();

            if (lastMovement == null)
            {
                MessageBox.Show("У данного оборудования еще не было пользователей");
            }
            else
            {
                var emp = context.Employees.Where(x => x.Id == lastMovement.EmployeeId).FirstOrDefault();
                nameEmpLabel.Text = emp.Name;
                sNameLabel.Text = emp.Surname;
                fNameLabel.Text = emp.FatherName;
                depLabel.Text = context.Departments.Where(x => x.Id == emp.DepartmentId).Select(x => x.Name).FirstOrDefault();
            }

            var history = context.MovementHistories.Where(x => x.EquipmentId == _equip.InventoryNumb).ToList();

            dataGridView1.DataSource = history;

        }


    }
}
