using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Dtos;
using PhongKhamAPI.Models;

namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhieukhambenhsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public PhieukhambenhsController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // GET: api/Phieukhambenhs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Phieukhambenh>>> GetPhieukhambenhs()
        {
            return await _context.Phieukhambenhs.ToListAsync();
        }

        ////CẦN SỬA THEO BS
        //[HttpGet("ChuaKham")]
        //public async Task<IActionResult> GetDanhSachChuaKham()
        //{
        //    var result = await _context.ChitietLichkhams
        //        .Where(c => c.Trangthai == "Đã thanh toán")
        //        .Include(c => c.MabnNavigation) // load bệnh nhân
        //        .Select(c => new
        //        {
        //            STT = c.Stt,
        //            MaBN = c.Mabn,
        //            TenBN = c.MabnNavigation.Tenbn,
        //            GioiTinh = c.MabnNavigation.Gioitinh,
        //            NgaySinh = c.MabnNavigation.Ngaysinh,
        //            SDT = c.MabnNavigation.Sdt,
        //            DiaChi = c.MabnNavigation.Diachi,
        //            CCCD = c.MabnNavigation.Cccd,
        //            THEBHYT = c.MabnNavigation.Thebhyt,
        //            TrieuChung = c.Trieuchung,
        //            NgayTiepNhan = c.Ngaytiepnhan,
        //            TrangThai = c.Trangthai
        //        })
        //        .ToListAsync();

        //    return Ok(result);
        //}


        [HttpGet("ChuaKhamTheoBacSi")]
        public async Task<IActionResult> GetDanhSachChuaKhamTheoBacSi(string mabs)
        {
            var today = DateTime.Today;
            var todayDateOnly = DateOnly.FromDateTime(today);

            // Khung giờ
            var sangStart = new TimeSpan(7, 0, 0);
            var sangEnd = new TimeSpan(11, 0, 0);
            var chieuStart = new TimeSpan(13, 0, 0);
            var chieuEnd = new TimeSpan(17, 0, 0);

            var result = await _context.ChitietLichkhams
                .Where(c => c.Trangthai == "Đã thanh toán"
                         && c.Ngaytiepnhan.HasValue
                         && c.Ngaytiepnhan.Value.Date == today)
                .Include(c => c.MabnNavigation)
                .Join(_context.Bangphancongs,
                      lich => lich.Maphong,
                      pc => pc.Maphong,
                      (lich, pc) => new { lich, pc })
                .Where(x => x.pc.Mabs == mabs
                        && x.pc.Ngaylam == todayDateOnly
                        && (
                                // Điều kiện CA SÁNG
                                (x.pc.Maca == "SANG"
                                    && x.lich.Ngaytiepnhan.Value.TimeOfDay >= sangStart
                                    && x.lich.Ngaytiepnhan.Value.TimeOfDay < sangEnd)
                                ||
                                // Điều kiện CA CHIỀU
                                (x.pc.Maca == "CHIEU"
                                    && x.lich.Ngaytiepnhan.Value.TimeOfDay >= chieuStart
                                    && x.lich.Ngaytiepnhan.Value.TimeOfDay < chieuEnd)
                           )
                      )
                .Select(x => new
                {
                    STT = x.lich.Stt,
                    MaBN = x.lich.Mabn,
                    TenBN = x.lich.MabnNavigation.Tenbn,
                    GioiTinh = x.lich.MabnNavigation.Gioitinh,
                    NgaySinh = x.lich.MabnNavigation.Ngaysinh,
                    SDT = x.lich.MabnNavigation.Sdt,
                    DiaChi = x.lich.MabnNavigation.Diachi,
                    CCCD = x.lich.MabnNavigation.Cccd,
                    TheBHYT = x.lich.MabnNavigation.Thebhyt,
                    TrieuChung = x.lich.Trieuchung,
                    NgayTiepNhan = x.lich.Ngaytiepnhan,
                    TrangThai = x.lich.Trangthai,
                    PhongKham = x.lich.Maphong,
                    NgayLam = x.pc.Ngaylam,
                    CaLam = x.pc.Maca
                })
                .OrderBy(x => x.STT)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("TimKiemTheoBacSi")]
        public async Task<IActionResult> TimKiemTheoBacSi(string mabs, string keyword)
        {
            if (string.IsNullOrWhiteSpace(mabs))
                return BadRequest("Thiếu mã bác sĩ.");

            keyword = keyword?.Trim() ?? "";

            var today = DateTime.Today;
            var todayDateOnly = DateOnly.FromDateTime(today);

            // Khung giờ
            var sangStart = new TimeSpan(7, 0, 0);
            var sangEnd = new TimeSpan(11, 0, 0);
            var chieuStart = new TimeSpan(13, 0, 0);
            var chieuEnd = new TimeSpan(17, 0, 0);

            var result = await _context.ChitietLichkhams
                .Where(c => c.Trangthai == "Đã thanh toán"
                         && c.Ngaytiepnhan.HasValue
                         && c.Ngaytiepnhan.Value.Date == today)
                .Include(c => c.MabnNavigation)
                .Join(_context.Bangphancongs,
                      lich => lich.Maphong,
                      pc => pc.Maphong,
                      (lich, pc) => new { lich, pc })
                .Where(x => x.pc.Mabs == mabs
                        && x.pc.Ngaylam == todayDateOnly
                        &&
                        (
                            (x.pc.Maca == "SANG"
                                && x.lich.Ngaytiepnhan.Value.TimeOfDay >= sangStart
                                && x.lich.Ngaytiepnhan.Value.TimeOfDay < sangEnd)
                            ||
                            (x.pc.Maca == "CHIEU"
                                && x.lich.Ngaytiepnhan.Value.TimeOfDay >= chieuStart
                                && x.lich.Ngaytiepnhan.Value.TimeOfDay < chieuEnd)
                        )
                        &&
                        (
                            x.lich.Mabn!.Contains(keyword) ||
                            x.lich.MabnNavigation.Tenbn.Contains(keyword)
                        )
                    )
                .Select(x => new
                {
                    STT = x.lich.Stt,
                    MaBN = x.lich.Mabn,
                    TenBN = x.lich.MabnNavigation.Tenbn,
                    GioiTinh = x.lich.MabnNavigation.Gioitinh,
                    NgaySinh = x.lich.MabnNavigation.Ngaysinh,
                    SDT = x.lich.MabnNavigation.Sdt,
                    DiaChi = x.lich.MabnNavigation.Diachi,
                    CCCD = x.lich.MabnNavigation.Cccd,
                    TheBHYT = x.lich.MabnNavigation.Thebhyt,
                    TrieuChung = x.lich.Trieuchung,
                    NgayTiepNhan = x.lich.Ngaytiepnhan,
                    TrangThai = x.lich.Trangthai,
                    PhongKham = x.lich.Maphong,
                    NgayLam = x.pc.Ngaylam,
                    CaLam = x.pc.Maca
                })
                .OrderBy(x => x.STT)
                .ToListAsync();

            return Ok(result);
        }




        // GET: api/Phieukhambenhs/TaoMaMoi
        [HttpGet("TaoMaMoi")]
        public async Task<IActionResult> TaoMaPhieuKhamMoi()
        {
            // Lấy mã lớn nhất hiện có
            string lastID = await _context.Phieukhambenhs
                                .OrderByDescending(p => p.Mapk)
                                .Select(p => p.Mapk)
                                .FirstOrDefaultAsync();

            string newID = "";

            if (string.IsNullOrEmpty(lastID))
            {
                newID = "PK001";
            }
            else
            {
                int number = int.Parse(lastID.Substring(2)); // lấy phần số
                number++;
                newID = "PK" + number.ToString("000"); // format 3 số
            }

            return Ok(newID);
        }

        // GET: api/Phieukhambenhs/GetByMaBN/BN001
        [HttpGet("GetThongTinKhamByMaBN/{maBN}")]
        public async Task<IActionResult> GetThongTinKhamByMaBN(string maBN)
        {
            try
            {
                var thongTin = await (from pk in _context.Phieukhambenhs
                                      join bn in _context.Benhnhans on pk.Mabn equals bn.Mabn
                                      join lk in _context.ChitietLichkhams on bn.Mabn equals lk.Mabn
                                      where bn.Mabn == maBN && lk.Trangthai == "Đã khám"
                                      select new
                                      {
                                          // 🧩 Thông tin bệnh nhân
                                          MaBN = bn.Mabn,
                                          TenBN = bn.Tenbn,
                                          GioiTinh = bn.Gioitinh,
                                          NgaySinh = bn.Ngaysinh,
                                          DiaChi = bn.Diachi,

                                          // 🧩 Thông tin phiếu khám
                                          MaPK = pk.Mapk,
                                          MaBS = pk.Mabs,
                                          ChanDoan = pk.Chandoan,
                                          KetLuan = pk.Ketluan,
                                          NgayKham = pk.Ngaykham,

                                          // 🧩 Thông tin chi tiết lịch khám
                                          MaPTN = lk.Maptn,
                                          Trieuchung = lk.Trieuchung,
                                          MaPhong = lk.Maphong,
                                          NgayTiepNhan = lk.Ngaytiepnhan,
                                          TrangThai = lk.Trangthai
                                      }).ToListAsync();

                if (thongTin == null || thongTin.Count == 0)
                {
                    return NotFound(new { Message = "Không tìm thấy thông tin khám cho bệnh nhân hoặc chưa có phiếu đã khám." });
                }

                return Ok(thongTin);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "Lỗi khi truy xuất dữ liệu", Error = ex.Message });
            }
        }



        [HttpPost("LuuPhieu")]
        public async Task<IActionResult> LuuPhieu([FromBody] PhieuKhamRequest model)
        {
            if (model == null || string.IsNullOrEmpty(model.Mapk) || string.IsNullOrEmpty(model.Mabn))
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });

            try
            {
                // ✅ Tìm phiếu khám theo mã
                var exist = await _context.Phieukhambenhs
                    .FirstOrDefaultAsync(p => p.Mapk == model.Mapk);

                if (exist != null)
                {
                    // 🔹 Cập nhật chẩn đoán & kết luận cho phiếu đã có
                    exist.Chandoan = model.Chandoan;
                    exist.Ketluan = model.Ketluan;

                    await _context.SaveChangesAsync();
                }
                else
                {
                    // 🔹 Tạo phiếu khám mới
                    var pk = new Phieukhambenh
                    {
                        Mapk = model.Mapk,
                        Mabn = model.Mabn,
                        Mabs = model.Mabs,
                        Chandoan = model.Chandoan,
                        Ketluan = model.Ketluan,
                        Ngaykham = DateTime.Now.Date
                    };

                    _context.Phieukhambenhs.Add(pk);
                    await _context.SaveChangesAsync();
                }

                // ✅ Cập nhật trạng thái lịch khám của bệnh nhân
                var lich = await _context.ChitietLichkhams
                    .FirstOrDefaultAsync(l => l.Mabn == model.Mabn && l.Trangthai == "Đã thanh toán");

                if (lich != null)
                {
                    lich.Trangthai = "Đã khám";
                    await _context.SaveChangesAsync();
                }

                return Ok(new { message = " Đã lưu phiếu khám và cập nhật trạng thái lịch khám thành công!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = " Lỗi khi lưu phiếu khám: " + ex.Message });
            }
        }


        [HttpGet("KiemTraPhieuChuaHoanTat/{maBN}")]
        public async Task<IActionResult> KiemTraPhieuChuaHoanTat(string maBN)
        {
            if (string.IsNullOrEmpty(maBN))
                return BadRequest(new { message = "Thiếu mã bệnh nhân!" });

            // Tìm phiếu khám chưa có chẩn đoán hoặc kết luận
            var phieu = await _context.Phieukhambenhs
                .Where(p => p.Mabn == maBN && (p.Chandoan == null || p.Ketluan == null || p.Chandoan == "" || p.Ketluan == ""))
                .OrderByDescending(p => p.Ngaykham)
                .FirstOrDefaultAsync();

            if (phieu != null)
                return Ok(new { Mapk = phieu.Mapk });

            return NotFound(new { message = "Bệnh nhân chưa có phiếu khám nào chưa hoàn tất!" });
        }


    }
}
