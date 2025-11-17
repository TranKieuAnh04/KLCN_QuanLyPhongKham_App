using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ChiTietThuocRequest
    {
        public string MaThuoc { get; set; }
        public int SoNgayUong { get; set; }
        public int Sang { get; set; }
        public int Trua { get; set; }
        public int Toi { get; set; }
        public int TongSoLuong { get; set; }
    }
}
