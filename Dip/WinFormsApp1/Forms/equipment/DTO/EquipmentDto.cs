using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.equipment.DTO
{
    internal class EquipmentDto
    {
        [DisplayName("Инвентраный номер")]
        public int InventoryNumb { get; set; }

        [DisplayName("Тип")]
        public string TypeName { get; set; }

        [DisplayName("Серийный номер")]
        public string SerialNumber { get; set; }

        [DisplayName("Описание")]
        public string? Description { get; set; }

        [DisplayName("Дата")]
        public DateOnly DateIn { get; set; }

        [DisplayName("Модель")]
        public string Model { get; set; }

        [DisplayName("Статус")]
        public string StatusName { get; set; }

        [DisplayName("Название")]
        public string Name { get; set; }
    }
}
