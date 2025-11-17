using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ThongKeHoaDonDto
    {
        public string MaDonVi { get; set; }
        public string TenDonVi { get; set; }

        public ChiTietDto ChiTietLichKham { get; set; }
        public ChiTietDto PhieuChiDinh { get; set; }
        public ChiTietDto ToaThuoc { get; set; }

        public decimal TongTatCa { get; set; }
        public int TongSoLuongTatCa { get; set; }
    }

    public class ChiTietDto
    {
        public decimal TongTien { get; set; }
        public int SoLuong { get; set; }
    }

}
