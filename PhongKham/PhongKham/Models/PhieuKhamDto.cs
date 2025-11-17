using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class PhieuKhamDto
    {
        public string Mapk { get; set; }
        public string Mabn { get; set; }
        public string TrieuChung { get; set; }
        public string TenBenhNhan { get; set; }
        public string Mabs { get; set; }
        public string TenBacSi { get; set; }
        public string Chandoan { get; set; }
        public string Ketluan { get; set; }
        // public string Ngaykham { get; set; }

        public string TenBN { get; set; }
        public string Trangthai { get; set; }
        public DateTime NgayKham { get; set; }
        public DateTime NgayTiepNhan { get; set; }
    }
}
