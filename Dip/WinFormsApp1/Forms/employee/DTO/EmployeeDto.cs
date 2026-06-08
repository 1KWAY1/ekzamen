using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.employee.DTO
{
    internal class EmployeeDto
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Имя")]
        public string Name { get; set; } = null!;

        [DisplayName("Фамилия")]
        public string Surname { get; set; } = null!;

        [DisplayName("Отчество")]
        public string? FatherName { get; set; }

        [DisplayName("Отдел")]
        public string DepartmentName { get; set; } = null!;

        [DisplayName("Цех")]
        public int WorkshopNumber { get; set; }
    }
}
