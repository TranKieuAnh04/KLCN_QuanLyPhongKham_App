namespace PhongKhamAPI.Dtos
{
    //public class ToaThuocRequest
    //{
    //    public string MaPK { get; set; }
    //    public string MaBN { get; set; }
    //    public string MaBS { get; set; }
    //    public string GhiChu { get; set; }
    //    public List<ChiTietThuocRequest> DanhSachThuoc { get; set; }
    //}


    public class ToaThuocRequest
    {
        public string? Mapk { get; set; } // có thể null -> sẽ tạo mới
        public string Mabn { get; set; } = null!;
        public string Mabs { get; set; } = null!;
        public string Matt { get; set; } = null!;
        public string? Ghichu { get; set; }
        // 🔹 Thêm mới:
        public string? Trangthai { get; set; }
        public List<ChiTietThuocRequest> DanhSachThuoc { get; set; } = new();
    }
}
