namespace PhongKhamAPI.Dtos
{
    public class NhanVienDto
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string GioiTinh { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string MaDonVi { get; set; }
        public string TenDonVi { get; set; }
        public string TenQuyen { get; set; }
        public string TenNguoiQuanLy { get; set; }
        public string TenVaiTro { get; set; }
        public string HinhAnh { get; set; } // tên file ảnh
       
    }
}
