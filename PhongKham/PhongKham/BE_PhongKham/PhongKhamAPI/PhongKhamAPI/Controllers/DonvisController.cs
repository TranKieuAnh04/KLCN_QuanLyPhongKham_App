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
    public class DonvisController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public DonvisController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // GET: api/Donvis
        [HttpGet]
        public async Task<IActionResult> GetTatCaDonVi()
        {
            try
            {
                var donvis = await _context.Donvis
                    .Select(d => new
                    {
                        d.Madonvi,
                        d.Tendonvi
                    })
                    .ToListAsync();

                if (donvis == null || donvis.Count == 0)
                    return NotFound(new { message = "Không có đơn vị nào trong cơ sở dữ liệu." });

                return Ok(donvis);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }

        private bool DonviExists(string id)
        {
            return _context.Donvis.Any(e => e.Madonvi == id);
        }
    }
}
