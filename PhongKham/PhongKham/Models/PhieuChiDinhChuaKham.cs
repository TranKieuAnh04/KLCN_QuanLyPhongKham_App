using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class PhieuChiDinhChuaKham
    {
        public string MaPCD { get; set; }
        public string MaPK { get; set; }
        public string MaBN { get; set; }
        public string TenBN { get; set; }
        public DateTime? NgayLap { get; set; }   // ✅
        public decimal ThanhTienCD { get; set; }
        public string TrangThai { get; set; }
    }
}
