using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.MoveHistory.DTO
{
    internal class MoveHistoryDto
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Оборудование")]
        public string EquipmentName { get; set; }

        [DisplayName("Сотрудник")]
        public string EmployeeFIO { get; set; }

        [DisplayName("Дата")]
        public DateOnly Date { get; set; }

        [DisplayName("Комментарий")]
        public string Description { get; set; }

    }
}
