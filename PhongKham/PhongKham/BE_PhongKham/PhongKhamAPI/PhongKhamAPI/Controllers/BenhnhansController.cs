using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    public class BenhnhansController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public BenhnhansController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // GET: api/Benhnhans/maBN/{maBN}
        [HttpGet("maBN/{maBN}")]
        public async Task<IActionResult> GetBenhNhanTheoMa(string maBN)
        {
            var bn = await _context.Benhnhans
                .Where(b => b.Mabn == maBN)
                .Select(b => new
                {
                    b.Mabn,
                    b.Tenbn,
                    b.Ngaysinh,
                    b.Cccd,
                    b.Gioitinh,
                    b.Diachi,
                    b.Sdt,
                    b.Email,
                    b.Thebhyt
                })
                .FirstOrDefaultAsync();

            if (bn == null)
                return NotFound(new { message = "Không tìm thấy bệnh nhân." });

            return Ok(bn);
        }

        [HttpPut("capnhat")]
        public async Task<IActionResult> CapNhatThongTin([FromBody] BenhNhanDto dto)
        {
            try
            {
                Console.WriteLine($"[DEBUG] Cập nhật bệnh nhân - MaBN: '{dto?.MaBN}'");

                if (dto == null)
                    return BadRequest(new { message = "Dữ liệu gửi lên không hợp lệ." });

                if (string.IsNullOrWhiteSpace(dto.MaBN))
                    return BadRequest(new { message = "Mã bệnh nhân không hợp lệ." });

                // ✅ So sánh không phân biệt hoa/thường và bỏ khoảng trắng
                string maBN = dto.MaBN.Trim().ToLower();

                var benhNhan = await _context.Benhnhans
                    .FirstOrDefaultAsync(b => b.Mabn.Trim().ToLower() == maBN);

                if (benhNhan == null)
                    return NotFound(new { message = $"Không tìm thấy bệnh nhân có mã {dto.MaBN} trong cơ sở dữ liệu." });

                // ✅ Kiểm tra tên bệnh nhân
                if (string.IsNullOrWhiteSpace(dto.TenBN))
                    return BadRequest(new { message = "Tên bệnh nhân không được để trống." });

                if (!Regex.IsMatch(dto.TenBN, @"^[a-zA-ZÀ-ỹ\s]+$"))
                    return BadRequest(new { message = "Tên bệnh nhân không được chứa ký tự đặc biệt hoặc số." });

                // ✅ Kiểm tra định dạng email
                if (!string.IsNullOrEmpty(dto.Email) &&
                    !Regex.IsMatch(dto.Email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
                    return BadRequest(new { message = "Email không đúng định dạng." });

                // ✅ Kiểm tra số điện thoại
                if (!string.IsNullOrEmpty(dto.SDT) &&
                    !Regex.IsMatch(dto.SDT, @"^(0[0-9]{9,10})$"))
                    return BadRequest(new { message = "Số điện thoại không hợp lệ." });

                // ✅ Cập nhật thông tin
                benhNhan.Tenbn = dto.TenBN?.Trim();
                benhNhan.Gioitinh = dto.GioiTinh?.Trim();
                benhNhan.Cccd = dto.CCCD?.Trim();
                benhNhan.Diachi = dto.DiaChi?.Trim();
                benhNhan.Sdt = dto.SDT?.Trim();
                benhNhan.Email = dto.Email?.Trim();
                benhNhan.Thebhyt = dto.TheBHYT?.Trim();

                if (dto.NgaySinh.HasValue)
                    benhNhan.Ngaysinh = DateOnly.FromDateTime(dto.NgaySinh.Value);
                else
                    benhNhan.Ngaysinh = null;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Cập nhật thông tin bệnh nhân thành công.", benhNhan });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CapNhatThongTin: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }

        // ✅ API tạo mã bệnh nhân mới tự động
        // GET: api/Benhnhans/taoma
        [HttpGet("taoma")]
        public async Task<IActionResult> TaoMaBenhNhanMoi()
        {
            try
            {
                // Lấy danh sách mã hiện có
                var danhSachMa = await _context.Benhnhans
                    .Select(b => b.Mabn)
                    .ToListAsync();

                int soLonNhat = 0;

                foreach (var ma in danhSachMa)
                {
                    if (!string.IsNullOrWhiteSpace(ma) && ma.StartsWith("BN", StringComparison.OrdinalIgnoreCase))
                    {
                        string soPhan = ma.Substring(2);
                        if (int.TryParse(soPhan, out int so))
                        {
                            if (so > soLonNhat)
                                soLonNhat = so;
                        }
                    }
                }

                // Sinh mã kế tiếp
                string maMoi = $"BN{(soLonNhat + 1).ToString("D3")}";

                return Ok(new { maMoi });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi tạo mã tự động: " + ex.Message });
            }
        }

        // 🔹 POST: api/Benhnhans/themmoi
        [HttpPost("themmoi")]
        public async Task<IActionResult> ThemMoiBenhNhan([FromBody] BenhNhanDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.MaBN))
                return BadRequest(new { success = false, message = "Thiếu mã bệnh nhân!" });

            // ✅ Kiểm tra trùng mã (không phân biệt hoa/thường)
            var existing = await _context.Benhnhans
                .FirstOrDefaultAsync(b => b.Mabn.ToLower() == dto.MaBN.ToLower());

            if (existing != null)
                return Ok(new { success = false, message = "Mã bệnh nhân đã tồn tại!" });

            // ✅ Thêm mới bệnh nhân
            var bn = new Benhnhan
            {
                Mabn = dto.MaBN?.Trim(),
                Tenbn = dto.TenBN?.Trim(),
                Gioitinh = dto.GioiTinh?.Trim(),
                Cccd = dto.CCCD?.Trim(),
                Diachi = dto.DiaChi?.Trim(),
                Sdt = dto.SDT?.Trim(),
                Email = dto.Email?.Trim(),
                Thebhyt = dto.TheBHYT?.Trim(),
                Ngaysinh = dto.NgaySinh.HasValue
                    ? DateOnly.FromDateTime(dto.NgaySinh.Value)
                    : null
            };

            _context.Benhnhans.Add(bn);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Thêm bệnh nhân mới thành công!", maBN = bn.Mabn });
        }
        // 🔍 GET: api/Benhnhans/timkiem?keyword=xxxxxxxx
        //[HttpGet("timkiem")]
        //public async Task<IActionResult> TimKiemBenhNhan([FromQuery] string keyword)
        //{
        //    if (string.IsNullOrWhiteSpace(keyword))
        //        return BadRequest(new { message = "Vui lòng nhập thông tin cần tìm (CCCD, BHYT, SĐT hoặc Email)." });

        //    keyword = keyword.Trim().ToLower();

        //    var benhNhan = await _context.Benhnhans
        //        .Where(b =>
        //            (!string.IsNullOrEmpty(b.Cccd) && b.Cccd.ToLower() == keyword) ||
        //            (!string.IsNullOrEmpty(b.Thebhyt) && b.Thebhyt.ToLower() == keyword) ||
        //            (!string.IsNullOrEmpty(b.Sdt) && b.Sdt.ToLower() == keyword) ||
        //            (!string.IsNullOrEmpty(b.Email) && b.Email.ToLower() == keyword)
        //        )
        //        .Select(b => new
        //        {
        //            b.Mabn,
        //            b.Tenbn,
        //            b.Ngaysinh,
        //            b.Gioitinh,
        //            b.Cccd,
        //            b.Diachi,
        //            b.Sdt,
        //            b.Email,
        //            b.Thebhyt
        //        })
        //        .FirstOrDefaultAsync();

        //    if (benhNhan == null)
        //        return NotFound(new { message = "Không tìm thấy bệnh nhân phù hợp." });

        //    return Ok(benhNhan);
        //}

        // 🔍 GET: api/Benhnhans/timkiem?keyword=xxxxxxxx
        [HttpGet("timkiem")]
        public async Task<IActionResult> TimKiemBenhNhan([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập thông tin cần tìm (Mã BN, Tên BN, CCCD, BHYT, SĐT hoặc Email)." });

            keyword = keyword.Trim().ToLower();

            var benhNhans = await _context.Benhnhans
                .Where(b =>
                    (!string.IsNullOrEmpty(b.Mabn) && b.Mabn.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(b.Tenbn) && b.Tenbn.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(b.Cccd) && b.Cccd.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(b.Thebhyt) && b.Thebhyt.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(b.Sdt) && b.Sdt.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(b.Email) && b.Email.ToLower().Contains(keyword))
                )
                .Select(b => new
                {
                    b.Mabn,
                    b.Tenbn,
                    b.Ngaysinh,
                    b.Gioitinh,
                    b.Cccd,
                    b.Diachi,
                    b.Sdt,
                    b.Email,
                    b.Thebhyt
                })
                .ToListAsync();

            if (benhNhans == null || benhNhans.Count == 0)
                return NotFound(new { message = "Không tìm thấy bệnh nhân phù hợp." });

            return Ok(benhNhans);
        }


        // ✅ GET: api/Benhnhans/all
        [HttpGet("all")]
        public async Task<IActionResult> GetTatCaBenhNhan()
        {
            try
            {
                var danhSachBenhNhan = await _context.Benhnhans
                    .Select(b => new
                    {
                        maBN = b.Mabn,
                        tenBN = b.Tenbn,
                        ngaySinh = b.Ngaysinh,
                        gioiTinh = b.Gioitinh,
                        cccd = b.Cccd,
                        diaChi = b.Diachi,
                        sdt = b.Sdt,
                        email = b.Email,
                        bhyt = b.Thebhyt
                    })
                    .ToListAsync();

                if (danhSachBenhNhan == null || danhSachBenhNhan.Count == 0)
                {
                    return NotFound(new { message = "Không có bệnh nhân nào trong cơ sở dữ liệu." });
                }

                return Ok(danhSachBenhNhan);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetTatCaBenhNhan: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách bệnh nhân: " + ex.Message });
            }
        }
        // GET: api/Benhnhans/thongtin/{maBN}
        [HttpGet("thongtin/{maBN}")]
        public async Task<IActionResult> GetThongTinBenhNhan(string maBN)
        {
            if (string.IsNullOrWhiteSpace(maBN))
                return BadRequest(new { message = "Mã bệnh nhân không hợp lệ." });

            var bn = await _context.Benhnhans
                .Where(b => b.Mabn == maBN)
                .Select(b => new
                {
                    b.Mabn,
                    b.Tenbn,
                    b.Gioitinh,
                    b.Diachi,
                    b.Cccd,
                    b.Sdt,
                    b.Thebhyt
                })
                .FirstOrDefaultAsync();

            if (bn == null)
                return NotFound(new { message = "Không tìm thấy bệnh nhân." });

            return Ok(bn);
        }

        private bool BenhnhanExists(string id)
        {
            return _context.Benhnhans.Any(e => e.Mabn == id);
        }





        // ✅ GET: api/Benhnhans/trangthai?status=...
        [HttpGet("trangthai")]
        public async Task<IActionResult> GetBenhNhanTheoTrangThai([FromQuery] string status)
        {
            try
            {
                if (status == "Tất cả bệnh nhân")
                {
                    var danhSach = await _context.Benhnhans
                        .Select(b => new
                        {
                            maPTN = (string)null,   // Không có trong trường hợp này
                            maBN = b.Mabn,
                            tenBN = b.Tenbn,
                            ngaySinh = b.Ngaysinh,
                            gioiTinh = b.Gioitinh,
                            cccd = b.Cccd,
                            diaChi = b.Diachi,
                            sdt = b.Sdt,
                            email = b.Email,
                            bhyt = b.Thebhyt
                        })
                        .ToListAsync();

                    return Ok(danhSach);
                }

                // ✅ Lọc theo trạng thái và trả MAPTN
                var result = await _context.ChitietLichkhams
                    .Where(ct => ct.Trangthai == status)
                    .Include(ct => ct.MabnNavigation)
                    .Select(ct => new
                    {
                        maPTN = ct.Maptn,
                        maBN = ct.MabnNavigation.Mabn,
                        tenBN = ct.MabnNavigation.Tenbn,
                        ngaySinh = ct.MabnNavigation.Ngaysinh,
                        gioiTinh = ct.MabnNavigation.Gioitinh,
                        cccd = ct.MabnNavigation.Cccd,
                        diaChi = ct.MabnNavigation.Diachi,
                        sdt = ct.MabnNavigation.Sdt,
                        email = ct.MabnNavigation.Email,
                        bhyt = ct.MabnNavigation.Thebhyt
                    })
                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lọc bệnh nhân: " + ex.Message });
            }
        }
        [HttpGet("DanhSachKhamTheoNgay")]
        public async Task<IActionResult> GetDanhSachKhamTheoNgay([FromQuery] DateTime ngay)
        {
            var danhSach = await _context.Phieukhambenhs
                .Include(pk => pk.MabnNavigation) // Load thông tin bệnh nhân
                .Where(pk => pk.Ngaykham >= ngay.Date && pk.Ngaykham < ngay.Date.AddDays(1))
                .Select(pk => new
                {
                    pk.Mapk,
                    pk.Ngaykham,
                    pk.Chandoan,
                    pk.Ketluan,
                    MaBN = pk.MabnNavigation.Mabn,
                    TenBN = pk.MabnNavigation.Tenbn,
                    NgaySinh = pk.MabnNavigation.Ngaysinh,
                    GioiTinh = pk.MabnNavigation.Gioitinh,
                    SDT = pk.MabnNavigation.Sdt,
                    cccd = pk.MabnNavigation.Cccd,
                    diaChi = pk.MabnNavigation.Diachi,
                    email = pk.MabnNavigation.Email,
                    bhyt = pk.MabnNavigation.Thebhyt
                })
                .ToListAsync();

            return Ok(danhSach);
        }

        [HttpGet("TimKiem_QL")]
        public async Task<IActionResult> TimKiemBenhNhan_QL([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(new List<object>()); // Trả về rỗng nếu không nhập

            keyword = keyword.Trim();

            var ds = await _context.Benhnhans
                .Where(x =>
                       x.Mabn.Contains(keyword) ||
                       x.Tenbn.Contains(keyword) ||
                       x.Cccd.Contains(keyword))
                .Select(x => new
                {
                    x.Mabn,
                    x.Tenbn,
                    x.Ngaysinh,
                    x.Gioitinh,
                    x.Cccd,
                    x.Diachi,
                    x.Sdt,
                    x.Email,
                    x.Thebhyt
                })
                .ToListAsync();

            return Ok(ds);
        }
        [HttpGet("LocTheoNgayVaTrangThai")]
        public async Task<IActionResult> LocTheoNgayVaTrangThai(DateTime ngay, string trangThai)
        {
            try
            {
                var result = await (from ct in _context.ChitietLichkhams
                                    join pk in _context.Phieukhambenhs
                                        on ct.Mabn equals pk.Mabn
                                    where (trangThai == "Tất cả bệnh nhân" || ct.Trangthai == trangThai)
                                       && pk.Ngaykham.Value.Date == ngay.Date
                                    select new
                                    {
                                        MaPTN = ct.Maptn,
                                        MaBN = ct.MabnNavigation.Mabn,
                                        TenBN = ct.MabnNavigation.Tenbn,
                                        NgaySinh = ct.MabnNavigation.Ngaysinh,
                                        GioiTinh = ct.MabnNavigation.Gioitinh,
                                        CCCD = ct.MabnNavigation.Cccd,
                                        DiaChi = ct.MabnNavigation.Diachi,
                                        SDT = ct.MabnNavigation.Sdt,
                                        Email = ct.MabnNavigation.Email,
                                        BHYT = ct.MabnNavigation.Thebhyt
                                    })
                                    .GroupBy(x => x.MaBN)      // nhóm theo mã bệnh nhân
                                    .Select(g => g.First())    // lấy 1 bản ghi mỗi bệnh nhân
                                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi lọc kết hợp: " + ex.Message });
            }
        }

    }
}
