namespace PhongKhamAPI.Dtos
{
    public class BacSiChiTietDto
    {
        public string MaBS { get; set; }
        public string TenBS { get; set; }
        public string GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }

        public string MaDonVi { get; set; }
        public string TenDonVi { get; set; }

        public string MaQuyen { get; set; }
        public string TenQuyen { get; set; }

        public string MaTruongKhoa { get; set; }
        public string TenTruongKhoa { get; set; }
        // 🔹 Thêm thuộc tính này để chứa danh sách tài khoản
        public List<TaiKhoanDto> TaiKhoans { get; set; }
    }

    // 🔹 Định nghĩa DTO con cho tài khoản
    
}
