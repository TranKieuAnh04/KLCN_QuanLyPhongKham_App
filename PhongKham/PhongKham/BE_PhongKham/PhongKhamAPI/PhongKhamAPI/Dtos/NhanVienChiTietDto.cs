using System;
using System.Collections.Generic;

namespace PhongKhamAPI.Dtos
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
        public string TenDonVi { get; set; }
        public string MaQuyen { get; set; }
        public string TenQuyen { get; set; }
        public string? MaNVQuanLy { get; set; }
        public string TenNVQuanLy { get; set; }
        public string MaLoaiNhanVien { get; set; }
        public string LoaiNhanVien { get; set; }


        // 🔹 Thêm thuộc tính này để chứa danh sách tài khoản
        public List<TaiKhoanDto> TaiKhoans { get; set; }
    }

    // 🔹 Định nghĩa DTO con cho tài khoản
    //public class TaiKhoanDto
    //{
    //    public string TenDangNhap { get; set; }
    //    public string MatKhau { get; set; }
    //    public DateTime? NgayTao { get; set; }
    //}
}
