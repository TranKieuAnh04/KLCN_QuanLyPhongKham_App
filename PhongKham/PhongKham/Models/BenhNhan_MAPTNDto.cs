using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class BenhNhan_MAPTNDto
    {
        public string MaPTN { get; set; }   // ✅ Thêm
        public string MaBN { get; set; }
        public string TenBN { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string CCCD { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string BHYT { get; set; }
    }
}
