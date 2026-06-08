using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.employee.DTO
{
    internal class EquipmentListDto
    {
        [DisplayName("Инв. номер")]
        public int InventoryNumber { get; set; }

        [DisplayName("Наименование")]
        public string Name { get; set; } = null!;

        [DisplayName("Модель")]
        public string Model { get; set; } = null!;

        [DisplayName("Серийный номер")]
        public string SerialNumber { get; set; } = null!;

        [DisplayName("Статус")]
        public string Status { get; set; } = null!;
    }
}
