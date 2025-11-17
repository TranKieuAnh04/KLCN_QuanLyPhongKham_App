using System;
using System.Collections.Generic;
using System.Drawing;
namespace PhongKham.Models
{
   

    public class NhanVienChiTietDto
{
    public string MaNV { get; set; }
    public string TenNV { get; set; }
    public string GioiTinh { get; set; }
    public DateTime? NgaySinh { get; set; }
    public string SDT { get; set; }
    public string Email { get; set; }
    public string MaDonVi { get; set; }
    public string TenDonVi { get; set; }       // nullable
    public string MaQuyen { get; set; }
    public string TenQuyen { get; set; }       // nullable
        public string MaNVQuanLy { get; set; } = "";


        public string TenNVQuanLy { get; set; }    // nullable
    public string MaLoaiNhanVien { get; set; }
    public string LoaiNhanVien { get; set; }
   // public string HinhAnh { get; set; } // tên file
    //public Image ImageObject { get; set; } // property kiểu Image để binding
        public List<TaiKhoanDto> TaiKhoans { get; set; }
}

}
