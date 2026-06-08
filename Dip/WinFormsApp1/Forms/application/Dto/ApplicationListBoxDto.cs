using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Forms.application.Dto
{
    internal class ApplicationListBoxDto
    {
        public int Id { get; set; }
        public string Topic { get; set; } = null!;
        public int StatusId { get; set; }  // 1 - новая, 2 - в работе, 3 - выполнена
    }
}
