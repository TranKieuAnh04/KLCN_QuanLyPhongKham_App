namespace PhongKhamAPI.Dtos
{
    public class LichLamViecDto
    {
        public string MaBS { get; set; }
        public string TenBS { get; set; }
        public DateTime NgayLamViec { get; set; }
        public string CaLam { get; set; }
        public string MaPhong { get; set; }

        public string MaNV { get; set; }
        public string TenNV { get; set; }

        // Thêm giờ bắt đầu và giờ kết thúc
        public TimeOnly? GioBatDau { get; set; }  // đổi từ TimeSpan
        public TimeOnly? GioKetThuc { get; set; } // đổi từ TimeSpan
    }
}
