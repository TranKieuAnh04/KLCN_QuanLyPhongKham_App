using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ThemNhanVienDto
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }       // Tên nhân viên (bắt buộc)
        public string GioiTinh { get; set; }     // Giới tính (bắt buộc)
        public DateTime? NgaySinh { get; set; }           // Ngày sinh (tùy chọn)
        public string SDT { get; set; }                 // Số điện thoại
        public string Email { get; set; }               // Email
                   // Mô tả thêm
        public string HinhAnh { get; set; }             // Đường dẫn ảnh
        public string MaDonVi { get; set; }             // Mã đơn vị
        public string MaQuyen { get; set; }             // Mã quyền
        public string MaLoaiNV { get; set; }            // Mã loại nhân viên
        public string MaNVQL { get; set; }              // Mã nhân viên quản lý
    }
}
