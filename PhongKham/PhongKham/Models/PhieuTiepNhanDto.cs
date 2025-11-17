using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class PhieuTiepNhanDto
    {
        public string Maptn { get; set; }
        public int Stt { get; set; }
        public string Trieuchung { get; set; }
        public string Maphong { get; set; }
        public DateTime Ngaytiepnhan { get; set; }
        public decimal Thanhtientn { get; set; }
    }
}
