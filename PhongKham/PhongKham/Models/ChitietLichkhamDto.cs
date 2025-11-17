using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PhongKham.Models
{
    public class ChitietLichkhamDto
    {
        public string Maptn { get; set; }
        public string Mabn { get; set; }
        public string Tenbn { get; set; }
        public string Cccd { get; set; } 
        public int? Stt { get; set; }
        public string Trieuchung { get; set; }
        public string Maphong { get; set; }
        public string Tenphong { get; set; }
        public string Manv { get; set; }
        public decimal? Thanhtientn { get; set; }
        public string Trangthai { get; set; }
        public DateTime? Ngaytiepnhan { get; set; }
        public string Madonvi { get; set; }   // từ DonviPhong
        public string Tendonvi { get; set; }  // từ Donvi

    }
}
