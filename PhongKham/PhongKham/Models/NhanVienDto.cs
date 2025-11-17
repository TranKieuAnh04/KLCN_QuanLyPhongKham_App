using System;
using System.Drawing;

namespace PhongKham.Models
{
    public class NhanVienDto
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string TenDonVi { get; set; }
        public string TenQuyen { get; set; }
        public string TenNguoiQuanLy { get; set; }
        public string TenVaiTro { get; set; }
        public string HinhAnh { get; set; } // tên file ảnh
        public Image ImageObject { get; set; } // property kiểu Image để binding
    }
}
