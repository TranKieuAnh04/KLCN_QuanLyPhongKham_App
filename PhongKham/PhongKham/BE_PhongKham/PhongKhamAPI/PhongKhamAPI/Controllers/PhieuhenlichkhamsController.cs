using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Dtos;
using PhongKhamAPI.Models;

namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhieuHenController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public PhieuHenController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // GET: api/PhieuHen
        // Lấy tất cả phiếu hẹn, kèm tên bệnh nhân và triệu chứng
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetPhieuHens()
        {
            var lichHens = await (from lh in _context.Phieuhenlichkhams
                                  join bn in _context.Benhnhans on lh.Mabn equals bn.Mabn
                                  join ct in _context.ChitietLichkhams on bn.Mabn equals ct.Mabn into tmp
                                  from ctk in tmp.DefaultIfEmpty()
                                  where lh.Trangthai == "Chưa tiếp nhận" || lh.Trangthai == null
                                  orderby lh.Ngaygiokham descending
                                  select new PhieuHenDto
                                  {
                                      Madk = lh.Madk,
                                      Mabn = bn.Mabn,
                                      Tenbn = bn.Tenbn,
                                      Ngaykham = lh.Ngaygiokham,


                                      TrieuChung = ctk != null ? ctk.Trieuchung : "Chưa có"
                                  }).ToListAsync();

            return Ok(lichHens);
        }




        // GET: api/PhieuHen/5
        // Lấy phiếu hẹn theo mã
        //[HttpGet("{madk}")]
        //public async Task<ActionResult<object>> GetPhieuHen(string madk)
        //{
        //    var phieuHen = await (from lh in _context.Phieuhenlichkhams
        //                          join bn in _context.Benhnhans on lh.Mabn equals bn.Mabn
        //                          where lh.Madk == madk
        //                          select new
        //                          {
        //                              lh.Madk,
        //                              bn.Mabn,
        //                              bn.Tenbn,
        //                              Ngaykham = lh.Ngaygiokham,
        //                              TrieuChung = lh.Trieuchung // ✅ Lấy trực tiếp từ PHIEUHENLICHKHAM
        //                          }).FirstOrDefaultAsync();

        //    if (phieuHen == null)
        //        return NotFound(new { message = "Không tìm thấy phiếu hẹn!" });

        //    return Ok(phieuHen);
        //}

        // GET: api/PhieuHen/timkiem?keyword=an
        [HttpGet("timkiem")]
        public async Task<ActionResult<IEnumerable<PhieuHenDto>>> TimKiemPhieuHen(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });

            keyword = keyword.Trim().ToLower();

            var ketQua = await (from lh in _context.Phieuhenlichkhams
                                join bn in _context.Benhnhans on lh.Mabn equals bn.Mabn
                                join ct in _context.ChitietLichkhams on bn.Mabn equals ct.Mabn into tmp
                                from ctk in tmp.DefaultIfEmpty()
                                where bn.Tenbn.ToLower().Contains(keyword)
                                   || bn.Sdt.ToLower().Contains(keyword)
                                   || bn.Cccd.ToLower().Contains(keyword)
                                orderby lh.Ngaygiokham descending
                                select new PhieuHenDto
                                {
                                    Madk = lh.Madk,
                                    Mabn = bn.Mabn,
                                    Tenbn = bn.Tenbn,
                                    Ngaykham = lh.Ngaygiokham,

                                    TrieuChung = ctk != null ? ctk.Trieuchung : "Chưa có"
                                }).ToListAsync();

            if (ketQua == null || ketQua.Count == 0)
                return NotFound(new { message = "Không tìm thấy phiếu hẹn phù hợp!" });

            return Ok(ketQua);
        }
        public class TrangThaiRequest
        {
            public string TrangThai { get; set; }
        }

        [HttpPut("CapNhatTrangThaiTheoMaBN/{maBN}")]
        public async Task<IActionResult> CapNhatTrangThaiTheoMaBN(string maBN, [FromBody] TrangThaiRequest body)

        {
            try
            {
                if (string.IsNullOrWhiteSpace(maBN))
                    return BadRequest(new { message = "Thiếu mã bệnh nhân!" });

                string trangThai = body?.TrangThai ?? "Đã tiếp nhận";


                // 🔹 Tìm phiếu hẹn gần nhất của bệnh nhân này
                var phieuHen = await _context.Phieuhenlichkhams
                    .Where(p => p.Mabn == maBN)
                    .OrderByDescending(p => p.Ngaygiokham)
                    .FirstOrDefaultAsync();

                if (phieuHen == null)
                    return NotFound(new { message = $"Không tìm thấy phiếu hẹn của bệnh nhân {maBN}!" });

                // 🔹 Cập nhật trạng thái
                phieuHen.Trangthai = trangThai;

                _context.Phieuhenlichkhams.Update(phieuHen);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = $"Đã cập nhật trạng thái phiếu hẹn thành '{trangThai}' cho bệnh nhân {maBN}",
                    maBN,
                    trangThai
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
            }
        }
        // GET: api/PhieuHen/ChiTiet/{madk}
        // Lấy chi tiết phiếu hẹn, kèm thông tin bệnh nhân và bác sĩ
        // API trong controller PhieuHenController
        [HttpGet("tatca")]
        public async Task<ActionResult<IEnumerable<PhieuHenChiTietDto>>> GetAllPhieuHenChiTiet()
        {
            var ketQua = await (from ph in _context.Phieuhenlichkhams
                                join bn in _context.Benhnhans on ph.Mabn equals bn.Mabn
                                join bs in _context.Bacsis on ph.Mabs equals bs.Mabs into bsTmp
                                from bs in bsTmp.DefaultIfEmpty()
                                orderby ph.Ngaygiokham descending
                                select new PhieuHenChiTietDto
                                {
                                    Madk = ph.Madk,
                                    Mabn = bn.Mabn,
                                    Tenbn = bn.Tenbn,
                                    Cccd = bn.Cccd,
                                    Sdt = bn.Sdt,
                                    TrieuChung = ph.Trieuchung ?? "Chưa có",
                                    Mabs = bs != null ? bs.Mabs : null,
                                    Tenbs = bs != null ? bs.Tenbs : "Chưa có",
                                    NgayGioKham = ph.Ngaygiokham,
                                    NgayGioDangKy = ph.Ngaygiodk,
                                    TrangThai = ph.Trangthai
                                }).ToListAsync();

            if (ketQua == null || !ketQua.Any())
                return NotFound(new { message = "Không có phiếu hẹn nào!" });


            return Ok(ketQua);
        }
        //[HttpGet("{madk}")]
        //public async Task<ActionResult<object>> GetPhieuHenChiTietTheoMa(string madk)
        //{
        //    var ketQua = await (from ph in _context.Phieuhenlichkhams
        //                        join bn in _context.Benhnhans on ph.Mabn equals bn.Mabn
        //                        join bs in _context.Bacsis on ph.Mabs equals bs.Mabs into bsTmp
        //                        from bs in bsTmp.DefaultIfEmpty()

        //                        join dv in _context.Donvis on ph.Madonvi equals dv.Madonvi into dvTmp
        //                        from dv in dvTmp.DefaultIfEmpty()

        //                            // Lấy phòng từ bảng BANGPHANCONG (bác sĩ làm ở phòng nào)
        //                        join pc in _context.Bangphancongs on bs.Mabs equals pc.Mabs into pcTmp
        //                        from pc in pcTmp.DefaultIfEmpty()

        //                        join pk in _context.Phongkhams on pc.Maphong equals pk.Maphong into pkTmp
        //                        from pk in pkTmp.DefaultIfEmpty()

        //                        where ph.Madk == madk
        //                        select new
        //                        {
        //                            ph.Madk,
        //                            Mabn = bn.Mabn,
        //                            Tenbn = bn.Tenbn,
        //                            bn.Cccd,
        //                            bn.Sdt,
        //                            TrieuChung = ph.Trieuchung ?? "Chưa có",
        //                            Mabs = bs != null ? bs.Mabs : null,
        //                            Tenbs = bs != null ? bs.Tenbs : "Chưa có",
        //                            Donvi = dv != null ? dv.Tendonvi : "Chưa có",
        //                            Maphong = pk != null ? pk.Maphong : null,
        //                            Tenphong = pk != null ? pk.Tenphong : "Chưa có",
        //                            NgayGioKham = ph.Ngaygiokham,
        //                            NgayGioDangKy = ph.Ngaygiodk,
        //                            TrangThai = ph.Trangthai
        //                        }).FirstOrDefaultAsync();

        //    if (ketQua == null)
        //        return NotFound(new { message = "Không tìm thấy phiếu hẹn!" });

        //    return Ok(ketQua);
        //}

        [HttpGet("{madk}")]
        public async Task<ActionResult<object>> GetPhieuHenChiTietTheoMa(string madk)
        {
            var ketQua = await (from ph in _context.Phieuhenlichkhams
                                join bn in _context.Benhnhans on ph.Mabn equals bn.Mabn
                                join bs in _context.Bacsis on ph.Mabs equals bs.Mabs into bsTmp
                                from bs in bsTmp.DefaultIfEmpty()

                                join dv in _context.Donvis on ph.Madonvi equals dv.Madonvi into dvTmp
                                from dv in dvTmp.DefaultIfEmpty()

                                    // Lấy phòng từ bảng BANGPHANCONG (bác sĩ làm ở phòng nào)
                                join pc in _context.Bangphancongs on bs.Mabs equals pc.Mabs into pcTmp
                                from pc in pcTmp.DefaultIfEmpty()

                                join pk in _context.Phongkhams on pc.Maphong equals pk.Maphong into pkTmp
                                from pk in pkTmp.DefaultIfEmpty()

                                where ph.Madk == madk
                                select new
                                {
                                    ph.Madk,
                                    Mabn = bn.Mabn,
                                    Tenbn = bn.Tenbn,
                                    bn.Cccd,
                                    bn.Sdt,
                                    TrieuChung = ph.Trieuchung ?? "Chưa có",

                                    // 🩺 Bác sĩ
                                    Mabs = bs != null ? bs.Mabs : null,
                                    Tenbs = bs != null ? bs.Tenbs : "Chưa có",

                                    // 🏥 Đơn vị
                                    Madonvi = dv != null ? dv.Madonvi : null,
                                    Tendonvi = dv != null ? dv.Tendonvi : "Chưa có",

                                    // 🏢 Phòng
                                    Maphong = pk != null ? pk.Maphong : null,
                                    Tenphong = pk != null ? pk.Tenphong : "Chưa có",

                                    // ⏰ Thời gian
                                    NgayGioKham = ph.Ngaygiokham,
                                    NgayGioDangKy = ph.Ngaygiodk,
                                    TrangThai = ph.Trangthai
                                }).FirstOrDefaultAsync();

            if (ketQua == null)
                return NotFound(new { message = "Không tìm thấy phiếu hẹn!" });

            return Ok(ketQua);
        }
        // GET: api/PhieuHen/BacSiTheoPhong/{maPhong}
        // 🩺 Lấy danh sách bác sĩ theo mã phòng
        //[HttpGet("BacSiTheoPhong/{maPhong}")]
        //public async Task<ActionResult<IEnumerable<object>>> GetBacSiTheoPhong(string maPhong)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(maPhong))
        //            return BadRequest(new { message = "Thiếu mã phòng!" });

        //        // 🔹 Truy vấn lấy bác sĩ đang được phân công làm việc trong phòng này
        //        var danhSachBacSi = await (from pc in _context.Bangphancongs
        //                                   join bs in _context.Bacsis on pc.Mabs equals bs.Mabs
        //                                   where pc.Maphong == maPhong
        //                                   select new
        //                                   {
        //                                       bs.Mabs,
        //                                       bs.Tenbs
        //                                   })
        //                                   .Distinct()
        //                                   .ToListAsync();

        //        if (danhSachBacSi == null || !danhSachBacSi.Any())
        //            return NotFound(new { message = $"Không có bác sĩ nào trong phòng {maPhong}!" });

        //        return Ok(danhSachBacSi);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = $"Lỗi khi lấy danh sách bác sĩ: {ex.Message}" });
        //    }
        //}
        //[HttpGet("BacSiTheoPhong/{maPhong}")]
        //public async Task<ActionResult<IEnumerable<object>>> GetBacSiTheoPhong(string maPhong)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(maPhong))
        //            return BadRequest(new { message = "Thiếu mã phòng!" });

        //        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        //        var danhSachBacSi = await (from pc in _context.Bangphancongs
        //                                   join bs in _context.Bacsis on pc.Mabs equals bs.Mabs
        //                                   where pc.Maphong == maPhong
        //                                         && pc.Ngaylam == today
        //                                   select new
        //                                   {
        //                                       bs.Mabs,
        //                                       bs.Tenbs
        //                                   })
        //                                   .Distinct()
        //                                   .ToListAsync();

        //        if (!danhSachBacSi.Any())
        //            return NotFound(new { message = $"Không có bác sĩ nào trong phòng {maPhong} hôm nay!" });

        //        return Ok(danhSachBacSi);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = $"Lỗi khi lấy danh sách bác sĩ: {ex.Message}" });
        //    }
        //}
        [HttpGet("BacSiTheoPhong/{maPhong}")]
        public async Task<ActionResult> GetBacSiTheoPhongTheoCaHienTai(string maPhong)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maPhong))
                    return BadRequest(new { message = "Thiếu mã phòng!" });

                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                TimeSpan now = DateTime.Now.TimeOfDay;

                // Lấy tất cả ca làm việc
                var dsCa = await _context.CaLamviecs.ToListAsync();

                // Tìm ca hiện tại theo giờ
                var caHienTai = dsCa.FirstOrDefault(ca =>
    ca.Giobatdau.HasValue && ca.Gioketthuc.HasValue &&
    ca.Giobatdau.Value.ToTimeSpan() <= now &&
    ca.Gioketthuc.Value.ToTimeSpan() >= now);


                if (caHienTai == null)
                {
                    // Nếu không thuộc ca nào, thử xem ca sắp tới
                    var caSapToi = dsCa.FirstOrDefault(ca =>
    ca.Giobatdau.HasValue && ca.Giobatdau.Value.ToTimeSpan() > now);

                    if (caSapToi != null)
                    {
                        return Ok(new
                        {
                            message = $"Hiện tại không thuộc ca nào. Ca sắp tới là {caSapToi.Tenca} (bắt đầu lúc {caSapToi.Giobatdau:hh\\:mm})."
                        });
                    }
                    else
                    {
                        return Ok(new { message = "Đã hết ca làm việc trong ngày." });
                    }
                }

                // Lấy danh sách bác sĩ đang làm trong phòng & ca hiện tại
                var danhSachBacSi = await (
                    from pc in _context.Bangphancongs
                    join bs in _context.Bacsis on pc.Mabs equals bs.Mabs
                    where pc.Maphong == maPhong
                          && pc.Ngaylam == today
                          && pc.Maca == caHienTai.Maca
                    select new
                    {
                        bs.Mabs,
                        bs.Tenbs,
                        CaLam = caHienTai.Tenca,
                        GioBatDau = caHienTai.Giobatdau,
                        GioKetThuc = caHienTai.Gioketthuc
                    }
                ).Distinct().ToListAsync();

                if (!danhSachBacSi.Any())
                    return NotFound(new { message = $"Không có bác sĩ nào trong phòng {maPhong} trong {caHienTai.Tenca} hôm nay!" });

                return Ok(danhSachBacSi);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi lấy danh sách bác sĩ: {ex.Message}" });
            }
        }




    }
}
