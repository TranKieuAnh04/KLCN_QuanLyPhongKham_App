using PhongKhamAPI.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ToaChiDinhRequest
    {
        public string MAPCD { get; set; } = string.Empty;
        public string MAPK { get; set; } = string.Empty;
        public string MABN { get; set; } = string.Empty;
        public string MOTA { get; set; } = string.Empty;
        public string MABS { get; set; } = string.Empty;
        public string TRANGTHAI { get; set; } = "Chưa thanh toán";
        public DateTime NGAYLAP { get; set; } = DateTime.Now;
        // public string MAPHONG { get; set; } = string.Empty;
        // Sửa lỗi target-typed new
        public List<ChiTietCDRequest> DanhSachDV { get; set; } = new List<ChiTietCDRequest>();
    }
}
