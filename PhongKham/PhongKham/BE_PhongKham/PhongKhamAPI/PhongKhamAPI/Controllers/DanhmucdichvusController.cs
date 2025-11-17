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
    public class DanhmucdichvusController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;


        public DanhmucdichvusController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // GET: api/Danhmucdichvus
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Danhmucdichvu>>> GetDanhmucdichvus()
        {
            return await _context.Danhmucdichvus.ToListAsync();
        }

        // GET: api/Danhmucdichvus/CT_DichVu/DVU001
        [HttpGet("CT_DichVu/{maDV}")]
        public async Task<ActionResult<IEnumerable<ChiTietDichVuDto>>> GetChiTietDichVuTheoMaDV(string maDV)
        {
            var result = await (from ct in _context.CtDichvus
                                join dv in _context.Danhmucdichvus on ct.Madv equals dv.Madv
                                where ct.Madv == maDV
                                select new ChiTietDichVuDto
                                {
                                    Mactdv = ct.Mactdv,
                                    Tendv = dv.Tendv,
                                    Ten_CTDV = ct.TenCtdv,
                                    Maphong = ct.Maphong
                                }).ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound("Không tìm thấy chi tiết dịch vụ cho mã: " + maDV);

            return Ok(result);
        }


        // GET: api/Danhmucdichvus/ChiTiet?tenCTDV=...
        [HttpGet("ChiTiet")]
        public async Task<ActionResult<DanhMucDichVuChiTietDto>> GetChiTietDV([FromQuery] string tenCTDV)
        {
            if (string.IsNullOrEmpty(tenCTDV))
                return BadRequest("Tên chi tiết dịch vụ không hợp lệ");

            var ctDV = await _context.CtDichvus
                .Include(c => c.MadvNavigation)
                .Include(c => c.MaphongNavigation)
                .Where(c => c.TenCtdv == tenCTDV)
                .Select(c => new DanhMucDichVuChiTietDto
                {
                    MADV = c.Madv,
                    MACTDV = c.Mactdv,
                    TEN_CTDV = c.TenCtdv,
                    TENPHONG = c.MaphongNavigation.Tenphong
                })
                .FirstOrDefaultAsync();

            if (ctDV == null)
                return NotFound("Chi tiết dịch vụ không tồn tại");

            return ctDV;
        }


        // GET: api/Danhmucdichvus/ChiTiet/{madv}
        [HttpGet("ChiTiet/{madv}")]
        public async Task<ActionResult<DanhMucDichVuDto>> GetChiTietDichVu(string madv)
        {
            var dv = await _context.Danhmucdichvus.FirstOrDefaultAsync(x => x.Madv == madv);
            if (dv == null)
                return NotFound(new { message = "Không tìm thấy dịch vụ" });

            var giaMoiNhat = await _context.DongiaDichvus
                .Where(g => g.Madv == madv)
                .OrderByDescending(g => g.Ngcapnhat)
                .FirstOrDefaultAsync();

            return new DanhMucDichVuDto
            {
                Madv = dv.Madv,
                Tendv = dv.Tendv,
                NgayCapNhat = giaMoiNhat?.Ngcapnhat.ToString("yyyy-MM-dd") ?? "",
                DonGia = giaMoiNhat?.Dongiadv ?? 0
            };
        }
        [HttpPut("CapNhatGia")]
        public async Task<IActionResult> CapNhatGiaDichVu([FromBody] DanhMucDichVuDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.Madv))
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });

            // Lấy bản ghi giá hiện tại của dịch vụ theo Madv
            var dongiaHienTai = await _context.DongiaDichvus
                .Where(d => d.Madv == model.Madv)
                .OrderByDescending(d => d.Ngcapnhat)
                .FirstOrDefaultAsync();

            if (dongiaHienTai == null)
            {
                // Nếu chưa có bản ghi giá nào, tạo mới luôn
                var dongiaMoi = new DongiaDichvu
                {
                    Madv = model.Madv,
                    Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                    Dongiadv = model.DonGia
                };
                _context.DongiaDichvus.Add(dongiaMoi);
            }
            else
            {
                // Chỉ cập nhật nếu giá khác
                if (dongiaHienTai.Dongiadv != model.DonGia)
                {
                    // Xóa bản ghi cũ
                    _context.DongiaDichvus.Remove(dongiaHienTai);

                    // Thêm bản ghi mới với ngày cập nhật hiện tại
                    var dongiaMoi = new DongiaDichvu
                    {
                        Madv = model.Madv,
                        Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                        Dongiadv = model.DonGia
                    };
                    _context.DongiaDichvus.Add(dongiaMoi);
                }
            }

            // Cập nhật tên dịch vụ nếu thay đổi
            var dv = await _context.Danhmucdichvus.FirstOrDefaultAsync(x => x.Madv == model.Madv);
            if (dv != null)
                dv.Tendv = model.Tendv;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật giá dịch vụ thành công!" });
        }


        [HttpGet("TimKiem")]
        public async Task<IActionResult> TimDichVuTheoTen([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Từ khóa tìm kiếm không hợp lệ!" });

            var result = await (
                from dv in _context.Danhmucdichvus
                join dg in _context.DongiaDichvus
                    on dv.Madv equals dg.Madv into dgGroup
                from dgMoiNhat in dgGroup
                    .OrderByDescending(g => g.Ngcapnhat)
                    .Take(1)
                    .DefaultIfEmpty()
                where dv.Tendv.Contains(keyword)
                select new DanhMucDichVuDto
                {
                    Madv = dv.Madv,
                    Tendv = dv.Tendv,
                    NgayCapNhat = dgMoiNhat != null
                                    ? dgMoiNhat.Ngcapnhat.ToString("yyyy-MM-dd")
                                    : null,
                    DonGia = dgMoiNhat != null
                                    ? (dgMoiNhat.Dongiadv ?? 0)
                                    : 0
                }
            ).ToListAsync();

            if (result.Count == 0)
                return NotFound(new { message = "Không tìm thấy dịch vụ nào phù hợp!" });

            return Ok(result);
        }


        // GET: api/Danhmucdichvus/GiaMoiNhat
        [HttpGet("GiaMoiNhat")]
        public async Task<ActionResult<IEnumerable<DanhMucDichVuDto>>> GetDanhmucdichvu_DGs()
        {
            var result = await (
                from dv in _context.Danhmucdichvus
                join dg in _context.DongiaDichvus
                    on dv.Madv equals dg.Madv into dgGroup
                from dgMoiNhat in dgGroup
                    .OrderByDescending(g => g.Ngcapnhat)
                    .Take(1)
                    .DefaultIfEmpty()
                select new DanhMucDichVuDto
                {
                    Madv = dv.Madv,
                    Tendv = dv.Tendv,
                    NgayCapNhat = dgMoiNhat != null
                                    ? dgMoiNhat.Ngcapnhat.ToString("yyyy-MM-dd")
                                    : null,
                    DonGia = dgMoiNhat != null
                                ? (dgMoiNhat.Dongiadv ?? 0)
                                : 0
                }
            ).ToListAsync();

            return Ok(result);
        }

      
    }





}

