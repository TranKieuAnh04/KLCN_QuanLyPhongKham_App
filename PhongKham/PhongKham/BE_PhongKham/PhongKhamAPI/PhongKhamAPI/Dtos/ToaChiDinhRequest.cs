namespace PhongKhamAPI.Dtos
{
    public class ToaChiDinhRequest
    {
        public string MAPCD { get; set; } = string.Empty;
        public string MAPK { get; set; } = string.Empty;
        public string MABN { get; set; } = string.Empty;
        public string MABS { get; set; } = string.Empty;
        public string TRANGTHAI { get; set; } = "Chưa thanh toán";
        public string MOTA { get; set; } = string.Empty;
        public DateTime NGAYLAP { get; set; } = DateTime.Now;
        // public string MAPHONG { get; set; } = string.Empty;
        public List<ChiTietCDRequest> DanhSachDV { get; set; } = new();
    }
}
