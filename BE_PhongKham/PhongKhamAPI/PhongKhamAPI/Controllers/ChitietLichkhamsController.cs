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
    public class ChitietLichkhamsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public ChitietLichkhamsController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        private string GenerateNewMaptn()
        {
            // Lấy bản ghi có mã lớn nhất hiện có
            var lastRecord = _context.ChitietLichkhams
                .OrderByDescending(x => x.Maptn)
                .FirstOrDefault();

            // Nếu chưa có bản ghi nào → bắt đầu từ PTN001
            if (lastRecord == null || string.IsNullOrEmpty(lastRecord.Maptn))
            {
                return "PTN001";
            }

            // Tách phần số ở cuối mã
            string lastCode = lastRecord.Maptn;  // VD: "PTN007"
            string numberPart = new string(lastCode.Where(char.IsDigit).ToArray());

            int nextNumber = int.Parse(numberPart) + 1;
            return "PTN" + nextNumber.ToString("D3"); // thành PTN008
        }
        [HttpPost]
        public async Task<IActionResult> CreateChitietLichkham([FromBody] ChitietLichkhamDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Gọi hàm tự sinh mã
            string newMaptn = GenerateNewMaptn();

            var entity = new ChitietLichkham
            {
                Maptn = newMaptn,
                Mabn = dto.Mabn,
                Stt = dto.Stt,
                Trieuchung = dto.Trieuchung,
                Maphong = dto.Maphong,
                Manv = dto.Manv,
                Ngaytiepnhan = dto.Ngaytiepnhan
            };

            _context.ChitietLichkhams.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Thêm chi tiết lịch khám thành công!",
                maptn = newMaptn
            });
        }

        // GET: api/Phongkhams
        //[HttpGet("stt-theo-phong/{maPhong}")]
        //public async Task<IActionResult> LaySTTTheoPhong(string maPhong)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(maPhong))
        //            return BadRequest(new { message = "Mã phòng không hợp lệ." });

        //        // Đếm số phiếu đã có trong phòng này
        //        int soLuongDaCo = await _context.ChitietLichkhams
        //            .CountAsync(c => c.Maphong == maPhong);

        //        int sttMoi = soLuongDaCo + 1;

        //        return Ok(new { MaPhong = maPhong, STT = sttMoi });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
        //    }
        //}

        [HttpGet("stt-theo-phong/{maPhong}")]
        public async Task<IActionResult> LaySTTTheoPhong(string maPhong)
        {
            try
            {
                if (string.IsNullOrEmpty(maPhong))
                    return BadRequest(new { message = "Mã phòng không hợp lệ." });

                DateTime today = DateTime.Today; // Lấy ngày hôm nay (không tính giờ)

                // Đếm số phiếu đã có trong phòng này **trong ngày hôm nay**
                int soLuongDaCo = await _context.ChitietLichkhams
                    .CountAsync(c => c.Maphong == maPhong &&
                                     c.Ngaytiepnhan.HasValue &&
                                     c.Ngaytiepnhan.Value.Date == today);

                int sttMoi = soLuongDaCo + 1;

                return Ok(new { MaPhong = maPhong, STT = sttMoi });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }


        //// GET: api/ChitietLichkhams
        //[HttpGet("tat-ca")]

        //public async Task<IActionResult> LayTatCaChitietLichkham()
        //{
        //    try
        //    {
        //        var danhSach = await _context.ChitietLichkhams
        //            .Include(c => c.MabnNavigation)
        //            .Include(c => c.ManvNavigation)
        //            .Include(c => c.MaphongNavigation)
        //            .ToListAsync();

        //        var result = danhSach.Select(c => new ChitietLichkhamDto
        //        {
        //            Maptn = c.Maptn,
        //            Mabn = c.Mabn,
        //            Tenbn = c.MabnNavigation?.Tenbn,
        //            Cccd = c.MabnNavigation?.Cccd,
        //            Stt = c.Stt,
        //            Trieuchung = c.Trieuchung,
        //            Maphong = c.Maphong,
        //            // 🔹 Lấy Madonvi và Tendonvi từ DONVI_PHONG
        //            Madonvi = c.MaphongNavigation.DonviPhongs
        //            .Select(dp => dp.Madonvi)
        //            .FirstOrDefault(),
        //            Tendonvi = c.MaphongNavigation.DonviPhongs
        //            .Select(dp => dp.MadonviNavigation.Tendonvi)
        //            .FirstOrDefault(),
        //            Manv = c.ManvNavigation?.Tennv ?? c.Manv,
        //            Ngaytiepnhan = c.Ngaytiepnhan
        //        }).ToList();





        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Lỗi khi lấy dữ liệu phiếu khám: " + ex.Message });
        //    }
        //}
        // GET: api/ChitietLichkhams/tat-ca
        [HttpGet("tat-ca")]
        public async Task<IActionResult> LayTatCaChitietLichkham()
        {
            try
            {
                var danhSach = await _context.ChitietLichkhams
                    .Include(c => c.MabnNavigation)
                    .Include(c => c.ManvNavigation)
                    .Include(c => c.MaphongNavigation)
                        .ThenInclude(p => p.DonviPhongs)                 // liên kết PHONGKHAM -> DONVI_PHONG
                            .ThenInclude(dp => dp.MadonviNavigation)     // liên kết DONVI_PHONG -> DONVI
                    .ToListAsync();

                var result = danhSach.Select(c => new ChitietLichkhamDto
                {
                    Maptn = c.Maptn,
                    Mabn = c.Mabn,
                    Tenbn = c.MabnNavigation?.Tenbn,
                    Cccd = c.MabnNavigation?.Cccd,
                    Stt = c.Stt,
                    Trieuchung = c.Trieuchung,
                    Maphong = c.Maphong,
                    Madonvi = c.MaphongNavigation?.DonviPhongs
                                .Select(dp => dp.Madonvi)
                                .FirstOrDefault(),
                    Tendonvi = c.MaphongNavigation?.DonviPhongs
                                .Select(dp => dp.MadonviNavigation.Tendonvi)
                                .FirstOrDefault(),
                    Manv = c.ManvNavigation?.Tennv ?? c.Manv,
                    Ngaytiepnhan = c.Ngaytiepnhan
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy dữ liệu phiếu khám: " + ex.Message });
            }
        }

        // PUT: api/ChitietLichkhams/cap-nhat/{maptn}
        [HttpPut("cap-nhat/{maptn}")]
        public async Task<IActionResult> CapNhatChitietLichkham(string maptn, [FromBody] ChitietLichkhamDto dto)
        {
            if (string.IsNullOrEmpty(maptn))
                return BadRequest(new { message = "Mã phiếu tiếp nhận không hợp lệ." });

            var chitiet = await _context.ChitietLichkhams.FirstOrDefaultAsync(c => c.Maptn == maptn);

            if (chitiet == null)
                return NotFound(new { message = $"Không tìm thấy chi tiết lịch khám có mã {maptn}." });

            try
            {
                // Cập nhật thông tin
                chitiet.Mabn = dto.Mabn ?? chitiet.Mabn;
                chitiet.Stt = dto.Stt != 0 ? dto.Stt : chitiet.Stt;
                chitiet.Trieuchung = dto.Trieuchung ?? chitiet.Trieuchung;
                chitiet.Maphong = dto.Maphong ?? chitiet.Maphong;
                chitiet.Manv = dto.Manv ?? chitiet.Manv;
                chitiet.Ngaytiepnhan = dto.Ngaytiepnhan != default ? dto.Ngaytiepnhan : chitiet.Ngaytiepnhan;

                _context.Entry(chitiet).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Cập nhật chi tiết lịch khám thành công!",
                    maptn = chitiet.Maptn
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi cập nhật chi tiết lịch khám: " + ex.Message });
            }
        }
        // GET: api/ChitietLichkhams/timkiem?keyword=an
        [HttpGet("timkiem")]
        public async Task<ActionResult<IEnumerable<ChitietLichkhamDto>>> TimKiemChiTietLichKham(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });

            keyword = keyword.Trim().ToLower();

            var ketQua = await (from ct in _context.ChitietLichkhams
                                join bn in _context.Benhnhans on ct.Mabn equals bn.Mabn
                                join nv in _context.Nhanviens on ct.Manv equals nv.Manv into tmpNv
                                from nvk in tmpNv.DefaultIfEmpty()
                                join p in _context.Phongkhams on ct.Maphong equals p.Maphong into tmpPhong
                                from pk in tmpPhong.DefaultIfEmpty()
                                where bn.Tenbn.ToLower().Contains(keyword)
                                   || bn.Sdt.ToLower().Contains(keyword)
                                   || bn.Cccd.ToLower().Contains(keyword)
                                orderby ct.Ngaytiepnhan descending
                                select new ChitietLichkhamDto
                                {
                                    Maptn = ct.Maptn,
                                    Mabn = bn.Mabn,
                                    Tenbn = bn.Tenbn,
                                    Cccd = bn.Cccd,
                                    Sdt = bn.Sdt,
                                    Trieuchung = ct.Trieuchung,
                                    Maphong = pk != null ? pk.Maphong : ct.Maphong,
                                    //Tenphong = pk != null ? pk.Tenphong : null,
                                    Manv = nvk != null ? nvk.Tennv : ct.Manv,
                                    Ngaytiepnhan = ct.Ngaytiepnhan,
                                    Stt = ct.Stt
                                }).ToListAsync();

            if (ketQua == null || ketQua.Count == 0)
                return NotFound(new { message = "Không tìm thấy lịch khám phù hợp!" });

            return Ok(ketQua);
        }
        // ============================
        // API: Lấy phiếu tiếp nhận chưa thanh toán
        // ============================
        [HttpGet("ChuaThanhToan")]
        public async Task<ActionResult<IEnumerable<object>>> GetPhieuTiepNhanChuaThanhToan()
        {
            var result = await (from ptn in _context.ChitietLichkhams
                                join bn in _context.Benhnhans on ptn.Mabn equals bn.Mabn
                                where ptn.Trangthai == "Chưa thanh toán"
                                select new
                                {
                                    MAPTN = ptn.Maptn,
                                    MABN = bn.Mabn,
                                    TENBN = bn.Tenbn,

                                }).ToListAsync();

            if (result == null || result.Count == 0)
            {
                return NotFound(new { message = "Không có phiếu tiếp nhận nào chưa thanh toán." });
            }

            return Ok(result);
        }
        [HttpGet("ChiTietPhieuTiepNhan/{maptn}")]
        public async Task<ActionResult<object>> GetChiTietPhieuTiepNhanTheoMa(string maptn)
        {
            if (string.IsNullOrEmpty(maptn))
                return BadRequest(new { message = "Vui lòng nhập mã phiếu tiếp nhận." });

            // 🔹 Lấy thông tin chi tiết phiếu tiếp nhận
            var phieuTiepNhan = await _context.ChitietLichkhams
                .Where(p => p.Maptn == maptn)
                .Select(p => new
                {
                    MAPTN = p.Maptn,
                    STT = p.Stt,
                    TRIEUCHUNG = p.Trieuchung,
                    MAPHONG = p.Maphong,
                    NGAYTIEPNHAN = p.Ngaytiepnhan,
                    THANHTIENTN = p.Thanhtientn
                })
                .FirstOrDefaultAsync();

            if (phieuTiepNhan == null)
                return NotFound(new { message = $"Không tìm thấy phiếu tiếp nhận có mã: {maptn}" });

            // 🔹 Nếu sau này bạn muốn trả thêm dữ liệu khác (ví dụ: thông tin bệnh nhân hoặc nhân viên), có thể join thêm tại đây

            // 🔹 Trả về kết quả
            return Ok(phieuTiepNhan);
        }

        private bool ChitietLichkhamExists(string id)
        {
            return _context.ChitietLichkhams.Any(e => e.Maptn == id);
        }
    }
}
