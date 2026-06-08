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

namespace WinFormsApp1.employee
{
    public partial class AboutEmpForm : Form
    {
        MyDbContext context;
        public AboutEmpForm(Employee emp)
        {
            InitializeComponent();
            context = new MyDbContext();

            nameLabel.Text = emp.Name;
            sNameLabel.Text = emp.Surname;
            fNameLabel.Text = emp.FatherName;
            depLabel.Text = context.Departments.Where(x => x.Id == emp.DepartmentId).Select(x => x.Name).First();

            //Получение индексов оборудования, если оно используется данным сотрудником
            var equipmentIds = context.MovementHistories
                .GroupBy(m => m.EquipmentId)
                .Where(g => g.OrderByDescending(m => m.Date).ThenByDescending(m => m.Id).First().EmployeeId == emp.Id)
                .Select(g => g.Key)
                .ToList();

            var equipmentRes = context.Equipment
                .Where(e => equipmentIds.Contains(e.InventoryNumb))
                .Join(context.EquipmentStatuses,
                    e => e.StatusId,
                    s => s.Id,
                    (e, s) => new EquipmentListDto
                    {
                        InventoryNumber = e.InventoryNumb,
                        Name = e.Name,
                        Model = e.Model,
                        SerialNumber = e.SerialNumber,
                        Status = s.Name
                    })
                .ToList();

            dataGridView1.DataSource = equipmentRes;

            



            
        }
    }
}
