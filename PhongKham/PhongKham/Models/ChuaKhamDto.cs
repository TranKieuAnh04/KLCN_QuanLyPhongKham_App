using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ChuaKhamDto
    {
        public int? STT { get; set; }
        public string MaBN { get; set; }
        public string TenBN { get; set; }
        public string GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public string CCCD { get; set; }
        public string TrieuChung { get; set; }
        public DateTime? NgayTiepNhan { get; set; }
        public string TrangThai { get; set; }
        public string TheBHYT { get; set; }

    }
}
