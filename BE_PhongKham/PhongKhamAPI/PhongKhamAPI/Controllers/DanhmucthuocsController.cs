using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Models;

namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhmucthuocsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;
        public DanhmucthuocsController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }


        //// GET: api/Danhmucthuocs
        //[HttpGet]
        //public async Task<IActionResult> GetDanhMucThuoc()
        //{
        //    var ds = await _context.Danhmucthuocs
        //                .Select(d => new
        //                {
        //                    MATHUOC = d.Mathuoc,
        //                    TENTHUOC = d.Tenthuoc,
        //                    HSD = d.Hsd,
        //                    SLUONG = d.Soluongton,
        //                    DVT = d.Donvitinh,

        //                })
        //                .ToListAsync();

        //    return Ok(ds);
        //}

        [HttpGet]
        public async Task<IActionResult> GetDanhMucThuoc_DG()
        {
            var ds = await _context.Danhmucthuocs
                .Select(d => new
                {
                    d.Mathuoc,
                    d.Tenthuoc,
                    d.Hsd,
                    d.Soluongton,
                    d.Donvitinh,
                    // Lấy giá mới nhất
                    Dongia = _context.DongiaThuocs
                                .Where(p => p.Mathuoc == d.Mathuoc)
                                .OrderByDescending(p => p.Ngcapnhat)
                                .Select(p => p.Dongiathuoc)
                                .FirstOrDefault(),
                    NgayCapNhat = _context.DongiaThuocs
                                .Where(p => p.Mathuoc == d.Mathuoc)
                                .OrderByDescending(p => p.Ngcapnhat)
                                .Select(p => p.Ngcapnhat)
                                .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(ds);
        }


        [HttpGet("TaoMaThuocMoi")]
        public async Task<ActionResult<string>> TaoMaMoi()
        {
            try
            {
                var lastID = await _context.Danhmucthuocs
                    .OrderByDescending(t => t.Mathuoc)
                    .Select(t => t.Mathuoc)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(lastID))
                    return Ok("T001");

                int number = int.Parse(lastID.Substring(2)) + 1;
                string newID = "T" + number.ToString("000");
                return Ok(newID);
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi khi tạo mã thuốc mới: {ex.Message}");
            }
        }



    }
}
