using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ToaThuocRequest
    {
        //public string MaPK { get; set; }
        //public string MaTT { get; set; }
        //public string MaBN { get; set; }
        //public string MaBS { get; set; }
        //public string GhiChu { get; set; }
        //public string Trangthai { get; set; }
        //public List<ChiTietThuocRequest> DanhSachThuoc { get; set; }
        public string mapk { get; set; }     // Mã phiếu khám
        public string matt { get; set; }     // Mã toa thuốc
        public string mabn { get; set; }     // Mã bệnh nhân
        public string mabs { get; set; }     // Mã bác sĩ
        public string ghichu { get; set; }   // Ghi chú
        public string trangthai { get; set; } // Trạng thái
        public List<ChiTietThuocRequest> danhSachThuoc { get; set; } // Danh sách thuốc
    }
}
