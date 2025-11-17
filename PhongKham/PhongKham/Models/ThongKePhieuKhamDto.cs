using System;
using System.Collections.Generic;

namespace PhongKham.Models
{
    // DTO chính để nhận kết quả từ API ThongKePhieuKham
    public class ThongKePhieuKhamDto
    {
        public string MaDonVi { get; set; } = string.Empty;  // mã đơn vị

        // Chỉ điền nếu thống kê theo ngày
        public string Ngay { get; set; } = string.Empty;

        // Chỉ điền nếu thống kê theo tháng
        public int Thang { get; set; }
        public int Nam { get; set; }

        // Thống kê tổng theo ngày/tháng/năm
        public int TongPhieuKhamNgay { get; set; }
        public int TongPhieuKhamThang { get; set; }
        public int TongPhieuKhamNam { get; set; }
        public int TongPhieuKhamDonVi { get; set; }

        // Thống kê chi tiết 12 tháng khi thống kê theo năm
        public List<ChiTietThangDto> ChiTietThang { get; set; } = new List<ChiTietThangDto>();

        // Nếu thống kê toàn bộ mà không truyền tham số
        public int TongPhieuKham { get; set; }
    }

    // DTO chi tiết theo từng tháng
    public class ChiTietThangDto
    {
        public int Thang { get; set; }
        public int TongPhieuKham { get; set; }
    }
}
