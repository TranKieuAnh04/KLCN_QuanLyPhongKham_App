using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ChiTietDichVuDto
    {
        public string MADV { get; set; }       // Mã dịch vụ
        public string MOTA { get; set; }       // Mô tả
        public string TENDV { get; set; }      // Tên dịch vụ
        public decimal DONGIADV { get; set; }  // Đơn giá
    }

}
