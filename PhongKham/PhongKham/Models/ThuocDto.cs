using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ThuocDto
    {
        public string MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string donvitinh { get; set; }
        public int SOLUONGTON { get; set; }  // để int
        public decimal DonGia { get; set; }
        public string ngayCapNhat { get; set; }

        public string hsd { get; set; }



    }
}
