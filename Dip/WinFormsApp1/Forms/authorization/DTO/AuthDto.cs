using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.authorization.DTO
{
    internal class AuthDto
    {
        [DisplayName("ID")]
        public int EmployeeId { get; set; }

        [DisplayName("Сотрудник")]
        public string EmployeeFIO { get; set; } = null!;

        [DisplayName("Должность")]
        public string PostName { get; set; } = null!;

        [DisplayName("Логин")]
        public string Login { get; set; } = null!;

        [DisplayName("Пароль")]
        public string Password { get; set; } = null!;

    }
}
