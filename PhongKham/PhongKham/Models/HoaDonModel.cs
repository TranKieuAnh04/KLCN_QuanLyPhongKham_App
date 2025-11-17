using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class HoaDonModel
    {
        public string MAHD { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
        public string MABN { get; set; }
        public string MANV { get; set; }
        public string MAPK { get; set; }
        public string MAPTN { get; set; }
        public string MAPCD { get; set; }
        public string MATT { get; set; }
        public decimal THANHTIENHD { get; set; }
    }
}
