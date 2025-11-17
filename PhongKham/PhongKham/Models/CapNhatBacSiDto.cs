using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class CapNhatBacSiDto
    {
        public string MaBS { get; set; }
        public string TenBS { get; set; }
        public string GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string MaDonVi { get; set; }
        public string MaQuyen { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public string MaTruongKhoa { get; set; } // có thể null
        public List<TaiKhoanDto> TaiKhoans { get; set; }
    }
}
