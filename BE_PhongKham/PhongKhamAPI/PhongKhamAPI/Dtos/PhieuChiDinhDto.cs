namespace PhongKhamAPI.Dtos
{
    public class PhieuChiDinhDto
    {
        public string MaPCD { get; set; }
        public string MaPK { get; set; }
        public string MaBN { get; set; }
        public string TenBN { get; set; }
        public DateTime? NgayLap { get; set; }  // ✅ Cho phép null
        public decimal ThanhTienCD { get; set; }
        public string TrangThai { get; set; }
    }
}
