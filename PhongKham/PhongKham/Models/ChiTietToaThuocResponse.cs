using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhongKham.Models
{
    public class ChiTietToaThuocResponse
    {
        public ToaThuocDto ToaThuoc { get; set; }
        public List<ChiTietThuocDto> ChiTietThuoc { get; set; }
    }
}
