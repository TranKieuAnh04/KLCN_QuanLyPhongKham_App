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
    public class PhongkhamsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public PhongkhamsController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTatCaPhongKham()
        {
            try
            {
                var phongkhams = await _context.Phongkhams
                    .Select(p => new
                    {
                        p.Maphong,
                        p.Tenphong
                    })
                    .ToListAsync();

                if (phongkhams == null || phongkhams.Count == 0)
                    return NotFound(new { message = "Không có phòng khám nào trong cơ sở dữ liệu." });

                return Ok(phongkhams);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }
        [HttpGet("tatca-donvi-phong")]
        public async Task<IActionResult> GetTatCaDonviPhong()
        {
            try
            {
                var donviPhong = await _context.DonviPhongs
                    .Include(dp => dp.MadonviNavigation)   // tham chiếu tới DONVI
                    .Include(dp => dp.MaphongNavigation)   // tham chiếu tới PHONGKHAM
                    .GroupBy(dp => new { dp.Madonvi, dp.MadonviNavigation.Tendonvi })
                    .Select(g => new
                    {
                        MaDonVi = g.Key.Madonvi,
                        TenDonVi = g.Key.Tendonvi,
                        PhongKham = g.Select(x => new
                        {
                            x.Maphong,
                            TenPhong = x.MaphongNavigation.Tenphong
                        }).ToList()
                    })
                    .ToListAsync();

                if (donviPhong == null || donviPhong.Count == 0)
                    return NotFound(new { message = "Không có dữ liệu DONVI_PHONG nào." });

                return Ok(donviPhong);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }


        private bool PhongkhamExists(string id)
        {
            return _context.Phongkhams.Any(e => e.Maphong == id);
        }

        // GET: api/Phongkhams/theo-donvi/DVI001
        // 🔹 Lấy tất cả phòng thuộc 1 đơn vị
        // 🔹 API: Lấy tất cả phòng theo mã đơn vị
        [HttpGet("theo-donvi/{maDonVi}")]
        public async Task<IActionResult> GetPhongTheoDonVi(string maDonVi)
        {
            try
            {
                // Query từ entity Phongkham
                var dsPhong = await _context.Phongkhams
                    .Where(p => p.DonviPhongs.Any(dp => dp.Madonvi == maDonVi))
                    .Select(p => new PhongTheoDonViDto
                    {
                        Maphong = p.Maphong,
                        Tenphong = p.Tenphong
                    })
                    .ToListAsync();

                if (dsPhong == null || dsPhong.Count == 0)
                    return NotFound(new { message = "Không có phòng nào thuộc đơn vị này." });

                return Ok(dsPhong);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }

        // GET: api/Phongkhams
        //[HttpGet]
        //public async Task<IActionResult> GetTatCaPhong()
        //{
        //    try
        //    {
        //        var phongkhams = await _context.Phongkhams
        //            .Select(p => new
        //            {
        //                p.Maphong,
        //                p.Tenphong
        //            })
        //            .ToListAsync();

        //        if (phongkhams == null || phongkhams.Count == 0)
        //            return NotFound(new { message = "Không có phòng nào trong cơ sở dữ liệu." });

        //        return Ok(phongkhams);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
        //    }
        //}

    }
}
