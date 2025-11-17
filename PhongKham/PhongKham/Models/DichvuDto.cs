using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class DichVuDto
    {
        //public string Mapcd { get; set; }
        //public string Mapk { get; set; }
        //public string Madv { get; set; }
        //public string Tendv { get; set; }

        //public string Tendvu { get; set; }
        //public string MAPhong { get; set; }
        //public string Mota { get; set; }

        //public string Tenphong { get; set; }
        //public string KetQua { get; set; }
        //public string HinhAnh { get; set; }
        //public DateTime NGAYLAP { get; set; } = DateTime.Now;
        //public string Trangthai { get; set; }

        public string Mapcd { get; set; }
        public string Mapk { get; set; }
        public string Madv { get; set; }
        public string Tendv { get; set; }

        public string Tendvu { get; set; }
        public string MAPhong { get; set; }
        public string Mota { get; set; }

        public string Tenphong { get; set; }
        public string KetQua { get; set; }
        public string HinhAnh { get; set; }
        public DateTime NGAYLAP { get; set; } = DateTime.Now;
        public string Trangthai { get; set; }


        public string NgayCapNhat { get; set; }
        public decimal DonGia { get; set; }
    }
}
