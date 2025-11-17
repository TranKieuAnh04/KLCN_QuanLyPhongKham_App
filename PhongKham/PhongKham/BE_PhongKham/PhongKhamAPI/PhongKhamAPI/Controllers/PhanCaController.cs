using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Dtos;
using PhongKhamAPI.Models;
using System;
using System.Linq;

namespace PhongKhamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhanCaController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public PhanCaController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }
        // 🔹 Hàm tạo mã phân ca tự động: PC001, PC002, ...
        private string TaoMaPhanCaMoi()
        {
            // Lấy mã lớn nhất hiện có
            var last = _context.Bangphancongs
                .OrderByDescending(p => p.Mapc)
                .Select(p => p.Mapc)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(last))
                return "PC001";

            // Cắt phần số
            var numberPart = new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray());
            if (int.TryParse(numberPart, out int number))
                return $"PC{(number + 1):D3}";

            // Nếu không parse được thì quay về mặc định
            return "PC001";
        }

        // ✅ Lấy danh sách phân ca
        [HttpGet]
        public IActionResult GetPhanCa()
        {
            var result = _context.Bangphancongs
                .Include(p => p.MabsNavigation)
                .Include(p => p.MaphongNavigation)
                .Include(p => p.MacaNavigation)
                .Include(p => p.NguoithayNavigation)
                .Select(p => new
                {
                    p.Mapc,
                    p.Mabs,
                    BacSi = p.MabsNavigation != null ? p.MabsNavigation.Tenbs : null,
                    p.Maphong,
                    PhongKham = p.MaphongNavigation != null ? p.MaphongNavigation.Tenphong : null,
                    p.Maca,
                    CaLam = p.MacaNavigation != null ? p.MacaNavigation.Tenca : null,
                    p.Ngaylam,
                    p.Trangthai,
                    NguoiThay = p.NguoithayNavigation != null ? p.NguoithayNavigation.Tenbs : null,
                    p.GhiChu
                })
                .ToList();

            return Ok(result);
        }

        //   // ✅ Thêm mới phân ca
        [HttpPost]
        public IActionResult AddPhanCa([FromBody] Bangphancong pc)
        {
            if (pc == null)
                return BadRequest("Dữ liệu phân ca không hợp lệ!");

            pc.Mapc = TaoMaPhanCaMoi(); // 🔹 Gọi hàm tạo mã tự động

            if (string.IsNullOrEmpty(pc.Trangthai))
                pc.Trangthai = "Đang làm";

            _context.Bangphancongs.Add(pc);
            _context.SaveChanges();

            return Ok("Thêm phân ca thành công!");
        }



        //        [HttpPost("auto-advanced-month")]
        //        public IActionResult AutoPhanCa_TheoQuyTac_TheoThang(
        //    [FromQuery] int nam,
        //    [FromQuery] int thang,
        //    [FromQuery] string maNguoiPhanCa // có thể là mã bác sĩ hoặc mã nhân viên
        //)
        //        {
        //            if (nam < 2000 || thang < 1 || thang > 12)
        //                return BadRequest("❌ Vui lòng nhập năm và tháng hợp lệ!");

        //            // --- XÁC ĐỊNH NGƯỜI GỌI (BÁC SĨ HAY NHÂN VIÊN) --- //
        //            var bacsi = _context.Bacsis
        //                .Include(b => b.MaquyenNavigation)
        //                .FirstOrDefault(b => b.Mabs == maNguoiPhanCa);

        //            var nhanvien = _context.Nhanviens
        //                .Include(nv => nv.MaquyenNavigation)
        //                .FirstOrDefault(nv => nv.Manv == maNguoiPhanCa);

        //            bool laTruongKhoa = bacsi?.MaquyenNavigation?.Motaquyen == "Trưởng khoa";
        //            bool laNVQuanLy = nhanvien?.MaquyenNavigation?.Motaquyen == "Nhân viên quản lý";

        //            if (!laTruongKhoa && !laNVQuanLy)
        //                return BadRequest("❌ Chỉ trưởng khoa hoặc nhân viên quản lý mới được phân ca tự động.");

        //            string madonvi = laTruongKhoa ? bacsi!.Madonvi : nhanvien!.Madonvi;
        //            if (string.IsNullOrEmpty(madonvi))
        //                return BadRequest("❌ Người này chưa thuộc đơn vị nào.");

        //            int soNgay = DateTime.DaysInMonth(nam, thang);
        //            var dsCa = _context.CaLamviecs.Select(c => c.Maca).ToList();

        //            // --- LẤY DANH SÁCH NHÂN SỰ --- //
        //            // Nếu người gọi là trưởng khoa => chỉ phân cho bác sĩ
        //            // Nếu là nhân viên quản lý => phân cho nhân viên thường
        //            var danhSachPhanCa = laTruongKhoa
        //                ? _context.Bacsis
        //                    .Where(b => b.Madonvi == madonvi && b.Mabs != maNguoiPhanCa)
        //                    .Select(b => new { Ma = b.Mabs, Ten = b.Tenbs, LaBacSi = true })
        //                    .ToList()
        //                : _context.Nhanviens
        //                    .Where(nv => nv.Madonvi == madonvi && nv.Manv != maNguoiPhanCa)
        //                    .Select(nv => new { Ma = nv.Manv, Ten = nv.Tennv, LaBacSi = false })
        //                    .ToList();

        //            if (!danhSachPhanCa.Any())
        //                return BadRequest("❌ Không có nhân sự nào trong đơn vị để xếp ca.");

        //            // --- LẤY PHÒNG CỦA ĐƠN VỊ --- //
        //            var dsPhong = _context.DonviPhongs
        //                .Include(dp => dp.MaphongNavigation)
        //                .Where(dp => dp.Madonvi == madonvi)
        //                .Select(dp => new
        //                {
        //                    dp.Maphong,
        //                    Tenphong = dp.MaphongNavigation!.Tenphong
        //                })
        //                .ToList();

        //            if (!dsPhong.Any())
        //                return BadRequest("❌ Đơn vị này chưa có phòng nào.");

        //            // --- LẤY NGHỈ PHÉP, PHÂN CÔNG HIỆN TẠI --- //
        //            var nghipheps = _context.Bangnghipheps
        //                .Select(np => new { np.Mabs, np.Ngaybatdau, np.Ngayketthuc })
        //                .ToList();

        //            var existing = _context.Bangphancongs
        //                .Select(pc => new { pc.Mabs, pc.Manv, pc.Ngaylam, pc.Maca })
        //                .ToList();

        //            bool IsOnLeave(string ma, bool laBacSi, DateOnly date) =>
        //                laBacSi && nghipheps.Any(np => np.Mabs == ma && np.Ngaybatdau <= date && np.Ngayketthuc >= date);

        //            bool HasAssigned(string ma, bool laBacSi, DateOnly date) =>
        //                existing.Any(e =>
        //                    (laBacSi ? e.Mabs == ma : e.Manv == ma) &&
        //                    e.Ngaylam == date);

        //            // --- SINH MÃ PHÂN CÔNG --- //
        //            var last = _context.Bangphancongs.OrderByDescending(p => p.Mapc).Select(p => p.Mapc).FirstOrDefault();
        //            int index = 1;
        //            if (!string.IsNullOrEmpty(last))
        //            {
        //                int.TryParse(new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray()), out index);
        //                index++;
        //            }

        //            var toAdd = new List<Bangphancong>();

        //            // --- XẾP CA --- //
        //            for (int d = 1; d <= soNgay; d++)
        //            {
        //                var dateOnly = new DateOnly(nam, thang, d);

        //                foreach (var phong in dsPhong)
        //                {
        //                    foreach (var ca in dsCa)
        //                    {
        //                        var ungVien = danhSachPhanCa
        //                            .Where(x => !IsOnLeave(x.Ma, x.LaBacSi, dateOnly))
        //                            .Where(x => !HasAssigned(x.Ma, x.LaBacSi, dateOnly))
        //                            .OrderBy(x =>
        //                                existing.Count(e => (x.LaBacSi ? e.Mabs == x.Ma : e.Manv == x.Ma)))
        //                            .FirstOrDefault();

        //                        if (ungVien == null) continue;

        //                        var pc = new Bangphancong
        //                        {
        //                            Mapc = $"PC{index:D4}",
        //                            Maphong = phong.Maphong,
        //                            Maca = ca,
        //                            Ngaylam = dateOnly,
        //                            Trangthai = "Đang làm"
        //                        };

        //                        if (ungVien.LaBacSi)
        //                        {
        //                            pc.Mabs = ungVien.Ma;
        //                            pc.Manv = null;
        //                        }
        //                        else
        //                        {
        //                            pc.Manv = ungVien.Ma;
        //                            pc.Mabs = null;
        //                        }

        //                        toAdd.Add(pc);

        //                        existing.Add(new
        //                        {
        //                            Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                            Manv = ungVien.LaBacSi ? null : ungVien.Ma,
        //                            Ngaylam = dateOnly,
        //                            Maca = ca
        //                        });

        //                        index++;
        //                    }
        //                }
        //            }

        //            // --- LƯU DB --- //
        //            try
        //            {
        //                _context.Bangphancongs.AddRange(toAdd);
        //                _context.SaveChanges();
        //                return Ok($"✅ Đã xếp {toAdd.Count} ca cho {madonvi} (Tháng {thang}/{nam}).");
        //            }
        //            catch (Exception ex)
        //            {
        //                return BadRequest($"❌ Lỗi lưu dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
        //            }
        //        }






        //    [HttpPost("auto-advanced-month")]
        //    public IActionResult AutoPhanCa_TheoQuyTac_TheoThang(
        //        [FromQuery] int nam,
        //        [FromQuery] int thang,
        //        [FromQuery] string maNguoiPhanCa // có thể là mã bác sĩ hoặc mã nhân viên
        //    )
        //    {
        //        if (nam < 2000 || thang < 1 || thang > 12)
        //            return BadRequest("❌ Vui lòng nhập năm và tháng hợp lệ!");

        //        // --- XÁC ĐỊNH NGƯỜI GỌI (BÁC SĨ HAY NHÂN VIÊN) --- //
        //        var bacsi = _context.Bacsis
        //            .Include(b => b.MaquyenNavigation)
        //            .FirstOrDefault(b => b.Mabs == maNguoiPhanCa);

        //        var nhanvien = _context.Nhanviens
        //            .Include(nv => nv.MaquyenNavigation)
        //            .FirstOrDefault(nv => nv.Manv == maNguoiPhanCa);

        //        bool laTruongKhoa = bacsi?.MaquyenNavigation?.Motaquyen == "Trưởng khoa";
        //        bool laNVQuanLy = nhanvien?.MaquyenNavigation?.Motaquyen == "Nhân viên quản lý";

        //        if (!laTruongKhoa && !laNVQuanLy)
        //            return BadRequest("❌ Chỉ trưởng khoa hoặc nhân viên quản lý mới được phân ca tự động.");

        //        string madonvi = laTruongKhoa ? bacsi!.Madonvi : nhanvien!.Madonvi;
        //        if (string.IsNullOrEmpty(madonvi))
        //            return BadRequest("❌ Người này chưa thuộc đơn vị nào.");

        //        int soNgay = DateTime.DaysInMonth(nam, thang);
        //        var dsCa = _context.CaLamviecs.Select(c => c.Maca).ToList();

        //        // --- LẤY DANH SÁCH NHÂN SỰ --- //
        //        // Nếu là trưởng khoa → phân cho tất cả bác sĩ trong khoa (bao gồm trưởng khoa)
        //        // Nếu là nhân viên quản lý → phân cho tất cả nhân viên trong đơn vị (bao gồm chính họ)
        //        var danhSachPhanCa = laTruongKhoa
        //            ? _context.Bacsis
        //                .Where(b => b.Madonvi == madonvi)
        //                .Select(b => new { Ma = b.Mabs, Ten = b.Tenbs, LaBacSi = true })
        //                .ToList()
        //            : _context.Nhanviens
        //                .Where(nv => nv.Madonvi == madonvi)
        //                .Select(nv => new { Ma = nv.Manv, Ten = nv.Tennv, LaBacSi = false })
        //                .ToList();

        //        if (!danhSachPhanCa.Any())
        //            return BadRequest("❌ Không có nhân sự nào trong đơn vị để xếp ca.");

        //        // --- LẤY PHÒNG CỦA ĐƠN VỊ --- //
        //        var dsPhong = _context.DonviPhongs
        //            .Include(dp => dp.MaphongNavigation)
        //            .Where(dp => dp.Madonvi == madonvi)
        //            .Select(dp => new
        //            {
        //                dp.Maphong,
        //                Tenphong = dp.MaphongNavigation!.Tenphong
        //            })
        //            .ToList();

        //        if (!dsPhong.Any())
        //            return BadRequest("❌ Đơn vị này chưa có phòng nào.");

        //        // --- LẤY NGHỈ PHÉP, PHÂN CÔNG HIỆN TẠI --- //
        //        var nghipheps = _context.Bangnghipheps
        //            .Select(np => new { np.Mabs, np.Ngaybatdau, np.Ngayketthuc })
        //            .ToList();

        //        var existing = _context.Bangphancongs
        //            .Select(pc => new { pc.Mabs, pc.Manv, pc.Ngaylam, pc.Maca })
        //            .ToList();

        //        bool IsOnLeave(string ma, bool laBacSi, DateOnly date) =>
        //            laBacSi && nghipheps.Any(np => np.Mabs == ma && np.Ngaybatdau <= date && np.Ngayketthuc >= date);

        //        bool HasAssigned(string ma, bool laBacSi, DateOnly date) =>
        //            existing.Any(e =>
        //                (laBacSi ? e.Mabs == ma : e.Manv == ma) &&
        //                e.Ngaylam == date);
        //        bool HasWorkedLateYesterday(string ma, bool laBacSi, DateOnly date)
        //        {
        //            var yesterday = date.AddDays(-1);
        //            return existing.Any(e =>
        //                (laBacSi ? e.Mabs == ma : e.Manv == ma)
        //                && e.Ngaylam == yesterday
        //                && e.Maca.ToLower().Contains("chiều")); // hoặc kiểm tra mã ca nếu có quy ước rõ
        //        }

        //        // --- SINH MÃ PHÂN CÔNG --- //
        //        var last = _context.Bangphancongs.OrderByDescending(p => p.Mapc).Select(p => p.Mapc).FirstOrDefault();
        //        int index = 1;
        //        if (!string.IsNullOrEmpty(last))
        //        {
        //            int.TryParse(new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray()), out index);
        //            index++;
        //        }

        //        var toAdd = new List<Bangphancong>();

        //        // --- XẾP CA --- //
        //        for (int d = 1; d <= soNgay; d++)
        //        {
        //            var dateOnly = new DateOnly(nam, thang, d);

        //            foreach (var phong in dsPhong)
        //            {
        //                foreach (var ca in dsCa)
        //                {

        //                    //// Lọc người hợp lệ (chưa có ca, không nghỉ)
        //                    //var ungVien = danhSachPhanCa
        //                    //    .Where(x => !IsOnLeave(x.Ma, x.LaBacSi, dateOnly))
        //                    //    .Where(x => !HasAssigned(x.Ma, x.LaBacSi, dateOnly))
        //                    //    .OrderBy(x => existing.Count(e =>
        //                    //        (x.LaBacSi ? e.Mabs == x.Ma : e.Manv == x.Ma)))
        //                    //    .FirstOrDefault();
        //                    var ungVien = danhSachPhanCa
        //.Where(x => !IsOnLeave(x.Ma, x.LaBacSi, dateOnly))
        //.Where(x => !HasAssigned(x.Ma, x.LaBacSi, dateOnly))
        //// 🔽 thêm dòng này để tránh sáng hôm sau làm sau ca chiều
        //.Where(x => !(ca.ToLower().Contains("sáng") && HasWorkedLateYesterday(x.Ma, x.LaBacSi, dateOnly)))
        //.OrderBy(x => existing.Count(e =>
        //    (x.LaBacSi ? e.Mabs == x.Ma : e.Manv == x.Ma)))
        //.FirstOrDefault();

        //                    if (ungVien == null) continue;

        //                    var pc = new Bangphancong
        //                    {
        //                        Mapc = $"PC{index:D4}",
        //                        Maphong = phong.Maphong,
        //                        Maca = ca,
        //                        Ngaylam = dateOnly,
        //                        Trangthai = "Đang làm"
        //                    };

        //                    if (ungVien.LaBacSi)
        //                    {
        //                        pc.Mabs = ungVien.Ma;
        //                        pc.Manv = null;
        //                    }
        //                    else
        //                    {
        //                        pc.Manv = ungVien.Ma;
        //                        pc.Mabs = null;
        //                    }

        //                    toAdd.Add(pc);

        //                    existing.Add(new
        //                    {
        //                        Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                        Manv = ungVien.LaBacSi ? null : ungVien.Ma,
        //                        Ngaylam = dateOnly,
        //                        Maca = ca
        //                    });

        //                    index++;
        //                }
        //            }
        //        }

        //        // --- LƯU DB --- //
        //        try
        //        {
        //            _context.Bangphancongs.AddRange(toAdd);
        //            _context.SaveChanges();
        //            return Ok($"✅ Đã xếp {toAdd.Count} ca (bao gồm cả người phân ca) cho {madonvi} (Tháng {thang}/{nam}).");
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest($"❌ Lỗi lưu dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
        //        }
        //    }



        //    [HttpPost("auto-advanced-month")]
        //    public IActionResult AutoPhanCa_TheoQuyTac_TheoThang(
        //    [FromQuery] int nam,
        //    [FromQuery] int thang,
        //    [FromQuery] string maNguoiPhanCa // mã bác sĩ hoặc nhân viên
        //)
        //    {
        //        if (nam < 2000 || thang < 1 || thang > 12)
        //            return BadRequest("❌ Vui lòng nhập năm và tháng hợp lệ!");

        //        // --- XÁC ĐỊNH NGƯỜI GỌI ---
        //        var bacsi = _context.Bacsis
        //            .Include(b => b.MaquyenNavigation)
        //            .FirstOrDefault(b => b.Mabs == maNguoiPhanCa);

        //        var nhanvien = _context.Nhanviens
        //            .Include(nv => nv.MaquyenNavigation)
        //            .FirstOrDefault(nv => nv.Manv == maNguoiPhanCa);

        //        bool laTruongKhoa = bacsi?.MaquyenNavigation?.Motaquyen == "Trưởng khoa";
        //        bool laNVQuanLy = nhanvien?.MaquyenNavigation?.Motaquyen == "Nhân viên quản lý";

        //        if (!laTruongKhoa && !laNVQuanLy)
        //            return BadRequest("❌ Chỉ trưởng khoa hoặc nhân viên quản lý mới được phân ca tự động.");

        //        string madonvi = laTruongKhoa ? bacsi!.Madonvi : nhanvien!.Madonvi;
        //        if (string.IsNullOrEmpty(madonvi))
        //            return BadRequest("❌ Người này chưa thuộc đơn vị nào.");

        //        int soNgay = DateTime.DaysInMonth(nam, thang);
        //        var dsCa = _context.CaLamviecs.Select(c => c.Maca).ToList();

        //        // --- LẤY DANH SÁCH NHÂN SỰ ---
        //        var danhSachPhanCa = laTruongKhoa
        //            ? _context.Bacsis
        //                .Where(b => b.Madonvi == madonvi)
        //                .Select(b => new { Ma = b.Mabs, Ten = b.Tenbs, LaBacSi = true })
        //                .ToList()
        //            : _context.Nhanviens
        //                .Where(nv => nv.Madonvi == madonvi)
        //                .Select(nv => new { Ma = nv.Manv, Ten = nv.Tennv, LaBacSi = false })
        //                .ToList();

        //        if (!danhSachPhanCa.Any())
        //            return BadRequest("❌ Không có nhân sự nào trong đơn vị để xếp ca.");

        //        // --- LẤY PHÒNG CỦA ĐƠN VỊ ---
        //        var dsPhong = _context.DonviPhongs
        //            .Include(dp => dp.MaphongNavigation)
        //            .Where(dp => dp.Madonvi == madonvi)
        //            .Select(dp => new
        //            {
        //                dp.Maphong,
        //                Tenphong = dp.MaphongNavigation!.Tenphong
        //            })
        //            .ToList();

        //        if (!dsPhong.Any())
        //            return BadRequest("❌ Đơn vị này chưa có phòng nào.");

        //        // --- LẤY NGHỈ PHÉP ---
        //        var nghipheps = _context.Bangnghipheps
        //            .Select(np => new { np.Mabs, np.Ngaybatdau, np.Ngayketthuc })
        //            .ToList();

        //        // --- LẤY PHÂN CÔNG HIỆN TẠI ---
        //        var existing = _context.Bangphancongs
        //            .Select(pc => new { pc.Mabs, pc.Manv, pc.Ngaylam, pc.Maca })
        //            .ToList();

        //        bool IsOnLeave(string ma, bool laBacSi, DateOnly date) =>
        //            laBacSi && nghipheps.Any(np => np.Mabs == ma && np.Ngaybatdau <= date && np.Ngayketthuc >= date);

        //        bool HasAssigned(string ma, bool laBacSi, DateOnly date) =>
        //            existing.Any(e =>
        //                (laBacSi ? e.Mabs == ma : e.Manv == ma) &&
        //                e.Ngaylam == date);

        //        bool HasWorkedLateYesterday(string ma, bool laBacSi, DateOnly date)
        //        {
        //            var yesterday = date.AddDays(-1);
        //            return existing.Any(e =>
        //                (laBacSi ? e.Mabs == ma : e.Manv == ma)
        //                && e.Ngaylam == yesterday
        //                && e.Maca.ToLower().Contains("chiều"));
        //        }

        //        // --- XÓA CA CHƯA DIỄN RA (từ ngày hôm nay trở đi) ---
        //        // --- XÓA CA CHƯA DIỄN RA (từ ngày hôm nay trở đi) bằng SQL thô ---
        //        var today = DateOnly.FromDateTime(DateTime.Now);
        //        var dsPhongIds = dsPhong.Select(p => p.Maphong).ToList();

        //        if (dsPhongIds.Any())
        //        {
        //            // Tạo danh sách phòng dạng 'P001','P002',... để nhét vào IN clause
        //            var phongParams = string.Join(",", dsPhongIds.Select(p => $"'{p}'"));

        //            // SQL thô
        //            var sql = $"DELETE FROM BANGPHANCONG WHERE Ngaylam >= @p0 AND Maphong IN ({phongParams})";
        //            _context.Database.ExecuteSqlRaw(sql, today);



        //        }





        //        // --- SINH MÃ PHÂN CÔNG ---
        //        var last = _context.Bangphancongs.OrderByDescending(p => p.Mapc).Select(p => p.Mapc).FirstOrDefault();
        //        int index = 1;
        //        if (!string.IsNullOrEmpty(last))
        //        {
        //            int.TryParse(new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray()), out index);
        //            index++;
        //        }

        //        var toAdd = new List<Bangphancong>();

        //        // --- XẾP CA MỚI ---
        //        //for (int d = today.Day; d <= soNgay; d++)
        //        //{
        //        //    var dateOnly = new DateOnly(nam, thang, d);

        //        //    foreach (var phong in dsPhong)
        //        //    {
        //        //        foreach (var ca in dsCa)
        //        //        {
        //        //            var ungVien = danhSachPhanCa
        //        //                .Where(x => !IsOnLeave(x.Ma, x.LaBacSi, dateOnly))
        //        //                .Where(x => !HasAssigned(x.Ma, x.LaBacSi, dateOnly))
        //        //                .Where(x => !(ca.ToLower().Contains("sáng") && HasWorkedLateYesterday(x.Ma, x.LaBacSi, dateOnly)))
        //        //                .OrderBy(x => existing.Count(e =>
        //        //                    (x.LaBacSi ? e.Mabs == x.Ma : e.Manv == x.Ma)))
        //        //                .FirstOrDefault();

        //        //            if (ungVien == null) continue;

        //        //            var pc = new Bangphancong
        //        //            {
        //        //                Mapc = $"PC{index:D4}",
        //        //                Maphong = phong.Maphong,
        //        //                Maca = ca,
        //        //                Ngaylam = dateOnly,
        //        //                Trangthai = "Đang làm",
        //        //                Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //        //                Manv = ungVien.LaBacSi ? null : ungVien.Ma
        //        //            };

        //        //            toAdd.Add(pc);

        //        //            existing.Add(new
        //        //            {
        //        //                Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //        //                Manv = ungVien.LaBacSi ? null : ungVien.Ma,
        //        //                Ngaylam = dateOnly,
        //        //                Maca = ca
        //        //            });

        //        //            index++;
        //        //        }
        //        //    }
        //        //}
        //        // --- XẾP CA MỚI CHO NHÂN VIÊN MỚI ---
        //        var startDate = today;
        //        if (startDate.DayOfWeek != DayOfWeek.Monday)
        //        {
        //            int daysUntilMonday = ((int)DayOfWeek.Monday - (int)startDate.DayOfWeek + 7) % 7;
        //            startDate = startDate.AddDays(daysUntilMonday);
        //        }

        //        for (int d = startDate.Day; d <= soNgay; d++)
        //        {
        //            var dateOnly = new DateOnly(nam, thang, d);

        //            foreach (var phong in dsPhong)
        //            {
        //                foreach (var ca in dsCa)
        //                {
        //                    // Chỉ lấy nhân viên/bác sĩ chưa có lịch
        //                    var ungVien = danhSachPhanCa
        //                        .Where(x => !HasAssigned(x.Ma, x.LaBacSi, dateOnly))
        //                        .Where(x => !IsOnLeave(x.Ma, x.LaBacSi, dateOnly))
        //                        .Where(x => !(ca.ToLower().Contains("sáng") && HasWorkedLateYesterday(x.Ma, x.LaBacSi, dateOnly)))
        //                        .OrderBy(x => existing.Count(e => (x.LaBacSi ? e.Mabs == x.Ma : e.Manv == x.Ma)))
        //                        .FirstOrDefault();

        //                    if (ungVien == null) continue;

        //                    var pc = new Bangphancong
        //                    {
        //                        Mapc = $"PC{index:D4}",
        //                        Maphong = phong.Maphong,
        //                        Maca = ca,
        //                        Ngaylam = dateOnly,
        //                        Trangthai = "Đang làm",
        //                        Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                        Manv = ungVien.LaBacSi ? null : ungVien.Ma
        //                    };

        //                    toAdd.Add(pc);

        //                    existing.Add(new
        //                    {
        //                        Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                        Manv = ungVien.LaBacSi ? null : ungVien.Ma,
        //                        Ngaylam = dateOnly,
        //                        Maca = ca
        //                    });

        //                    index++;
        //                }
        //            }
        //        }

        //        // --- LƯU DB ---
        //        try
        //        {
        //            _context.Bangphancongs.AddRange(toAdd);
        //            _context.SaveChanges();
        //            return Ok($"✅ Đã xếp {toAdd.Count} ca từ {today:dd/MM} đến cuối tháng cho {madonvi}.");
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest($"❌ Lỗi lưu dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
        //        }
        //    }


























        //[HttpPost("auto-advanced-month")]
        //public IActionResult AutoPhanCa_TheoQuyTac_TheoThang(
        //    [FromQuery] int nam,
        //    [FromQuery] int thang,
        //    [FromQuery] string maNguoiPhanCa // có thể là mã bác sĩ hoặc mã nhân viên
        //)
        //{
        //    if (nam < 2000 || thang < 1 || thang > 12)
        //        return BadRequest("❌ Vui lòng nhập năm và tháng hợp lệ!");

        //    // --- XÁC ĐỊNH NGƯỜI GỌI (BÁC SĨ HAY NHÂN VIÊN) --- //
        //    var bacsi = _context.Bacsis
        //        .Include(b => b.MaquyenNavigation)
        //        .FirstOrDefault(b => b.Mabs == maNguoiPhanCa);

        //    var nhanvien = _context.Nhanviens
        //        .Include(nv => nv.MaquyenNavigation)
        //        .FirstOrDefault(nv => nv.Manv == maNguoiPhanCa);

        //    bool laTruongKhoa = bacsi?.MaquyenNavigation?.Motaquyen == "Trưởng khoa";
        //    bool laNVQuanLy = nhanvien?.MaquyenNavigation?.Motaquyen == "Nhân viên quản lý";

        //    if (!laTruongKhoa && !laNVQuanLy)
        //        return BadRequest("❌ Chỉ trưởng khoa hoặc nhân viên quản lý mới được phân ca tự động.");

        //    string madonvi = laTruongKhoa ? bacsi!.Madonvi : nhanvien!.Madonvi;
        //    if (string.IsNullOrEmpty(madonvi))
        //        return BadRequest("❌ Người này chưa thuộc đơn vị nào.");

        //    int soNgay = DateTime.DaysInMonth(nam, thang);
        //    var dsCa = _context.CaLamviecs.Select(c => c.Maca).ToList();

        //    // --- LẤY DANH SÁCH NHÂN SỰ --- //
        //    // Nếu là trưởng khoa → phân cho tất cả bác sĩ trong khoa (bao gồm trưởng khoa)
        //    // Nếu là nhân viên quản lý → phân cho tất cả nhân viên trong đơn vị (bao gồm chính họ)
        //    var danhSachPhanCa = laTruongKhoa
        //        ? _context.Bacsis
        //            .Where(b => b.Madonvi == madonvi)
        //            .Select(b => new { Ma = b.Mabs, Ten = b.Tenbs, LaBacSi = true })
        //            .ToList()
        //        : _context.Nhanviens
        //            .Where(nv => nv.Madonvi == madonvi)
        //            .Select(nv => new { Ma = nv.Manv, Ten = nv.Tennv, LaBacSi = false })
        //            .ToList();

        //    if (!danhSachPhanCa.Any())
        //        return BadRequest("❌ Không có nhân sự nào trong đơn vị để xếp ca.");

        //    // --- LẤY PHÒNG CỦA ĐƠN VỊ --- //
        //    var dsPhong = _context.DonviPhongs
        //        .Include(dp => dp.MaphongNavigation)
        //        .Where(dp => dp.Madonvi == madonvi)
        //        .Select(dp => new
        //        {
        //            dp.Maphong,
        //            Tenphong = dp.MaphongNavigation!.Tenphong
        //        })
        //        .ToList();

        //    if (!dsPhong.Any())
        //        return BadRequest("❌ Đơn vị này chưa có phòng nào.");

        //    // --- LẤY NGHỈ PHÉP, PHÂN CÔNG HIỆN TẠI --- //
        //    var nghipheps = _context.Bangnghipheps
        //        .Select(np => new { np.Mabs, np.Ngaybatdau, np.Ngayketthuc })
        //        .ToList();

        //    var existing = _context.Bangphancongs
        //        .Select(pc => new { pc.Mabs, pc.Manv, pc.Ngaylam, pc.Maca })
        //        .ToList();

        //    bool IsOnLeave(string ma, bool laBacSi, DateOnly date) =>
        //        laBacSi && nghipheps.Any(np => np.Mabs == ma && np.Ngaybatdau <= date && np.Ngayketthuc >= date);

        //    bool HasAssigned(string ma, bool laBacSi, DateOnly date) =>
        //        existing.Any(e =>
        //            (laBacSi ? e.Mabs == ma : e.Manv == ma) &&
        //            e.Ngaylam == date);
        //    bool HasWorkedLateYesterday(string ma, bool laBacSi, DateOnly date)
        //    {
        //        var yesterday = date.AddDays(-1);
        //        return existing.Any(e =>
        //            (laBacSi ? e.Mabs == ma : e.Manv == ma)
        //            && e.Ngaylam == yesterday
        //            && e.Maca.ToLower().Contains("chiều")); // hoặc kiểm tra mã ca nếu có quy ước rõ
        //    }

        //    // --- KIỂM TRA THÁNG ĐÃ CÓ PHÂN CÔNG CHƯA --- //
        //    bool daPhanCaThangNay = _context.Bangphancongs.Any(pc =>
        //        pc.Ngaylam.Year == nam && pc.Ngaylam.Month == thang &&
        //        ((pc.Mabs != null && _context.Bacsis.Any(b => b.Mabs == pc.Mabs && b.Madonvi == madonvi))
        //         || (pc.Manv != null && _context.Nhanviens.Any(nv => nv.Manv == pc.Manv && nv.Madonvi == madonvi)))
        //    );

        //    // --- SINH MÃ PHÂN CÔNG --- //
        //    var last = _context.Bangphancongs.OrderByDescending(p => p.Mapc).Select(p => p.Mapc).FirstOrDefault();
        //    int index = 1;
        //    if (!string.IsNullOrEmpty(last))
        //    {
        //        int.TryParse(new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray()), out index);
        //        index++;
        //    }

        //    var toAdd = new List<Bangphancong>();

        //    // =====================================================================
        //    // =============== 1️⃣ TRƯỜNG HỢP CHƯA CÓ PHÂN CÔNG THÁNG ==============
        //    // =====================================================================
        //    if (!daPhanCaThangNay)
        //    {
        //        for (int d = 1; d <= soNgay; d++)
        //        {
        //            var dateOnly = new DateOnly(nam, thang, d);

        //            foreach (var phong in dsPhong)
        //            {
        //                foreach (var ca in dsCa)
        //                {
        //                    var ungVien = danhSachPhanCa
        //                        .Where(x => !IsOnLeave(x.Ma, x.LaBacSi, dateOnly))
        //                        .Where(x => !HasAssigned(x.Ma, x.LaBacSi, dateOnly))
        //                        .Where(x => !(ca.ToLower().Contains("sáng") && HasWorkedLateYesterday(x.Ma, x.LaBacSi, dateOnly)))
        //                        .OrderBy(x => existing.Count(e =>
        //                            (x.LaBacSi ? e.Mabs == x.Ma : e.Manv == x.Ma)))
        //                        .FirstOrDefault();

        //                    if (ungVien == null) continue;

        //                    var pc = new Bangphancong
        //                    {
        //                        Mapc = $"PC{index:D4}",
        //                        Maphong = phong.Maphong,
        //                        Maca = ca,
        //                        Ngaylam = dateOnly,
        //                        Trangthai = "Đang làm",
        //                        Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                        Manv = ungVien.LaBacSi ? null : ungVien.Ma
        //                    };

        //                    toAdd.Add(pc);
        //                    existing.Add(new { Mabs = pc.Mabs, Manv = pc.Manv, Ngaylam = pc.Ngaylam, Maca = pc.Maca });
        //                    index++;
        //                }
        //            }
        //        }
        //    }
        //    // =====================================================================
        //    // =============== 2️⃣ THÁNG ĐÃ CÓ PHÂN CÔNG TRƯỚC ĐÓ ==================
        //    // =====================================================================
        //    else
        //    {
        //        // ✅ Lấy danh sách bác sĩ trong đơn vị
        //        var danhSachTatCa = danhSachPhanCa;

        //        // ✅ Tìm ngày bắt đầu xếp mới (thứ 2 tuần tới)
        //        var ngayThem = DateTime.Today;
        //        int daysUntilMonday = ((int)DayOfWeek.Monday - (int)ngayThem.DayOfWeek + 7) % 7;
        //        var ngayBatDauMoi = ngayThem.AddDays(daysUntilMonday);

        //        var dateOnlyStart = DateOnly.FromDateTime(ngayBatDauMoi);
        //        var dateOnlyEnd = new DateOnly(nam, thang, soNgay);

        //        // ✅ Xóa các phân công cũ kể từ tuần đó (để xếp lại cho công bằng)
        //        var phanCongCu = _context.Bangphancongs
        //            .Where(pc => pc.Ngaylam >= dateOnlyStart && pc.Ngaylam.Month == thang && pc.Ngaylam.Year == nam)
        //            .ToList();
        //        _context.Bangphancongs.RemoveRange(phanCongCu);
        //        _context.SaveChanges();

        //        // ✅ Cập nhật danh sách hiện tại sau khi xóa
        //        existing = _context.Bangphancongs
        //            .Select(pc => new { pc.Mabs, pc.Manv, pc.Ngaylam, pc.Maca })
        //            .ToList();

        //        // ✅ Tiến hành phân công lại từ đầu kể từ ngày bắt đầu mới
        //        for (var date = dateOnlyStart; date <= dateOnlyEnd; date = date.AddDays(1))
        //        {
        //            foreach (var phong in dsPhong)
        //            {
        //                foreach (var ca in dsCa)
        //                {
        //                    // Chọn bác sĩ công bằng và luân phiên
        //                    var ungVien = danhSachTatCa
        //                        .Where(x => !IsOnLeave(x.Ma, x.LaBacSi, date))
        //                        .Where(x => !HasAssigned(x.Ma, x.LaBacSi, date))
        //                        .Where(x => !(ca.ToLower().Contains("sáng") && HasWorkedLateYesterday(x.Ma, x.LaBacSi, date)))
        //                        // 🔹 Ưu tiên người ít ca nhất (luân phiên xen kẽ)
        //                        .OrderBy(x => existing.Count(e => e.Mabs == x.Ma || e.Manv == x.Ma))
        //                        .ThenBy(x => Guid.NewGuid()) // tránh bias chọn cùng người
        //                        .FirstOrDefault();

        //                    if (ungVien == null) continue;

        //                    var pc = new Bangphancong
        //                    {
        //                        Mapc = $"PC{index:D4}",
        //                        Maphong = phong.Maphong,
        //                        Maca = ca,
        //                        Ngaylam = date,
        //                        Trangthai = "Đang làm",
        //                        Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                        Manv = ungVien.LaBacSi ? null : ungVien.Ma
        //                    };

        //                    toAdd.Add(pc);
        //                    existing.Add(new { Mabs = pc.Mabs, Manv = pc.Manv, Ngaylam = pc.Ngaylam, Maca = pc.Maca });
        //                    index++;
        //                }
        //            }
        //        }
        //    }


        //    // --- LƯU DỮ LIỆU --- //
        //    try
        //    {
        //        _context.Bangphancongs.AddRange(toAdd);
        //        _context.SaveChanges();
        //        return Ok($"✅ Đã xếp {toAdd.Count} ca cho {madonvi} (Tháng {thang}/{nam}).");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest($"❌ Lỗi lưu dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
        //    }
        //}


        //        [HttpPost("auto-advanced-month")]
        //        public IActionResult AutoPhanCa_TheoQuyTac_TheoThang(
        //    [FromQuery] int nam,
        //    [FromQuery] int thang,
        //    [FromQuery] string maNguoiPhanCa
        //)
        //        {
        //            if (nam < 2000 || thang < 1 || thang > 12)
        //                return BadRequest("❌ Vui lòng nhập năm và tháng hợp lệ!");

        //            // --- XÁC ĐỊNH NGƯỜI GỌI --- //
        //            var bacsi = _context.Bacsis
        //                .Include(b => b.MaquyenNavigation)
        //                .FirstOrDefault(b => b.Mabs == maNguoiPhanCa);

        //            var nhanvien = _context.Nhanviens
        //                .Include(nv => nv.MaquyenNavigation)
        //                .FirstOrDefault(nv => nv.Manv == maNguoiPhanCa);

        //            bool laTruongKhoa = bacsi?.MaquyenNavigation?.Motaquyen == "Trưởng khoa";
        //            bool laNVQuanLy = nhanvien?.MaquyenNavigation?.Motaquyen == "Nhân viên quản lý";

        //            if (!laTruongKhoa && !laNVQuanLy)
        //                return BadRequest("❌ Chỉ trưởng khoa hoặc nhân viên quản lý mới được phân ca tự động.");

        //            string madonvi = laTruongKhoa ? bacsi!.Madonvi : nhanvien!.Madonvi;
        //            if (string.IsNullOrEmpty(madonvi))
        //                return BadRequest("❌ Người này chưa thuộc đơn vị nào.");

        //            int soNgay = DateTime.DaysInMonth(nam, thang);
        //            var dsCa = _context.CaLamviecs.Select(c => c.Maca).ToList();

        //            // --- LẤY DANH SÁCH NHÂN SỰ --- //
        //            var danhSachPhanCa = laTruongKhoa
        //                ? _context.Bacsis
        //                    .Where(b => b.Madonvi == madonvi)
        //                    .Select(b => new { Ma = b.Mabs, Ten = b.Tenbs, LaBacSi = true })
        //                    .ToList()
        //                : _context.Nhanviens
        //                    .Where(nv => nv.Madonvi == madonvi)
        //                    .Select(nv => new { Ma = nv.Manv, Ten = nv.Tennv, LaBacSi = false })
        //                    .ToList();

        //            if (!danhSachPhanCa.Any())
        //                return BadRequest("❌ Không có nhân sự nào trong đơn vị để xếp ca.");

        //            // --- SẮP XẾP THEO THỨ TỰ MÃ --- //
        //            danhSachPhanCa = danhSachPhanCa
        //                .OrderBy(x =>
        //                {
        //                    if (x.Ma.Length >= 3 && int.TryParse(x.Ma.Substring(2), out int so))
        //                        return so;
        //                    return int.MaxValue;
        //                })
        //                .ToList();

        //            // --- LẤY PHÒNG --- //
        //            var dsPhong = _context.DonviPhongs
        //                .Include(dp => dp.MaphongNavigation)
        //                .Where(dp => dp.Madonvi == madonvi)
        //                .Select(dp => new
        //                {
        //                    dp.Maphong,
        //                    Tenphong = dp.MaphongNavigation!.Tenphong
        //                })
        //                .ToList();

        //            if (!dsPhong.Any())
        //                return BadRequest("❌ Đơn vị này chưa có phòng nào.");

        //            var nghipheps = _context.Bangnghipheps
        //                .Select(np => new { np.Mabs, np.Ngaybatdau, np.Ngayketthuc })
        //                .ToList();

        //            var existing = _context.Bangphancongs
        //                .Select(pc => new { pc.Mabs, pc.Manv, pc.Ngaylam, pc.Maca })
        //                .ToList();

        //            bool IsOnLeave(string ma, bool laBacSi, DateOnly date) =>
        //                laBacSi && nghipheps.Any(np => np.Mabs == ma && np.Ngaybatdau <= date && np.Ngayketthuc >= date);

        //            // --- KIỂM TRA ĐÃ PHÂN CA --- //
        //            bool daPhanCaThangNay = _context.Bangphancongs.Any(pc =>
        //                pc.Ngaylam.Year == nam && pc.Ngaylam.Month == thang &&
        //                ((pc.Mabs != null && _context.Bacsis.Any(b => b.Mabs == pc.Mabs && b.Madonvi == madonvi))
        //                 || (pc.Manv != null && _context.Nhanviens.Any(nv => nv.Manv == pc.Manv && nv.Madonvi == madonvi)))
        //            );

        //            var last = _context.Bangphancongs.OrderByDescending(p => p.Mapc).Select(p => p.Mapc).FirstOrDefault();
        //            int index = 1;
        //            if (!string.IsNullOrEmpty(last))
        //            {
        //                int.TryParse(new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray()), out index);
        //                index++;
        //            }

        //            var toAdd = new List<Bangphancong>();
        //            int currentIndex = 0; // dùng để luân phiên danh sách

        //            // =====================================================================
        //            // =============== XẾP MỚI (LUÂN PHIÊN THEO THỨ TỰ MÃ) ================
        //            // =====================================================================
        //            if (!daPhanCaThangNay)
        //            {
        //                for (int d = 1; d <= soNgay; d++)
        //                {
        //                    var dateOnly = new DateOnly(nam, thang, d);

        //                    foreach (var phong in dsPhong)
        //                    {
        //                        foreach (var ca in dsCa)
        //                        {
        //                            // Lấy người kế tiếp trong danh sách
        //                            var ungVien = danhSachPhanCa[currentIndex % danhSachPhanCa.Count];

        //                            // Nếu đang nghỉ phép thì bỏ qua người đó, lấy người tiếp theo
        //                            int countSkip = 0;
        //                            while (IsOnLeave(ungVien.Ma, ungVien.LaBacSi, dateOnly) && countSkip < danhSachPhanCa.Count)
        //                            {
        //                                currentIndex++;
        //                                ungVien = danhSachPhanCa[currentIndex % danhSachPhanCa.Count];
        //                                countSkip++;
        //                            }

        //                            var pc = new Bangphancong
        //                            {
        //                                Mapc = $"PC{index:D4}",
        //                                Maphong = phong.Maphong,
        //                                Maca = ca,
        //                                Ngaylam = dateOnly,
        //                                Trangthai = "Đang làm",
        //                                Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                                Manv = ungVien.LaBacSi ? null : ungVien.Ma
        //                            };

        //                            toAdd.Add(pc);
        //                            index++;
        //                            currentIndex++; // chuyển sang người tiếp theo
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                // Nếu tháng đã có phân công, chỉ xếp lại tuần mới nhất
        //                var ngayThem = DateTime.Today;
        //                int daysUntilMonday = ((int)DayOfWeek.Monday - (int)ngayThem.DayOfWeek + 7) % 7;
        //                var ngayBatDauMoi = ngayThem.AddDays(daysUntilMonday);
        //                var dateOnlyStart = DateOnly.FromDateTime(ngayBatDauMoi);
        //                var dateOnlyEnd = new DateOnly(nam, thang, soNgay);

        //                // Xóa phân công cũ từ ngày này trở đi
        //                var phanCongCu = _context.Bangphancongs
        //                    .Where(pc => pc.Ngaylam >= dateOnlyStart && pc.Ngaylam.Month == thang && pc.Ngaylam.Year == nam)
        //                    .ToList();
        //                _context.Bangphancongs.RemoveRange(phanCongCu);
        //                _context.SaveChanges();

        //                for (var date = dateOnlyStart; date <= dateOnlyEnd; date = date.AddDays(1))
        //                {
        //                    foreach (var phong in dsPhong)
        //                    {
        //                        foreach (var ca in dsCa)
        //                        {
        //                            var ungVien = danhSachPhanCa[currentIndex % danhSachPhanCa.Count];
        //                            int countSkip = 0;
        //                            while (IsOnLeave(ungVien.Ma, ungVien.LaBacSi, date) && countSkip < danhSachPhanCa.Count)
        //                            {
        //                                currentIndex++;
        //                                ungVien = danhSachPhanCa[currentIndex % danhSachPhanCa.Count];
        //                                countSkip++;
        //                            }

        //                            var pc = new Bangphancong
        //                            {
        //                                Mapc = $"PC{index:D4}",
        //                                Maphong = phong.Maphong,
        //                                Maca = ca,
        //                                Ngaylam = date,
        //                                Trangthai = "Đang làm",
        //                                Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
        //                                Manv = ungVien.LaBacSi ? null : ungVien.Ma
        //                            };

        //                            toAdd.Add(pc);
        //                            index++;
        //                            currentIndex++;
        //                        }
        //                    }
        //                }
        //            }

        //            // --- LƯU --- //
        //            try
        //            {
        //                _context.Bangphancongs.AddRange(toAdd);
        //                _context.SaveChanges();
        //                return Ok($"✅ Đã xếp {toAdd.Count} ca cho {madonvi} (Tháng {thang}/{nam}) theo thứ tự mã luân phiên.");
        //            }
        //            catch (Exception ex)
        //            {
        //                return BadRequest($"❌ Lỗi lưu dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
        //            }
        //        }
        [HttpPost("auto-advanced-month")]
        public IActionResult AutoPhanCa_TheoQuyTac_TheoThang(
            [FromQuery] int nam,
            [FromQuery] int thang,
            [FromQuery] string maNguoiPhanCa
        )
        {
            if (nam < 2000 || thang < 1 || thang > 12)
                return BadRequest("❌ Vui lòng nhập năm và tháng hợp lệ!");

            // --- XÁC ĐỊNH NGƯỜI GỌI --- //
            var bacsi = _context.Bacsis
                .Include(b => b.MaquyenNavigation)
                .FirstOrDefault(b => b.Mabs == maNguoiPhanCa);

            var nhanvien = _context.Nhanviens
                .Include(nv => nv.MaquyenNavigation)
                .FirstOrDefault(nv => nv.Manv == maNguoiPhanCa);

            bool laTruongKhoa = bacsi?.MaquyenNavigation?.Motaquyen == "Trưởng khoa";
            bool laNVQuanLy = nhanvien?.MaquyenNavigation?.Motaquyen == "Nhân viên quản lý";

            if (!laTruongKhoa && !laNVQuanLy)
                return BadRequest("❌ Chỉ trưởng khoa hoặc nhân viên quản lý mới được phân ca tự động.");

            string madonvi = laTruongKhoa ? bacsi!.Madonvi : nhanvien!.Madonvi;
            if (string.IsNullOrEmpty(madonvi))
                return BadRequest("❌ Người này chưa thuộc đơn vị nào.");

            int soNgay = DateTime.DaysInMonth(nam, thang);
            var dsCa = _context.CaLamviecs.Select(c => c.Maca).ToList();

            // --- LẤY DANH SÁCH NHÂN SỰ TRONG ĐƠN VỊ --- //
            var danhSachPhanCa = laTruongKhoa
                ? _context.Bacsis
                    .Where(b => b.Madonvi == madonvi)
                    .Select(b => new { Ma = b.Mabs, Ten = b.Tenbs, LaBacSi = true })
                    .ToList()
                : _context.Nhanviens
                    .Where(nv => nv.Madonvi == madonvi)
                    .Select(nv => new { Ma = nv.Manv, Ten = nv.Tennv, LaBacSi = false })
                    .ToList();

            if (!danhSachPhanCa.Any())
                return BadRequest("❌ Không có nhân sự nào trong đơn vị để xếp ca.");

            // --- LẤY NHÂN SỰ ĐÃ CÓ LỊCH TRONG ĐƠN VỊ NÀY --- //
            List<string?> maDaPhanCa;
            if (laTruongKhoa)
            {
                // Lấy danh sách bác sĩ TRONG ĐƠN VỊ NÀY đã có lịch
                maDaPhanCa = _context.Bangphancongs
                    .Where(pc =>
                        pc.Ngaylam.Month == thang &&
                        pc.Ngaylam.Year == nam &&
                        pc.Mabs != null &&
                        _context.Bacsis.Any(b => b.Mabs == pc.Mabs && b.Madonvi == madonvi)) // 👈 CHỈ LẤY TRONG ĐƠN VỊ
                    .Select(pc => pc.Mabs)
                    .Distinct()
                    .ToList();
            }
            else
            {
                // Lấy danh sách nhân viên TRONG ĐƠN VỊ NÀY đã có lịch
                maDaPhanCa = _context.Bangphancongs
                    .Where(pc =>
                        pc.Ngaylam.Month == thang &&
                        pc.Ngaylam.Year == nam &&
                        pc.Manv != null &&
                        _context.Nhanviens.Any(nv => nv.Manv == pc.Manv && nv.Madonvi == madonvi)) // 👈 CHỈ LẤY TRONG ĐƠN VỊ
                    .Select(pc => pc.Manv)
                    .Distinct()
                    .ToList();
            }



            var nhanSuMoi = danhSachPhanCa
                .Where(x => !maDaPhanCa.Contains(x.Ma))
                .ToList();

            bool tatCaChuaCoLich = !maDaPhanCa.Any();

            // --- LẤY PHÒNG --- //
            var dsPhong = _context.DonviPhongs
                .Include(dp => dp.MaphongNavigation)
                .Where(dp => dp.Madonvi == madonvi)
                .Select(dp => new
                {
                    dp.Maphong,
                    Tenphong = dp.MaphongNavigation!.Tenphong
                })
                .ToList();

            if (!dsPhong.Any())
                return BadRequest("❌ Đơn vị này chưa có phòng nào.");

            // --- LẤY DANH SÁCH NGHỈ PHÉP --- //
            var nghipheps = _context.Bangnghipheps
                .Select(np => new { np.Mabs, np.Ngaybatdau, np.Ngayketthuc })
                .ToList();

            bool IsOnLeave(string ma, bool laBacSi, DateOnly date) =>
                laBacSi && nghipheps.Any(np => np.Mabs == ma && np.Ngaybatdau <= date && np.Ngayketthuc >= date);

            // --- SẮP XẾP THEO MÃ --- //
            danhSachPhanCa = danhSachPhanCa
                .OrderBy(x =>
                {
                    if (x.Ma.Length >= 3 && int.TryParse(x.Ma.Substring(2), out int so))
                        return so;
                    return int.MaxValue;
                })
                .ToList();

            // --- TÍNH NGÀY BẮT ĐẦU PHÂN CÔNG --- //
            DateTime ngayHienTai = DateTime.Today;
            DateTime ngayBatDau;
            string ghiChu;

            if (tatCaChuaCoLich)
            {
                // ✅ Nếu chưa có lịch => phân ca toàn tháng từ đầu tháng
                ngayBatDau = new DateTime(nam, thang, 1);
                ghiChu = "toàn bộ nhân sự (chưa có lịch)";
            }
            else if (nhanSuMoi.Any())
            {
                // ✅ Nếu có nhân sự mới => phân ca từ thứ 2 tuần kế tiếp
                int daysUntilNextMonday = ((int)DayOfWeek.Monday - (int)ngayHienTai.DayOfWeek + 7) % 7;
                if (daysUntilNextMonday == 0)
                    daysUntilNextMonday = 7; // 👉 Nếu hôm nay là Thứ Hai, lùi sang Thứ Hai tuần kế tiếp
                ngayBatDau = ngayHienTai.AddDays(daysUntilNextMonday);

                ghiChu = "toàn bộ nhân sự (có nhân sự mới)";
            }
            else
            {
                return Ok("✅ Tất cả nhân sự đều đã có lịch làm việc, không cần phân ca lại.");
            }

            var dateOnlyStart = DateOnly.FromDateTime(ngayBatDau);

            // --- XÓA LỊCH CŨ TỪ NGÀY BẮT ĐẦU TRỞ ĐI (ĐỂ CẬP NHẬT LẠI) --- //
            //var phanCongCu = _context.Bangphancongs
            //    .Where(pc => pc.Ngaylam >= dateOnlyStart && pc.Ngaylam.Month == thang && pc.Ngaylam.Year == nam)
            //    .ToList();

            //_context.Bangphancongs.RemoveRange(phanCongCu);
            //_context.SaveChanges();
            // --- XÓA LỊCH CŨ CHỈ CỦA LOẠI NHÂN SỰ ĐANG PHÂN --- //
            //List<Bangphancong> phanCongCu;

            //if (laTruongKhoa)
            //{
            //    // Chỉ xóa lịch của bác sĩ, không đụng đến nhân viên
            //    phanCongCu = _context.Bangphancongs
            //        .Where(pc =>
            //            pc.Ngaylam >= dateOnlyStart &&
            //            pc.Ngaylam.Month == thang &&
            //            pc.Ngaylam.Year == nam &&
            //            pc.Mabs != null)
            //        .ToList();
            //}
            //else
            //{
            //    // Chỉ xóa lịch của nhân viên, không đụng đến bác sĩ
            //    phanCongCu = _context.Bangphancongs
            //        .Where(pc =>
            //            pc.Ngaylam >= dateOnlyStart &&
            //            pc.Ngaylam.Month == thang &&
            //            pc.Ngaylam.Year == nam &&
            //            pc.Manv != null)
            //        .ToList();
            //}

            //_context.Bangphancongs.RemoveRange(phanCongCu);
            //_context.SaveChanges();

            // --- XÓA LỊCH CŨ CHỈ CỦA ĐơN VỊ VÀ LOẠI NHÂN SỰ ĐANG PHÂN --- //
            List<Bangphancong> phanCongCu;

            if (laTruongKhoa)
            {
                // Chỉ xóa lịch của bác sĩ TRONG ĐƠN VỊ NÀY
                phanCongCu = _context.Bangphancongs
                    .Where(pc =>
                        pc.Ngaylam >= dateOnlyStart &&
                        pc.Ngaylam.Month == thang &&
                        pc.Ngaylam.Year == nam &&
                        pc.Mabs != null &&
                        _context.Bacsis.Any(b => b.Mabs == pc.Mabs && b.Madonvi == madonvi)) // 👈 THÊM ĐIỀU KIỆN NÀY
                    .ToList();
            }
            else
            {
                // Chỉ xóa lịch của nhân viên TRONG ĐƠN VỊ NÀY
                phanCongCu = _context.Bangphancongs
                    .Where(pc =>
                        pc.Ngaylam >= dateOnlyStart &&
                        pc.Ngaylam.Month == thang &&
                        pc.Ngaylam.Year == nam &&
                        pc.Manv != null &&
                        _context.Nhanviens.Any(nv => nv.Manv == pc.Manv && nv.Madonvi == madonvi)) // 👈 THÊM ĐIỀU KIỆN NÀY
                    .ToList();
            }

            _context.Bangphancongs.RemoveRange(phanCongCu);
            _context.SaveChanges();
            // --- PHÂN CA --- //
            var last = _context.Bangphancongs.OrderByDescending(p => p.Mapc).Select(p => p.Mapc).FirstOrDefault();
            int index = 1;
            if (!string.IsNullOrEmpty(last))
            {
                int.TryParse(new string(last.SkipWhile(c => !char.IsDigit(c)).ToArray()), out index);
                index++;
            }

            var toAdd = new List<Bangphancong>();
            int currentIndex = 0;

            for (var date = dateOnlyStart; date.Month == thang && date.Day <= soNgay; date = date.AddDays(1))
            {
                foreach (var phong in dsPhong)
                {
                    foreach (var ca in dsCa)
                    {
                        var ungVien = danhSachPhanCa[currentIndex % danhSachPhanCa.Count];
                        int countSkip = 0;
                        while (IsOnLeave(ungVien.Ma, ungVien.LaBacSi, date) && countSkip < danhSachPhanCa.Count)
                        {
                            currentIndex++;
                            ungVien = danhSachPhanCa[currentIndex % danhSachPhanCa.Count];
                            countSkip++;
                        }

                        var pc = new Bangphancong
                        {
                            Mapc = $"PC{index:D4}",
                            Maphong = phong.Maphong,
                            Maca = ca,
                            Ngaylam = date,
                            Trangthai = "Đang làm",
                            Mabs = ungVien.LaBacSi ? ungVien.Ma : null,
                            Manv = ungVien.LaBacSi ? null : ungVien.Ma
                        };

                        toAdd.Add(pc);
                        index++;
                        currentIndex++;
                    }
                }
            }

            try
            {
                if (toAdd.Count == 0)
                    return Ok("✅ Không cần phân ca, dữ liệu không thay đổi.");

                _context.Bangphancongs.AddRange(toAdd);
                _context.SaveChanges();

                return Ok($"✅ Đã xếp {toAdd.Count} ca cho {ghiChu}, bắt đầu từ {dateOnlyStart:dd/MM/yyyy}.");
            }
            catch (Exception ex)
            {
                return BadRequest($"❌ Lỗi lưu dữ liệu: {ex.InnerException?.Message ?? ex.Message}");
            }
        }




    }
}
