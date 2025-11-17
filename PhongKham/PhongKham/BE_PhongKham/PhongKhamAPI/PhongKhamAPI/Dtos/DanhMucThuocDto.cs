namespace PhongKhamAPI.Dtos
{
    public class DanhMucThuocDto
    {
        public string Mathuoc { get; set; }
        public string Tenthuoc { get; set; }
        public string Hsd { get; set; }
        public string NgayCapNhat { get; set; }
        public int Soluongton { get; set; }
        public string Donvitinh { get; set; }
        public decimal Dongia { get; set; } // đơn giá nhập vào
    }

}
