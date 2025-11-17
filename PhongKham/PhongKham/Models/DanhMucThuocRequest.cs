using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class DanhMucThuocRequest
    {
        public string mathuoc { get; set; }
        public string tenthuoc { get; set; }
        public string hsd { get; set; }
        public int soluongton { get; set; }  // đổi tên từ soluong -> soluongton
        public decimal dongia { get; set; }
        public string donvitinh { get; set; }
        public string ngayCapNhat { get; set; }  // thêm
    }
}
