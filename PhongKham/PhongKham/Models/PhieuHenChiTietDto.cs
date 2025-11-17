using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.ApiServices
{
    public class PhieuHenChiTietDto
    {
        public string Madk { get; set; }
        public string Mabn { get; set; }
        public string Tenbn { get; set; }
        public string Cccd { get; set; }
        public string Sdt { get; set; }
        public string TrieuChung { get; set; }
        public string Mabs { get; set; }
        public string Tenbs { get; set; }
        public DateTime? NgayGioKham { get; set; }
        public DateTime? NgayGioDangKy { get; set; }
        public string TrangThai { get; set; }
    }

}
