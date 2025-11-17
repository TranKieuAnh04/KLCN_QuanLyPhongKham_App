using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PhongKhamAPI.Data;
using PhongKhamAPI.Dtos;
using PhongKhamAPI.Models;
using System.Data;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using Humanizer;

namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BacsisController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;


        public BacsisController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;

        }

        // ✅ GET chi tiết bác sĩ
        [HttpGet("ThongTinChiTiet/{maBS}")]
        public async Task<ActionResult<object>> GetThongTinChiTiet(string maBS)
        {
            var bacsi = await _context.Bacsis
                .Include(b => b.MadonviNavigation)
                .Include(b => b.MaquyenNavigation)
                .Include(b => b.MatruongkhoaNavigation)
                .Include(b => b.Taikhoans)
                .FirstOrDefaultAsync(b => b.Mabs == maBS);

            if (bacsi == null)
                return NotFound(new { message = "Không tìm thấy bác sĩ!" });

            var result = new
            {
                MaBS = bacsi.Mabs,
                TenBS = bacsi.Tenbs,
                GioiTinh = bacsi.Gioitinh,
                NgaySinh = bacsi.Ngaysinh,
                SDT = bacsi.Sdt,
                Email = bacsi.Email,
                MoTa = bacsi.Mota,
                HinhAnh = bacsi.Hinhanh,
                MaQuyen = bacsi.Maquyen,
                TenQuyen = bacsi.MaquyenNavigation?.Motaquyen,
                MaDonVi = bacsi.Madonvi,
                TenDonVi = bacsi.MadonviNavigation?.Tendonvi,
                MaTruongKhoa = bacsi.Matruongkhoa,
                TenTruongKhoa = bacsi.MatruongkhoaNavigation?.Tenbs,
                TaiKhoans = bacsi.Taikhoans.Select(t => new
                {
                    TenDangNhap = t.Tendn,
                    MatKhau = t.Matkhau,
                    NgayTao = t.Ngaytao
                })
            };

            return Ok(result);
        }

        // Hàm chuyển mật khẩu sang hash
        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty; // hoặc null nếu muốn

            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        // PUT: api/BacSi/capnhat
        [HttpPut("capnhat")]
        public async Task<IActionResult> CapNhatBacSi([FromBody] CapNhatBacSiDto dto)
        {
            try
            {
                // 1️⃣ Kiểm tra dữ liệu đầu vào
                if (dto == null)
                    return BadRequest(new { message = "Dữ liệu gửi lên không hợp lệ." });

                if (string.IsNullOrWhiteSpace(dto.MaBS))
                    return BadRequest(new { message = "Mã bác sĩ không hợp lệ." });

                // 2️⃣ Tìm bác sĩ trong DB
                var bacSi = await _context.Bacsis
                    .Include(b => b.Taikhoans)
                    .FirstOrDefaultAsync(b => b.Mabs == dto.MaBS);

                if (bacSi == null)
                    return NotFound(new { message = "Không tìm thấy bác sĩ." });

                // 3️⃣ Kiểm tra tên hợp lệ
                if (string.IsNullOrWhiteSpace(dto.TenBS))
                    return BadRequest(new { message = "Tên bác sĩ không được để trống." });

                if (!Regex.IsMatch(dto.TenBS, @"^[a-zA-ZÀ-ỹ\s]+$"))
                    return BadRequest(new { message = "Tên bác sĩ không được chứa ký tự đặc biệt hoặc số." });

                // 4️⃣ Kiểm tra email
                if (!string.IsNullOrEmpty(dto.Email) &&
                    !Regex.IsMatch(dto.Email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
                    return BadRequest(new { message = "Email không đúng định dạng." });

                // 5️⃣ Kiểm tra số điện thoại
                if (!string.IsNullOrEmpty(dto.SDT) && !Regex.IsMatch(dto.SDT, @"^\d{10,11}$"))
                    return BadRequest(new { message = "Số điện thoại không hợp lệ." });

                // 6️⃣ Cập nhật thông tin cơ bản
                bacSi.Tenbs = dto.TenBS;
                bacSi.Gioitinh = dto.GioiTinh;
                if (dto.NgaySinh.HasValue)
                    bacSi.Ngaysinh = DateOnly.FromDateTime(dto.NgaySinh.Value);
                bacSi.Sdt = dto.SDT;
                bacSi.Email = dto.Email;
                bacSi.Madonvi = dto.MaDonVi;
                bacSi.Maquyen = dto.MaQuyen;
                bacSi.Matruongkhoa = dto.MaTruongKhoa;

                // 7️⃣ Cập nhật thông tin tài khoản nếu có
                if (dto.TaiKhoans != null && dto.TaiKhoans.Any())
                {
                    var tkDto = dto.TaiKhoans.First();
                    var taiKhoan = bacSi.Taikhoans.FirstOrDefault();

                    if (taiKhoan != null)
                    {
                        taiKhoan.Tendn = tkDto.TenDangNhap;

                        // ✅ Chỉ hash nếu nhập mật khẩu mới
                        if (!string.IsNullOrWhiteSpace(tkDto.MatKhau))
                        {
                            taiKhoan.Matkhau = HashPassword(tkDto.MatKhau);
                        }
                        // nếu trống => giữ nguyên mật khẩu cũ
                    }
                    else
                    {
                        // ✅ Chỉ thêm mới nếu có mật khẩu
                        if (!string.IsNullOrWhiteSpace(tkDto.MatKhau))
                        {
                            bacSi.Taikhoans.Add(new Taikhoan
                            {
                                Tendn = tkDto.TenDangNhap,
                                Matkhau = HashPassword(tkDto.MatKhau),
                                Ngaytao = DateTime.Now,
                                Manv = bacSi.Mabs
                            });
                        }
                    }
                }

                // 8️⃣ Lưu thay đổi
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cập nhật thông tin bác sĩ thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }




        // ✅ API: Lấy bác sĩ theo mã đơn vị
        [HttpGet("TheoDonVi/{maDonVi}")]
        public async Task<ActionResult<IEnumerable<BacSiDto>>> GetBacSiTheoDonVi(string maDonVi)
        {
            var danhSachBacSi = await _context.Bacsis
                .Where(b => b.Madonvi == maDonVi) // lọc theo mã đơn vị
                .Include(b => b.MadonviNavigation)
                .Include(b => b.MaquyenNavigation)
                .Include(b => b.MatruongkhoaNavigation)
                .Select(b => new BacSiDto
                {
                    MaBS = b.Mabs,
                    TenBS = b.Tenbs,
                    GioiTinh = b.Gioitinh,
                    NgaySinh = b.Ngaysinh,
                    SDT = b.Sdt,
                    Email = b.Email,
                    MaDonVi = b.Madonvi,
                    TenDonVi = b.MadonviNavigation != null ? b.MadonviNavigation.Tendonvi : null,
                    Quyen = b.MaquyenNavigation != null ? b.MaquyenNavigation.Motaquyen : null,
                    TenTruongKhoa = b.MatruongkhoaNavigation != null ? b.MatruongkhoaNavigation.Tenbs : null,
                    HinhAnh = b.Hinhanh
                })
                .ToListAsync();

            if (danhSachBacSi == null || danhSachBacSi.Count == 0)
                return NotFound(new { message = "Không có dữ liệu bác sĩ cho đơn vị này!" });

            return Ok(danhSachBacSi);
        }

        // ✅ API: Lấy lịch làm việc theo mã bác sĩ
        [HttpGet("lichlamviec/{maBS}")]
        public async Task<IActionResult> GetLichLamViecTheoBacSi(string maBS)
        {
            try
            {
                var lichLam = await (from pc in _context.Bangphancongs
                                     join bs in _context.Bacsis on pc.Mabs equals bs.Mabs
                                     join ca in _context.CaLamviecs on pc.Maca equals ca.Maca
                                     join phong in _context.Phongkhams on pc.Maphong equals phong.Maphong
                                     where pc.Mabs == maBS
                                     select new LichLamViecDto
                                     {
                                         MaBS = bs.Mabs,
                                         TenBS = bs.Tenbs,
                                         NgayLamViec = pc.Ngaylam.ToDateTime(TimeOnly.MinValue),
                                         CaLam = ca.Tenca,
                                         MaPhong = phong.Maphong,
                                         GioBatDau = ca.Giobatdau, // thêm giờ bắt đầu
                                         GioKetThuc = ca.Gioketthuc // thêm giờ kết thúc
                                     }).ToListAsync();

                if (lichLam == null || !lichLam.Any())
                    return NotFound(new { message = "Không tìm thấy lịch làm việc cho bác sĩ này." });

                return Ok(lichLam);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lấy lịch làm việc.", error = ex.Message });
            }
        }
        // ✅ API: Tạo mã bác sĩ mới
        [HttpGet("TaoMaMoi")]
        public async Task<IActionResult> TaoMaBacSiMoi()
        {
            try
            {
                string newCode = await GenerateNewMaBacSi();
                return Ok(new { MaBacSiMoi = newCode });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi tạo mã bác sĩ mới.", error = ex.Message });
            }
        }
        // API: api/Quyens/MacDinh
        [HttpGet("MacDinh")]
        public IActionResult LayQuyenMacDinhKhithemBacSi()
        {
            var quyenMacDinh = _context.Quyens.FirstOrDefault(q => q.Maquyen == "Q004");
            if (quyenMacDinh == null) return NotFound();
            return Ok(new { quyenMacDinh.Maquyen, quyenMacDinh.Motaquyen });
        }

        // ✅ API: Thêm bác sĩ mới
        [HttpPost("ThemMoi")]
        public async Task<IActionResult> ThemBacSiMoi([FromBody] ThemBacSiDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Dữ liệu gửi lên không hợp lệ!" });

            if (string.IsNullOrEmpty(dto.TenBS) || string.IsNullOrEmpty(dto.GioiTinh))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tên bác sĩ và giới tính!" });

            // 🔎 Kiểm tra tên trùng
            var trungTen = await _context.Bacsis.AnyAsync(b => b.Tenbs == dto.TenBS);
            if (trungTen)
                return Conflict(new { message = "Tên bác sĩ đã tồn tại!" });

            // 🆕 Gọi hàm tạo mã bác sĩ mới
            string newMaBS = await GenerateNewMaBacSi();

            var bacSi = new Bacsi
            {
                Mabs = newMaBS,
                Tenbs = dto.TenBS,
                Gioitinh = dto.GioiTinh,
                Ngaysinh = dto.NgaySinh.HasValue
               ? DateOnly.FromDateTime(dto.NgaySinh.Value)
               : (DateOnly?)null,
                Sdt = dto.SDT,
                Email = dto.Email,
                Mota = dto.MoTa,
                Hinhanh = dto.HinhAnh,
                Madonvi = dto.MaDonVi,
                Maquyen = dto.MaQuyen,
                Matruongkhoa = dto.MaTruongKhoa
            };


            try
            {
                _context.Bacsis.Add(bacSi);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Thêm bác sĩ thành công!",
                    data = new
                    {
                        bacSi.Mabs,
                        bacSi.Tenbs,
                        bacSi.Gioitinh,
                        bacSi.Ngaysinh,
                        bacSi.Sdt,
                        bacSi.Email,
                        bacSi.Madonvi,
                        bacSi.Maquyen,
                        bacSi.Matruongkhoa
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi thêm bác sĩ.", error = ex.Message });
            }
        }

        // 🧩 Hàm sinh mã bác sĩ mới
        private async Task<string> GenerateNewMaBacSi()
        {
            string prefix = "BS";

            var lastBS = await _context.Bacsis
                .OrderByDescending(b => b.Mabs)
                .Select(b => b.Mabs)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastBS))
                return prefix + "001";

            if (int.TryParse(lastBS.Substring(prefix.Length), out int lastNumber))
                return prefix + (lastNumber + 1).ToString("D3");

            return prefix + "001";
        }

        // ✅ API: Tìm kiếm bác sĩ theo Mã BS, Tên, SDT hoặc Email
        [HttpGet("TimKiem")]
        public async Task<IActionResult> TimKiemBacSi(
     [FromQuery] string? maDonVi,
     [FromQuery] string? maBS,
     [FromQuery] string? tenBS,
     [FromQuery] string? sdt,
     [FromQuery] string? email)
        {
            try
            {
                var query = _context.Bacsis
                    .Include(b => b.MadonviNavigation)
                    .Include(b => b.MaquyenNavigation)
                    .Include(b => b.MatruongkhoaNavigation)
                    .AsQueryable();

                // ✅ Lọc theo khoa trước tiên
                if (!string.IsNullOrEmpty(maDonVi))
                    query = query.Where(b => b.Madonvi == maDonVi);

                // Lọc theo các tiêu chí khác
                if (!string.IsNullOrEmpty(maBS))
                    query = query.Where(b => b.Mabs.Contains(maBS));

                if (!string.IsNullOrEmpty(tenBS))
                    query = query.Where(b => b.Tenbs.Contains(tenBS));

                if (!string.IsNullOrEmpty(sdt))
                    query = query.Where(b => b.Sdt.Contains(sdt));

                if (!string.IsNullOrEmpty(email))
                    query = query.Where(b => b.Email.Contains(email));

                var ketQua = await query
                    .Select(b => new BacSiDto
                    {
                        MaBS = b.Mabs,
                        TenBS = b.Tenbs,
                        GioiTinh = b.Gioitinh,
                        NgaySinh = b.Ngaysinh,
                        SDT = b.Sdt,
                        Email = b.Email,
                        MaDonVi = b.Madonvi,
                        TenDonVi = b.MadonviNavigation != null ? b.MadonviNavigation.Tendonvi : null,
                        Quyen = b.MaquyenNavigation != null ? b.MaquyenNavigation.Motaquyen : null,
                        TenTruongKhoa = b.MatruongkhoaNavigation != null ? b.MatruongkhoaNavigation.Tenbs : null,
                        HinhAnh = b.Hinhanh
                    })
                    .ToListAsync();

                if (!ketQua.Any())
                    return NotFound(new { message = "Không tìm thấy bác sĩ phù hợp!" });

                return Ok(ketQua);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi tìm kiếm bác sĩ.", error = ex.Message });
            }
        }
        // ✅ API: Thống kê tổng số bác sĩ, nam, nữ theo đơn vị
        [HttpGet("ThongKeTheoDonVi/{maDonVi}")]
        public async Task<IActionResult> ThongKeTheoDonVi(string maDonVi)
        {
            try
            {
                // Lọc bác sĩ theo mã đơn vị
                var bacSiTheoDonVi = await _context.Bacsis
                    .Where(b => b.Madonvi == maDonVi)
                    .ToListAsync();

                if (bacSiTheoDonVi == null || !bacSiTheoDonVi.Any())
                {
                    return NotFound(new { message = "Không có bác sĩ nào trong đơn vị này!" });
                }

                // Đếm tổng, nam, nữ
                int tong = bacSiTheoDonVi.Count;
                int tongNam = bacSiTheoDonVi.Count(b => b.Gioitinh.ToLower() == "nam");
                int tongNu = bacSiTheoDonVi.Count(b => b.Gioitinh.ToLower() == "nữ" || b.Gioitinh.ToLower() == "nu");

                // Lấy tên đơn vị (nếu có)
                var tenDonVi = bacSiTheoDonVi.FirstOrDefault()?.MadonviNavigation?.Tendonvi;

                return Ok(new
                {
                    MaDonVi = maDonVi,
                    TenDonVi = tenDonVi,
                    TongBacSi = tong,
                    TongNam = tongNam,
                    TongNu = tongNu
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi thống kê bác sĩ theo đơn vị.", error = ex.Message });
            }
        }

        //[HttpGet("ThongKePhieuKham")]
        //public async Task<IActionResult> ThongKePhieuKham(
        //  [FromQuery] string maDonVi,
        //  [FromQuery] string? ngay,   // yyyy-MM-dd hoặc chỉ số ngày (vd: 18)
        //  [FromQuery] int? thang,    // 1 - 12
        //  [FromQuery] int? nam)      // 4 số
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(maDonVi))
        //            return BadRequest(new { message = "Vui lòng nhập mã đơn vị!" });

        //        // 🔹 Kiểm tra đơn vị có bác sĩ hay không
        //        bool tonTaiBacSi = await _context.Bacsis.AnyAsync(b => b.Madonvi == maDonVi);
        //        if (!tonTaiBacSi)
        //            return NotFound(new { message = "Không có bác sĩ nào trong đơn vị này!" });

        //        // 🔹 Base query: JOIN để tránh lỗi WITH
        //        var query = from pk in _context.Phieukhambenhs
        //                    join bs in _context.Bacsis on pk.Mabs equals bs.Mabs
        //                    where bs.Madonvi == maDonVi && pk.Ngaykham.HasValue
        //                    select pk;

        //        // ==========================
        //        // THỐNG KÊ THEO NGÀY
        //        // ==========================
        //        if (!string.IsNullOrEmpty(ngay))
        //        {
        //            DateTime ngayParsed;

        //            if (int.TryParse(ngay, out int ngayInt) && thang.HasValue && nam.HasValue)
        //            {
        //                if (ngayInt < 1 || ngayInt > DateTime.DaysInMonth(nam.Value, thang.Value))
        //                    return BadRequest(new { message = "Ngày không hợp lệ trong tháng!" });

        //                ngayParsed = new DateTime(nam.Value, thang.Value, ngayInt);
        //            }
        //            else if (!DateTime.TryParse(ngay, out ngayParsed))
        //            {
        //                return BadRequest(new { message = "Định dạng ngày không hợp lệ! (yyyy-MM-dd hoặc chỉ số ngày)" });
        //            }

        //            // 🔹 Tổng phiếu của ngày
        //            var startDay = ngayParsed.Date;
        //            var endDay = startDay.AddDays(1);
        //            var tongNgay = await query.CountAsync(p => p.Ngaykham.Value >= startDay && p.Ngaykham.Value < endDay);

        //            // 🔹 Tổng phiếu cả tháng
        //            var startMonth = new DateTime(ngayParsed.Year, ngayParsed.Month, 1);
        //            var endMonth = startMonth.AddMonths(1);
        //            var tongThang = await query.CountAsync(p => p.Ngaykham.Value >= startMonth && p.Ngaykham.Value < endMonth);

        //            return Ok(new
        //            {
        //                MaDonVi = maDonVi,
        //                Ngay = ngayParsed.ToString("yyyy-MM-dd"),
        //                TongPhieuKhamNgay = tongNgay,
        //                TongPhieuKhamThang = tongThang
        //            });
        //        }

        //        // ==========================
        //        // THỐNG KÊ THEO THÁNG
        //        // ==========================
        //        if (thang.HasValue && nam.HasValue)
        //        {
        //            var startMonth = new DateTime(nam.Value, thang.Value, 1);
        //            var endMonth = startMonth.AddMonths(1);

        //            var tongThang = await query.CountAsync(p => p.Ngaykham.Value >= startMonth && p.Ngaykham.Value < endMonth);

        //            return Ok(new
        //            {
        //                MaDonVi = maDonVi,
        //                Thang = thang.Value,
        //                Nam = nam.Value,
        //                TongPhieuKhamThang = tongThang
        //            });
        //        }

        //        // ==========================
        //        // THỐNG KÊ THEO NĂM (chi tiết theo 12 tháng)
        //        // ==========================
        //        if (nam.HasValue && !thang.HasValue)
        //        {
        //            var chiTietThang = new List<object>();

        //            for (int m = 1; m <= 12; m++)
        //            {
        //                var startMonth = new DateTime(nam.Value, m, 1);
        //                var endMonth = startMonth.AddMonths(1);

        //                var tong = await query.CountAsync(p => p.Ngaykham.Value >= startMonth && p.Ngaykham.Value < endMonth);

        //                chiTietThang.Add(new
        //                {
        //                    Thang = m,
        //                    TongPhieuKham = tong
        //                });
        //            }

        //            // Tổng cả năm
        //            var tongNam = chiTietThang.Sum(x => (int)x.GetType().GetProperty("TongPhieuKham").GetValue(x));

        //            return Ok(new
        //            {
        //                MaDonVi = maDonVi,
        //                Nam = nam.Value,
        //                TongPhieuKhamNam = tongNam,
        //                ChiTietThang = chiTietThang
        //            });
        //        }

        //        // ==========================
        //        // THỐNG KÊ TOÀN BỘ
        //        // ==========================
        //        var tongTatCa = await query.CountAsync();

        //        return Ok(new
        //        {
        //            MaDonVi = maDonVi,
        //            TongPhieuKham = tongTatCa
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            message = "Lỗi khi thống kê phiếu khám.",
        //            error = ex.Message
        //        });
        //    }
        //}

        [HttpGet("ThongKePhieuKham")]
        public async Task<IActionResult> ThongKePhieuKham(
  [FromQuery] string maDonVi,
  [FromQuery] string? ngay,   // yyyy-MM-dd hoặc chỉ số ngày (vd: 18)
  [FromQuery] int? thang,    // 1 - 12
  [FromQuery] int? nam)      // 4 số
        {
            try
            {
                if (string.IsNullOrEmpty(maDonVi))
                    return BadRequest(new { message = "Vui lòng nhập mã đơn vị!" });

                // 🔹 Kiểm tra đơn vị có bác sĩ hay không
                bool tonTaiBacSi = await _context.Bacsis.AnyAsync(b => b.Madonvi == maDonVi);
                if (!tonTaiBacSi)
                    return NotFound(new { message = "Không có bác sĩ nào trong đơn vị này!" });

                // 🔹 Base query
                var query = from pk in _context.Phieukhambenhs
                            join bs in _context.Bacsis on pk.Mabs equals bs.Mabs
                            where bs.Madonvi == maDonVi && pk.Ngaykham.HasValue
                            select pk;

                // 🔹 Tính tổng phiếu khám của toàn đơn vị (bất kể ngày/tháng/năm)
                int tongPhieuDonVi = await query.CountAsync();

                // ==========================
                // THỐNG KÊ THEO NGÀY
                // ==========================
                if (!string.IsNullOrEmpty(ngay))
                {
                    DateTime ngayParsed;

                    if (int.TryParse(ngay, out int ngayInt) && thang.HasValue && nam.HasValue)
                    {
                        if (ngayInt < 1 || ngayInt > DateTime.DaysInMonth(nam.Value, thang.Value))
                            return BadRequest(new { message = "Ngày không hợp lệ trong tháng!" });

                        ngayParsed = new DateTime(nam.Value, thang.Value, ngayInt);
                    }
                    else if (!DateTime.TryParse(ngay, out ngayParsed))
                    {
                        return BadRequest(new { message = "Định dạng ngày không hợp lệ! (yyyy-MM-dd hoặc chỉ số ngày)" });
                    }

                    var startDay = ngayParsed.Date;
                    var endDay = startDay.AddDays(1);
                    var tongNgay = await query.CountAsync(p => p.Ngaykham.Value >= startDay && p.Ngaykham.Value < endDay);

                    var startMonth = new DateTime(ngayParsed.Year, ngayParsed.Month, 1);
                    var endMonth = startMonth.AddMonths(1);
                    var tongThang = await query.CountAsync(p => p.Ngaykham.Value >= startMonth && p.Ngaykham.Value < endMonth);

                    return Ok(new
                    {
                        MaDonVi = maDonVi,
                        Ngay = ngayParsed.ToString("yyyy-MM-dd"),
                        TongPhieuKhamNgay = tongNgay,
                        TongPhieuKhamThang = tongThang,
                        TongPhieuKhamDonVi = tongPhieuDonVi  // ✅ Thêm tổng đơn vị
                    });
                }

                // ==========================
                // THỐNG KÊ THEO THÁNG
                // ==========================
                if (thang.HasValue && nam.HasValue)
                {
                    var startMonth = new DateTime(nam.Value, thang.Value, 1);
                    var endMonth = startMonth.AddMonths(1);

                    var tongThang = await query.CountAsync(p => p.Ngaykham.Value >= startMonth && p.Ngaykham.Value < endMonth);

                    return Ok(new
                    {
                        MaDonVi = maDonVi,
                        Thang = thang.Value,
                        Nam = nam.Value,
                        TongPhieuKhamThang = tongThang,
                        TongPhieuKhamDonVi = tongPhieuDonVi  // ✅ Thêm tổng đơn vị
                    });
                }

                // ==========================
                // THỐNG KÊ THEO NĂM
                // ==========================
                if (nam.HasValue && !thang.HasValue)
                {
                    var chiTietThang = new List<object>();

                    for (int m = 1; m <= 12; m++)
                    {
                        var startMonth = new DateTime(nam.Value, m, 1);
                        var endMonth = startMonth.AddMonths(1);

                        var tong = await query.CountAsync(p => p.Ngaykham.Value >= startMonth && p.Ngaykham.Value < endMonth);

                        chiTietThang.Add(new
                        {
                            Thang = m,
                            TongPhieuKham = tong
                        });
                    }

                    var tongNam = chiTietThang.Sum(x => (int)x.GetType().GetProperty("TongPhieuKham").GetValue(x));

                    return Ok(new
                    {
                        MaDonVi = maDonVi,
                        Nam = nam.Value,
                        TongPhieuKhamNam = tongNam,
                        TongPhieuKhamDonVi = tongPhieuDonVi,  // ✅ Thêm tổng đơn vị
                        ChiTietThang = chiTietThang
                    });
                }

                // ==========================
                // THỐNG KÊ TOÀN BỘ
                // ==========================
                return Ok(new
                {
                    MaDonVi = maDonVi,
                    TongPhieuKhamDonVi = tongPhieuDonVi  // ✅ Giữ nguyên tên đồng nhất
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "Lỗi khi thống kê phiếu khám.",
                    error = ex.Message
                });
            }
        }




















        //        [HttpGet("ThongKeHoaDon")]
        //public async Task<IActionResult> ThongKeHoaDon(
        //    [FromQuery] string maDonVi,
        //    [FromQuery] string? ngay,   // yyyy-MM-dd hoặc chỉ số ngày
        //    [FromQuery] int? thang,
        //    [FromQuery] int? nam)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(maDonVi))
        //            return BadRequest(new { message = "Vui lòng nhập mã đơn vị!" });

        //        // Kiểm tra có bác sĩ trong đơn vị không
        //        bool tonTaiBacSi = await _context.Bacsis.AnyAsync(b => b.Madonvi == maDonVi);
        //        if (!tonTaiBacSi)
        //            return NotFound(new { message = "Không có bác sĩ nào trong đơn vị này!" });

        //        // Lấy danh sách mã bác sĩ trong đơn vị
        //        var maBacSiDonVi = await _context.Bacsis
        //            .Where(b => b.Madonvi == maDonVi)
        //            .Select(b => b.Mabs)
        //            .ToListAsync();

        //        // Build ngày bắt đầu và kết thúc nếu có
        //        DateTime? start = null;
        //        DateTime? end = null;
        //        if (!string.IsNullOrEmpty(ngay))
        //        {
        //            DateTime ngayParsed;
        //            if (int.TryParse(ngay, out int ngayInt) && thang.HasValue && nam.HasValue)
        //            {
        //                ngayParsed = new DateTime(nam.Value, thang.Value, ngayInt);
        //            }
        //            else if (!DateTime.TryParse(ngay, out ngayParsed))
        //            {
        //                return BadRequest(new { message = "Định dạng ngày không hợp lệ! (yyyy-MM-dd hoặc chỉ số ngày)" });
        //            }

        //            start = ngayParsed.Date;
        //            end = start.Value.AddDays(1);
        //        }
        //        else if (thang.HasValue && nam.HasValue)
        //        {
        //            start = new DateTime(nam.Value, thang.Value, 1);
        //            end = start.Value.AddMonths(1);
        //        }
        //        else if (nam.HasValue)
        //        {
        //            start = new DateTime(nam.Value, 1, 1);
        //            end = start.Value.AddYears(1);
        //        }

        //        // 🔹 Lọc CHITIET_LICHKHAM
        //        var queryLichKham = _context.ChitietLichkhams
        //            .Where(c => maBacSiDonVi.Contains(c.Manv));
        //        if (start.HasValue && end.HasValue)
        //            queryLichKham = queryLichKham.Where(c => c.Ngaytiepnhan >= start && c.Ngaytiepnhan < end);

        //        var tongLichKham = await queryLichKham.SumAsync(c => (decimal?)c.Thanhtientn) ?? 0;

        //        // 🔹 Lọc PHIEUCHIDINH
        //        var queryChiDinh = from pcd in _context.Phieuchidinhs
        //                            join pk in _context.Phieukhambenhs on pcd.Mapk equals pk.Mapk
        //                            where maBacSiDonVi.Contains(pk.Mabs)
        //                            select pcd;
        //        if (start.HasValue && end.HasValue)
        //            queryChiDinh = queryChiDinh.Where(c => c.Ngaylap >= start && c.Ngaylap < end);

        //        var tongChiDinh = await queryChiDinh.SumAsync(c => (decimal?)c.Thanhtiencd) ?? 0;

        //        // 🔹 Lọc TOATHUOC
        //        var queryToaThuoc = from tt in _context.Toathuocs
        //                            join pk in _context.Phieukhambenhs on tt.Mapk equals pk.Mapk
        //                            where maBacSiDonVi.Contains(pk.Mabs)
        //                            select tt;
        //        if (start.HasValue && end.HasValue)
        //            queryToaThuoc = queryToaThuoc.Where(c => c.Ngaylap >= start && c.Ngaylap < end);

        //        var tongToaThuoc = await queryToaThuoc.SumAsync(c => (decimal?)c.Thanhtientt) ?? 0;

        //        // Tổng tất cả
        //        var tongTatCa = tongLichKham + tongChiDinh + tongToaThuoc;

        //        return Ok(new
        //        {
        //            MaDonVi = maDonVi,
        //            Ngay = start?.ToString("yyyy-MM-dd"),
        //            TongTatCa = tongTatCa,
        //            ChiTiet = new
        //            {
        //                LichKham = tongLichKham,
        //                PhieuChiDinh = tongChiDinh,
        //                ToaThuoc = tongToaThuoc
        //            }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            message = "Lỗi khi thống kê hóa đơn.",
        //            error = ex.Message
        //        });
        //    }
        //}
        // ==========================
        // API: Thống kê hóa đơn theo đơn vị
        // ==========================
        //[HttpGet("ThongKeHoaDon")]
        //public async Task<IActionResult> ThongKeHoaDon([FromQuery] string maDonVi)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(maDonVi))
        //            return BadRequest(new { message = "Vui lòng nhập mã đơn vị!" });

        //        // 🔹 Lấy danh sách bác sĩ trong đơn vị
        //        var bacSiDonVi = await _context.Bacsis
        //            .Where(b => b.Madonvi == maDonVi)
        //            .Select(b => b.Mabs)
        //            .ToListAsync();

        //        if (bacSiDonVi == null || !bacSiDonVi.Any())
        //            return NotFound(new { message = "Không có bác sĩ trong đơn vị này!" });

        //        // 🔹 Thống kê CHITIET_LICHKHAM
        //        var tongLichKham = await (from c in _context.ChitietLichkhams
        //                                  join bs in _context.Bacsis on c.Manv equals bs.Mabs
        //                                  where bs.Madonvi == maDonVi
        //                                  select c.Thanhtientn).SumAsync();

        //        // 🔹 Thống kê PHIEUCHIDINH
        //        var tongPhieuChiDinh = await (from pc in _context.Phieuchidinhs
        //                                      join bs in _context.Bacsis on pc.MapkNavigation.Mabs equals bs.Mabs
        //                                      where bs.Madonvi == maDonVi
        //                                      select pc.Thanhtiencd).SumAsync();

        //        // 🔹 Thống kê TOATHUOC
        //        var tongToaThuoc = await (from tt in _context.Toathuocs
        //                                  join bs in _context.Bacsis on tt.MapkNavigation.Mabs equals bs.Mabs
        //                                  where bs.Madonvi == maDonVi
        //                                  select tt.Thanhtientt).SumAsync();

        //        // 🔹 Tổng tất cả
        //        decimal tongTatCa = (tongLichKham ?? 0) + (tongPhieuChiDinh ?? 0) + (tongToaThuoc ?? 0);

        //        // 🔹 Trả dữ liệu
        //        return Ok(new
        //        {
        //            MaDonVi = maDonVi,
        //            TenDonVi = bacSiDonVi.FirstOrDefault() != null ?
        //                       _context.Donvis.FirstOrDefault(d => d.Madonvi == maDonVi)?.Tendonvi
        //                       : null,
        //            TongChiTietLichKham = tongLichKham ?? 0,
        //            TongPhieuChiDinh = tongPhieuChiDinh ?? 0,
        //            TongToaThuoc = tongToaThuoc ?? 0,
        //            TongTatCa = tongTatCa
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = "Lỗi khi thống kê hóa đơn.", error = ex.Message });
        //    }
        //}

        [HttpGet("ThongKeHoaDon")]
        public async Task<IActionResult> ThongKeHoaDon([FromQuery] string maDonVi)
        {
            try
            {
                if (string.IsNullOrEmpty(maDonVi))
                    return BadRequest(new { message = "Vui lòng nhập mã đơn vị!" });

                // 🔹 Lấy danh sách bác sĩ trong đơn vị
                var bacSiDonVi = await _context.Bacsis
                    .Where(b => b.Madonvi == maDonVi)
                    .Select(b => b.Mabs)
                    .ToListAsync();

                if (bacSiDonVi == null || !bacSiDonVi.Any())
                    return NotFound(new { message = "Không có bác sĩ trong đơn vị này!" });

                //// 🔹 Thống kê CHITIET_LICHKHAM
                //var lichKhamQuery = from c in _context.ChitietLichkhams
                //                    join bs in _context.Bacsis on c.Manv equals bs.Mabs
                //                    where bs.Madonvi == maDonVi
                //                    select c;
                // 🔹 Thống kê CHITIET_LICHKHAM qua MAPHONG → DONVI_PHONG → DONVI
                var lichKhamQuery = from c in _context.ChitietLichkhams
                                    join p in _context.Phongkhams on c.Maphong equals p.Maphong
                                    join dp in _context.DonviPhongs on p.Maphong equals dp.Maphong
                                    join dv in _context.Donvis on dp.Madonvi equals dv.Madonvi
                                    where dv.Madonvi == maDonVi
                                    select c;

                var tongLichKham = await lichKhamQuery.SumAsync(c => (decimal?)c.Thanhtientn ?? 0);
                var soLuongLichKham = await lichKhamQuery.CountAsync();



                // 🔹 Thống kê PHIEUCHIDINH
                var phieuChiDinhQuery = from pc in _context.Phieuchidinhs
                                        join bs in _context.Bacsis on pc.MapkNavigation.Mabs equals bs.Mabs
                                        where bs.Madonvi == maDonVi
                                        select pc;

                var tongPhieuChiDinh = await phieuChiDinhQuery.SumAsync(pc => pc.Thanhtiencd ?? 0);
                var soLuongPhieuChiDinh = await phieuChiDinhQuery.CountAsync();

                // 🔹 Thống kê TOATHUOC
                var toaThuocQuery = from tt in _context.Toathuocs
                                    join bs in _context.Bacsis on tt.MapkNavigation.Mabs equals bs.Mabs
                                    where bs.Madonvi == maDonVi
                                    select tt;

                var tongToaThuoc = await toaThuocQuery.SumAsync(tt => tt.Thanhtientt ?? 0);
                var soLuongToaThuoc = await toaThuocQuery.CountAsync();

                // 🔹 Tổng tất cả
                decimal tongTatCa = tongLichKham + tongPhieuChiDinh + tongToaThuoc;

                // 🔹 Tổng số lượng tất cả
                int tongSoLuongTatCa = soLuongLichKham + soLuongPhieuChiDinh + soLuongToaThuoc;

                // 🔹 Trả dữ liệu
                return Ok(new
                {
                    MaDonVi = maDonVi,
                    TenDonVi = _context.Donvis.FirstOrDefault(d => d.Madonvi == maDonVi)?.Tendonvi,

                    // Chi tiết từng loại
                    ChiTietLichKham = new { TongTien = tongLichKham, SoLuong = soLuongLichKham },
                    PhieuChiDinh = new { TongTien = tongPhieuChiDinh, SoLuong = soLuongPhieuChiDinh },
                    ToaThuoc = new { TongTien = tongToaThuoc, SoLuong = soLuongToaThuoc },

                    // Tổng chung
                    TongTatCa = tongTatCa,
                    TongSoLuongTatCa = tongSoLuongTatCa
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi thống kê hóa đơn.", error = ex.Message });
            }
        }

        [HttpGet("TimKiem_QL")]
        public async Task<IActionResult> TimKiemBacSi_QL([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(new List<object>()); // Trả về rỗng nếu không nhập

            keyword = keyword.Trim();

            var ds = await _context.Bacsis
                .Include(bs => bs.MadonviNavigation)
                .Include(bs => bs.MatruongkhoaNavigation)
                .Include(bs => bs.MaquyenNavigation)
                .Where(x => x.Mabs.Contains(keyword) || x.Tenbs.Contains(keyword))
                .Select(bs => new
                {
                    MaBS = bs.Mabs,
                    TenBS = bs.Tenbs ?? "",
                    GioiTinh = bs.Gioitinh ?? "",
                    NgaySinh = bs.Ngaysinh.HasValue ? bs.Ngaysinh.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                    SDT = bs.Sdt ?? "",
                    Mota = bs.Mota ?? "",
                    HinhAnh = bs.Hinhanh ?? "",
                    Email = bs.Email ?? "",
                    TenDonVi = bs.MadonviNavigation != null ? bs.MadonviNavigation.Tendonvi : "",
                    Quyen = bs.MaquyenNavigation != null ? bs.MaquyenNavigation.Motaquyen : "",
                    TenTruongKhoa = bs.MatruongkhoaNavigation != null ? bs.MatruongkhoaNavigation.Tenbs : ""
                })
                .ToListAsync();

            return Ok(ds);
        }


        //[HttpGet("TatCa")]
        //public async Task<IActionResult> LayTatCaBacSi()
        //{
        //    try
        //    {
        //        var ds = await _context.Bacsis
        //            .Include(bs => bs.MadonviNavigation)
        //            .Include(bs => bs.MatruongkhoaNavigation)
        //            .Include(bs => bs.MaquyenNavigation)
        //            .Select(bs => new BacSiDto
        //            {
        //                MaBS = bs.Mabs,
        //                TenBS = bs.Tenbs != null ? bs.Tenbs : "",
        //                GioiTinh = bs.Gioitinh != null ? bs.Gioitinh : "",
        //                //NgaySinh = bs.Ngaysinh.HasValue ? bs.Ngaysinh.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
        //                NgaySinh = bs.Ngaysinh.HasValue
        //       ? DateOnly.FromDateTime(bs.Ngaysinh.Value)
        //       : (DateOnly?)null,
        //                SDT = bs.Sdt != null ? bs.Sdt : "",
        //                Email = bs.Email != null ? bs.Email : "",
        //                TenDonVi = bs.MadonviNavigation != null ? bs.MadonviNavigation.Tendonvi : "",
        //                Quyen = bs.MaquyenNavigation != null ? bs.MaquyenNavigation.Motaquyen : "",
        //                TenTruongKhoa = bs.MatruongkhoaNavigation != null ? bs.MatruongkhoaNavigation.Tenbs : "",
        //                HinhAnh = bs.Hinhanh != null ? bs.Hinhanh : "",
        //                //ImageObject = null
        //            })
        //            .ToListAsync();

        //        return Ok(ds);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Lỗi lấy danh sách bác sĩ: " + ex.Message });
        //    }
        //}

        [HttpGet("TatCa")]
        public async Task<IActionResult> LayTatCaBacSi()
        {
            try
            {
                // Bước 1: Lấy danh sách bác sĩ từ database (EF vẫn trả DateOnly?)
                var dsRaw = await _context.Bacsis
                    .Include(bs => bs.MadonviNavigation)
                    .Include(bs => bs.MatruongkhoaNavigation)
                    .Include(bs => bs.MaquyenNavigation)
                    .ToListAsync(); // 🔹 EF load dữ liệu vào memory

                // Bước 2: Map sang DTO trong memory
                var ds = dsRaw.Select(bs => new BacSiDto
                {
                    MaBS = bs.Mabs ?? "",
                    TenBS = bs.Tenbs ?? "",
                    GioiTinh = bs.Gioitinh ?? "",
                    NgaySinh = bs.Ngaysinh, // ✅ đã là DateOnly?, không cần FromDateTime
                    SDT = bs.Sdt ?? "",
                    Email = bs.Email ?? "",
                    MaDonVi = bs.Madonvi ?? "",
                    TenDonVi = bs.MadonviNavigation?.Tendonvi ?? "",
                    Quyen = bs.MaquyenNavigation?.Motaquyen ?? "",
                    TenTruongKhoa = bs.MatruongkhoaNavigation?.Tenbs ?? "",
                    HinhAnh = bs.Hinhanh ?? ""
                }).ToList();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi lấy danh sách bác sĩ: " + ex.Message });
            }
        }



        [HttpGet("TatCa/DonVi/BacSi")]
        public async Task<IActionResult> LayTatCaDonViBacSi()
        {
            var ds = await _context.Donvis
                .Where(d => string.Compare(d.Madonvi, "DVI001") >= 0 && string.Compare(d.Madonvi, "DVI017") <= 0)
                .OrderBy(d => d.Madonvi)
                .Select(d => new { d.Madonvi, d.Tendonvi })
                .ToListAsync();

            return Ok(ds);
        }





        [HttpGet("TheoNgayVaDonVi")]
        public async Task<IActionResult> LayBacSiTheoNgayVaDonVi([FromQuery] DateTime? ngay, [FromQuery] string? tenDonVi)
        {
            try
            {
                if (tenDonVi == "Tất cả")
                    tenDonVi = null; // ✅ nếu chọn tất cả thì bỏ điều kiện lọc đơn vị

                var query = _context.Bangphancongs
                    .Include(bp => bp.MabsNavigation)
                        .ThenInclude(bs => bs.MadonviNavigation)
                    .Include(bp => bp.MabsNavigation)
                        .ThenInclude(bs => bs.MaquyenNavigation)
                    .Include(bp => bp.MabsNavigation)
                        .ThenInclude(bs => bs.MatruongkhoaNavigation)
                    .AsQueryable();

                if (ngay.HasValue)
                    query = query.Where(bp => bp.Ngaylam == DateOnly.FromDateTime(ngay.Value));

                var dsPhanCong = await query.ToListAsync();

                var ds = dsPhanCong
                    .Where(bp => bp.MabsNavigation != null &&
                                (string.IsNullOrEmpty(tenDonVi) || bp.MabsNavigation.MadonviNavigation.Tendonvi == tenDonVi))
                    .Select(bp => new BacSiDto
                    {
                        MaBS = bp.MabsNavigation.Mabs,
                        TenBS = bp.MabsNavigation.Tenbs ?? "",
                        GioiTinh = bp.MabsNavigation.Gioitinh ?? "",
                        //NgaySinh = bp.MabsNavigation.Ngaysinh.HasValue
                        //            ? bp.MabsNavigation.Ngaysinh.Value.ToDateTime(TimeOnly.MinValue)
                        //            : (DateTime?)null,

                        SDT = bp.MabsNavigation.Sdt ?? "",
                        Email = bp.MabsNavigation.Email ?? "",
                        TenDonVi = bp.MabsNavigation.MadonviNavigation?.Tendonvi ?? "",
                        Quyen = bp.MabsNavigation.MaquyenNavigation?.Motaquyen ?? "",
                        TenTruongKhoa = bp.MabsNavigation.MatruongkhoaNavigation?.Tenbs ?? "",
                        HinhAnh = bp.MabsNavigation.Hinhanh ?? "",
                        // ImageObject = null
                    })
                    .ToList();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi lấy danh sách bác sĩ: " + ex.Message });
            }
        }
    }
}
