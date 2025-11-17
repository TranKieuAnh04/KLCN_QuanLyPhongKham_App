using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Models;
using PhongKhamAPI.Dtos;
namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoadonsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;
        private readonly IConfiguration _configuration;

        public HoadonsController(DA_QL_PHONGKHAM_FULLContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet("DanhSachHoaDon")]
        public async Task<ActionResult<IEnumerable<object>>> GetDanhSachHoaDon()
        {
            // 1️⃣ Lấy PHIẾU TIẾP NHẬN
            var phieuTiepNhan = await (from ptn in _context.ChitietLichkhams
                                       join bn in _context.Benhnhans on ptn.Mabn equals bn.Mabn
                                       where ptn.Trangthai == "Chưa thanh toán" || ptn.Trangthai == "Đã thanh toán"
                                       select new
                                       {
                                           LoaiPhieu = "Phiếu tiếp nhận",
                                           MaPhieu = ptn.Maptn,
                                           //ptn.Mapk, // Có thể null
                                           bn.Mabn,
                                           bn.Tenbn,
                                           TongTien = ptn.Thanhtientn,
                                           TrangThai = ptn.Trangthai
                                       }).ToListAsync();

            // 2️⃣ Lấy PHIẾU CHỈ ĐỊNH
            var phieuChiDinh = await (from pcd in _context.Phieuchidinhs
                                      join pkb in _context.Phieukhambenhs on pcd.Mapk equals pkb.Mapk
                                      join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                                      where pcd.Trangthai == "Chưa thanh toán" || pcd.Trangthai == "Đã thanh toán"
                                      select new
                                      {
                                          LoaiPhieu = "Phiếu chỉ định",
                                          MaPhieu = pcd.Mapcd,
                                          pcd.Mapk,
                                          bn.Mabn,
                                          bn.Tenbn,
                                          TongTien = pcd.Thanhtiencd,
                                          TrangThai = pcd.Trangthai
                                      }).ToListAsync();

            // 3️⃣ Lấy TOA THUỐC
            var toaThuoc = await (from tt in _context.Toathuocs
                                  join pkb in _context.Phieukhambenhs on tt.Mapk equals pkb.Mapk
                                  join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                                  where tt.Trangthai == "Chưa thanh toán" || tt.Trangthai == "Đã thanh toán"
                                  select new
                                  {
                                      LoaiPhieu = "Toa thuốc",
                                      MaPhieu = tt.Matt,
                                      tt.Mapk,
                                      bn.Mabn,
                                      bn.Tenbn,
                                      TongTien = tt.Thanhtientt,
                                      TrangThai = tt.Trangthai
                                  }).ToListAsync();

            // 4️⃣ Gộp tất cả lại theo thứ tự yêu cầu
            var danhSachTongHop = new List<object>();
            danhSachTongHop.AddRange(phieuTiepNhan);
            danhSachTongHop.AddRange(phieuChiDinh);
            danhSachTongHop.AddRange(toaThuoc);

            if (danhSachTongHop == null || danhSachTongHop.Count == 0)
            {
                return NotFound(new { message = "Không có dữ liệu phiếu nào cần hiển thị." });
            }

            // Trả về danh sách gộp
            return Ok(danhSachTongHop);
        }
        [HttpGet("TimKiem")]
        public async Task<ActionResult<IEnumerable<object>>> TimKiemHoaDon(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });

            keyword = keyword.Trim();

            // 🔹 Tìm theo PHIẾU TIẾP NHẬN
            var phieuTiepNhan = await (
                from ptn in _context.ChitietLichkhams
                join bn in _context.Benhnhans on ptn.Mabn equals bn.Mabn
                where ptn.Maptn.Contains(keyword)
                      || bn.Mabn.Contains(keyword)
                      || bn.Cccd.Contains(keyword)
                select new
                {
                    loaiPhieu = "Phiếu tiếp nhận",
                    maPhieu = ptn.Maptn,
                    mapk = (string)null, // phiếu tiếp nhận chưa có MAPK
                    mabn = bn.Mabn,
                    tenbn = bn.Tenbn,
                    tongTien = ptn.Thanhtientn,
                    trangThai = ptn.Trangthai
                }
            ).ToListAsync();

            // 🔹 Tìm theo PHIẾU CHỈ ĐỊNH
            var phieuChiDinh = await (
                from pcd in _context.Phieuchidinhs
                join pkb in _context.Phieukhambenhs on pcd.Mapk equals pkb.Mapk
                join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                where pcd.Mapcd.Contains(keyword)
                      || bn.Mabn.Contains(keyword)
                      || bn.Cccd.Contains(keyword)
                select new
                {
                    loaiPhieu = "Phiếu chỉ định",
                    maPhieu = pcd.Mapcd,
                    mapk = pkb.Mapk,
                    mabn = bn.Mabn,
                    tenbn = bn.Tenbn,
                    tongTien = pcd.Thanhtiencd,
                    trangThai = pcd.Trangthai
                }
            ).ToListAsync();

            // 🔹 Tìm theo TOA THUỐC
            var toaThuoc = await (
                from tt in _context.Toathuocs
                join pkb in _context.Phieukhambenhs on tt.Mapk equals pkb.Mapk
                join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                where tt.Matt.Contains(keyword)
                      || bn.Mabn.Contains(keyword)
                      || bn.Cccd.Contains(keyword)
                select new
                {
                    loaiPhieu = "Toa thuốc",
                    maPhieu = tt.Matt,
                    mapk = pkb.Mapk,
                    mabn = bn.Mabn,
                    tenbn = bn.Tenbn,
                    tongTien = tt.Thanhtientt,
                    trangThai = tt.Trangthai
                }
            ).ToListAsync();

            // 🔹 Gộp kết quả
            var ketQua = new List<object>();
            ketQua.AddRange(phieuTiepNhan);
            ketQua.AddRange(phieuChiDinh);
            ketQua.AddRange(toaThuoc);

            if (ketQua == null || ketQua.Count == 0)
                return NotFound(new { message = "Không tìm thấy kết quả phù hợp." });

            return Ok(ketQua);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateHoaDon([FromBody] HoaDonCreateDto dto)
        {
            if (dto == null)
                return BadRequest("Dữ liệu không hợp lệ.");

            // 🔹 Sinh mã HD tự động (HD001, HD002,...)
            string newMaHD;
            var last = await _context.Hoadons
                .OrderByDescending(h => h.Mahd)
                .Select(h => h.Mahd)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(last))
                newMaHD = "HD001";
            else
            {
                int num = int.Parse(last.Substring(2)) + 1;
                newMaHD = "HD" + num.ToString("D3");
            }

            decimal thanhTien = 0;
            string? mapk = null;

            // 🔹 Kiểm tra phiếu chỉ định / toa thuốc / phiếu tiếp nhận
            if (!string.IsNullOrEmpty(dto.MaPCD))
            {
                var pcd = await _context.Phieuchidinhs.FirstOrDefaultAsync(p => p.Mapcd == dto.MaPCD);
                if (pcd == null)
                    return NotFound("Không tìm thấy phiếu chỉ định.");

                thanhTien = pcd.Thanhtiencd ?? 0;
                pcd.Trangthai = "Đã thanh toán";
                mapk = pcd.Mapk;
            }
            else if (!string.IsNullOrEmpty(dto.MaTT))
            {
                var tt = await _context.Toathuocs.FirstOrDefaultAsync(t => t.Matt == dto.MaTT);
                if (tt == null)
                    return NotFound("Không tìm thấy toa thuốc.");

                thanhTien = tt.Thanhtientt ?? 0;
                tt.Trangthai = "Đã thanh toán";
                mapk = tt.Mapk;
            }
            else if (!string.IsNullOrEmpty(dto.MaPTN))
            {
                var ptn = await _context.ChitietLichkhams.FirstOrDefaultAsync(t => t.Maptn == dto.MaPTN);
                if (ptn == null)
                    return NotFound("Không tìm thấy phiếu tiếp nhận.");

                thanhTien = ptn.Thanhtientn ?? 0;
                ptn.Trangthai = "Đã thanh toán";
                mapk = null; // phiếu tiếp nhận thì không có MAPK
            }
            else
            {
                return BadRequest("Phải có ít nhất một mã phiếu (MAPCD / MATT / MAPTN).");
            }

            // 🔹 Thêm hóa đơn mới vào bảng HOADON (chỉ insert thủ công qua SQL)
            string sql = @"
                INSERT INTO HOADON (MAHD, MABN, MANV, MATT, MAPCD, MAPTN, THANHTIENHD)
                VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6)
            ";

            await _context.Database.ExecuteSqlRawAsync(sql,
                newMaHD, dto.MaBN, dto.MaNV, dto.MaTT, dto.MaPCD, dto.MaPTN, thanhTien);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tạo hóa đơn thành công!",
                mahd = newMaHD,
                thanhtien = thanhTien
            });
        }

    }
}
