using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class DanhMucThuocDto
    {
        public string MATHUOC { get; set; }
        public string TENTHUOC { get; set; }
        public string HSD { get; set; }
        public string NGAYCAPNHAT { get; set; }
        public int SOLUONGTON { get; set; }
        public decimal DONGIA { get; set; }
        public string DONVITINH { get; set; }
    }
}
