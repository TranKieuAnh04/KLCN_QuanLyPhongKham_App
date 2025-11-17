using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ToaThuocChiTietDto
    {
      
            // 🧾 Thông tin bệnh nhân
            public string MABN { get; set; }
            public string TENBN { get; set; }
            public DateTime? NGAYSINH { get; set; }
            public string CCCD { get; set; }
            public string GIOITINH { get; set; }
            public string DIACHI { get; set; }
            public string SDT { get; set; }
            public string EMAIL { get; set; }
            public string THEBHYT { get; set; }

            // 🧑‍⚕️ Phiếu khám
            public string MAPK { get; set; }
            public string MABS { get; set; }
            public string CHANDOAN { get; set; }
            public string KETLUAN { get; set; }
            public DateTime? NGAYKHAM { get; set; }

            // 💊 Toa thuốc
            public string MATT { get; set; }
            public string GHICHU { get; set; }
            public decimal? THANHTIENTT { get; set; }
            public DateTime? NGAYLAP { get; set; }
            public string TRANGTHAI { get; set; }

            // 📦 Danh sách thuốc
            public List<ThuocChiTietDto> DanhSachThuoc { get; set; }
        }
}
