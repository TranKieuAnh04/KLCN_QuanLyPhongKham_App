namespace PhongKhamAPI.Dtos
{
    public class DangNhapResponse
    {
        public string MaNguoiDung { get; set; }    // MABS hoặc MANV hoặc MATK (Admin)
        public string TenDangNhap { get; set; }    // Tên đăng nhập
        public string VaiTro { get; set; }         // Mô tả quyền (Admin, Bác sĩ, Nhân viên...)
        public string HoTen { get; set; }          // Họ tên đầy đủ của người dùng
        public string MaLoaiNhanVien { get; set; }
        public string? LoaiNhanVien { get; set; }

        public string MaDonVi { get; set; }
        public string TenDonVi { get; set; }
    }
}
