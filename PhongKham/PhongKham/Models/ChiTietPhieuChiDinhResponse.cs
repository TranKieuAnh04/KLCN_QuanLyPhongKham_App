using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.ApiServices
{
    public class ChiTietPhieuChiDinhResponse
    {
        public PhieuChiDinhChuaThanhToanDto PhieuChiDinh { get; set; }
        public List<ChiTietDichVuDto> ChiTietDichVu { get; set; }
    }
}
