using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Models;
using System.Diagnostics; // thêm namespace này
using PhongKhamAPI.Dtos;
namespace PhongKhamAPI.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class PhieuchidinhsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public PhieuchidinhsController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // ============================
        // API: Lấy phiếu chỉ định chưa thanh toán
        // ============================
        [HttpGet("ChuaThanhToan")]
        public async Task<ActionResult<IEnumerable<object>>> GetPhieuChiDinhChuaThanhToan()
        {
            var result = await (from pcd in _context.Phieuchidinhs
                                join pkb in _context.Phieukhambenhs on pcd.Mapk equals pkb.Mapk
                                join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                                where pcd.Trangthai == "Chưa thanh toán"
                                select new
                                {
                                    MAPCD = pcd.Mapcd,
                                    MABN = bn.Mabn,
                                    TENBN = bn.Tenbn
                                }).ToListAsync();

            if (result == null || result.Count == 0)
            {
                return NotFound(new { message = "Không có phiếu chỉ định nào chưa thanh toán." });
            }

            return Ok(result);
        }

        [HttpGet("TimKiemChuaThanhToan")]
        public async Task<ActionResult<object>> TimKiemChuaThanhToan([FromQuery] string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });

            keyword = keyword.Trim().ToLower();

            // ===== TÌM KIẾM PHIẾU CHỈ ĐỊNH =====
            var pcdQuery = from pcd in _context.Phieuchidinhs
                           join pkb in _context.Phieukhambenhs on pcd.Mapk equals pkb.Mapk
                           join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                           where pcd.Trangthai == "Chưa thanh toán"
                           select new
                           {
                               MAPCD = pcd.Mapcd,
                               MABN = bn.Mabn,
                               TENBN = bn.Tenbn
                           };

            var phieuChiDinh = await pcdQuery
                .Where(x => x.MAPCD.ToLower().Contains(keyword)
                         || x.MABN.ToLower().Contains(keyword))
                .ToListAsync();

            // ===== TÌM KIẾM TOA THUỐC =====
            var ttQuery = from tt in _context.Toathuocs
                          join pkb in _context.Phieukhambenhs on tt.Mapk equals pkb.Mapk
                          join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                          where tt.Trangthai == "Chưa thanh toán"
                          select new
                          {
                              MATOATHUOC = tt.Matt,
                              MABN = bn.Mabn,
                              TENBN = bn.Tenbn
                          };

            var toaThuoc = await ttQuery
                .Where(x => x.MATOATHUOC.ToLower().Contains(keyword)
                         || x.MABN.ToLower().Contains(keyword))
                .ToListAsync();

            // ===== TRẢ VỀ DỮ LIỆU THEO KẾT QUẢ =====
            if (phieuChiDinh.Any())
            {
                return Ok(new
                {
                    Loai = "PhieuChiDinh",
                    Data = phieuChiDinh
                });
            }
            else if (toaThuoc.Any())
            {
                return Ok(new
                {
                    Loai = "ToaThuoc",
                    Data = toaThuoc
                });
            }
            else
            {
                return NotFound(new { message = "Không tìm thấy dữ liệu phù hợp." });
            }
        }
        [HttpGet("ChiTietPhieuChiDinh/{mapcd}")]
        public async Task<ActionResult<object>> GetChiTietPhieuChiDinhTheoMa(string mapcd)
        {
            if (string.IsNullOrEmpty(mapcd))
                return BadRequest(new { message = "Vui lòng nhập mã phiếu chỉ định." });

            // 1️⃣ Lấy phiếu chỉ định
            var phieuChiDinh = await _context.Phieuchidinhs
                .Where(p => p.Mapcd == mapcd)
                .Select(p => new
                {
                    MAPCD = p.Mapcd,
                    THANHTIENCD = p.Thanhtiencd
                })
                .FirstOrDefaultAsync();

            if (phieuChiDinh == null)
                return NotFound(new { message = "Không tìm thấy phiếu chỉ định có mã: " + mapcd });

            // 2️⃣ Lấy chi tiết dịch vụ, thực hiện tính giá trên client
            var chiTietQuery = from ctd in _context.Chitietcds
                               join dv in _context.Danhmucdichvus on ctd.Madv equals dv.Madv
                               where ctd.Mapcd == mapcd
                               select new
                               {
                                   ctd.Madv,
                                   ctd.Mota,
                                   dv.Tendv
                               };

            var chiTietList = chiTietQuery.AsEnumerable() // chuyển về client
           .Select(x =>
           {
               var giaMoiNhat = _context.DongiaDichvus
                   .Where(d => d.Madv == x.Madv)
                   .OrderByDescending(d => d.Ngcapnhat)
                   .Select(d => d.Dongiadv ?? 0)
                   .FirstOrDefault();

               return new
               {
                   x.Madv,
                   x.Mota,
                   x.Tendv,
                   DONGIADV = giaMoiNhat,
                   THANHTIEN = giaMoiNhat
               };
           })
           .ToList(); // ❌ Không dùng await


            // 3️⃣ Trả về dữ liệu tổng hợp
            var result = new
            {
                PhieuChiDinh = phieuChiDinh,
                ChiTietDichVu = chiTietList
            };

            return Ok(result);
        }


        // 🔹 Lấy MAPK theo MAPCD
        [HttpGet("GetMaPK/{maPCD}")]
        public async Task<IActionResult> GetMaPKTheoPhieuChiDinh(string maPCD)
        {
            var pcd = await _context.Phieuchidinhs
                .Where(x => x.Mapcd == maPCD)
                .Select(x => x.Mapk)
                .FirstOrDefaultAsync();

            if (pcd == null)
                return NotFound(new { message = "Không tìm thấy phiếu chỉ định hoặc không có MAPK." });

            return Ok(new { mapk = pcd });
        }
        // GET: api/Phieuchidinhs/TaoMaMoi
        [HttpGet("TaoMaMoi")]
        public async Task<IActionResult> TaoMaCDMoi()
        {
            // Lấy mã lớn nhất hiện có
            string lastID = await _context.Phieuchidinhs
                                .OrderByDescending(p => p.Mapcd)
                                .Select(p => p.Mapcd)
                                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastID))
            {
                return Ok("CD001");
            }

            int number = int.Parse(lastID.Substring(2));
            number++;
            string newID = "CD" + number.ToString("000");

            return Ok(newID);
        }


        [HttpGet("GetDichVuByMaBN/{maBN}")]
        public async Task<IActionResult> GetDichVuByMaBN(string maBN)
        {
            try
            {
                var dsPCD = await (
                    from bn in _context.Benhnhans
                    join pk in _context.Phieukhambenhs on bn.Mabn equals pk.Mabn
                    join cd in _context.Phieuchidinhs on pk.Mapk equals cd.Mapk
                    where bn.Mabn == maBN
                    select new
                    {
                        MAPCD = cd.Mapcd,
                        MAPK = cd.Mapk,
                        NGAYLAP = cd.Ngaylap,
                        TRANGTHAI = cd.Trangthai,
                        THANHTIENCD = cd.Thanhtiencd
                    }
                ).ToListAsync();

                if (dsPCD == null || dsPCD.Count == 0)
                    return NotFound(new { message = "Bệnh nhân chưa có phiếu chỉ định nào!" });

                return Ok(dsPCD);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách phiếu chỉ định!", error = ex.Message });
            }
        }

        [HttpGet("GetDichVuByMaBN_MaPK/{maBN}/{maPK}")]
        public async Task<IActionResult> GetDichVuByMaBN_MaPK(string maBN, string maPK)
        {
            try
            {
                var dsPCD = await (
                    from bn in _context.Benhnhans
                    join pk in _context.Phieukhambenhs on bn.Mabn equals pk.Mabn
                    join cd in _context.Phieuchidinhs on pk.Mapk equals cd.Mapk
                    where bn.Mabn == maBN && pk.Mapk == maPK
                    select new
                    {
                        MAPCD = cd.Mapcd,
                        MAPK = cd.Mapk,
                        NGAYLAP = cd.Ngaylap,
                        TRANGTHAI = cd.Trangthai,
                        THANHTIENCD = cd.Thanhtiencd
                    }
                ).ToListAsync();

                if (dsPCD == null || dsPCD.Count == 0)
                    return NotFound(new { message = "Không tìm thấy phiếu chỉ định phù hợp!" });

                return Ok(dsPCD);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách phiếu chỉ định!", error = ex.Message });
            }
        }

        [HttpGet("GetDichVuByMaBN_MaPK_NgayHT/{maBN}/{maPK}")]
        public async Task<IActionResult> GetDichVuByMaBN_MaPK_NgayHT(string maBN, string maPK)
        {
            try
            {
                DateTime homNay = DateTime.Today;

                var dsPCD = await (
                    from bn in _context.Benhnhans
                    join pk in _context.Phieukhambenhs on bn.Mabn equals pk.Mabn
                    join cd in _context.Phieuchidinhs on pk.Mapk equals cd.Mapk
                    where bn.Mabn == maBN
                          && pk.Mapk == maPK
                          && cd.Ngaylap.HasValue                     // ✅ Kiểm tra tồn tại ngày
                          && cd.Ngaylap.Value.Date == homNay         // ✅ So sánh ngày
                    select new
                    {
                        MAPCD = cd.Mapcd,
                        MAPK = cd.Mapk,
                        NGAYLAP = cd.Ngaylap,
                        TRANGTHAI = cd.Trangthai,
                        THANHTIENCD = cd.Thanhtiencd
                    }
                ).ToListAsync();

                if (dsPCD == null || dsPCD.Count == 0)
                    return NotFound(new { message = "Không có phiếu chỉ định nào trong ngày hôm nay!" });

                return Ok(dsPCD);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách phiếu chỉ định!", error = ex.Message });
            }
        }




        [HttpPost("LuuChiDinh")]
        public async Task<IActionResult> LuuChiDinh([FromBody] ToaChiDinhRequest model)
        {
            if (model == null || model.DanhSachDV == null || model.DanhSachDV.Count == 0)
                return BadRequest(new { message = "Dữ liệu chỉ định không hợp lệ!" });

            try
            {
                // ✅ 1. Kiểm tra Phiếu Khám
                var phieuKham = await _context.Phieukhambenhs
                    .FirstOrDefaultAsync(x => x.Mapk == model.MAPK);

                if (phieuKham == null)
                {
                    // Tạo mới nếu chưa có
                    phieuKham = new Phieukhambenh
                    {
                        Mapk = model.MAPK,
                        Mabn = model.MABN,
                        Mabs = model.MABS,
                        Ngaykham = DateTime.Now.Date
                    };

                    _context.Phieukhambenhs.Add(phieuKham);
                    await _context.SaveChangesAsync(); // lưu trước để tạo khóa chính
                }

                // ✅ 2. Tính tổng tiền dịch vụ 
                decimal tongTien = 0;

                foreach (var dv in model.DanhSachDV)
                {
                    var donGia = await _context.DongiaDichvus
                        .Where(x => x.Madv == dv.MADV)
                        .OrderByDescending(x => x.Ngcapnhat) // Lấy giá cập nhật mới nhất
                        .Select(x => x.Dongiadv)
                        .FirstOrDefaultAsync();

                    tongTien += donGia ?? 0;
                }


                // ✅ 3. Tạo mới Phiếu chỉ định
                var existingPCD = await _context.Phieuchidinhs
                    .FirstOrDefaultAsync(x => x.Mapcd == model.MAPCD || x.Mapk == model.MAPK);

                if (existingPCD != null)
                {
                    return BadRequest(new { message = "Phiếu chỉ định hoặc phiếu khám đã tồn tại!" });
                }

                var phieuChiDinh = new Phieuchidinh
                {
                    Mapcd = model.MAPCD,
                    Mapk = model.MAPK,
                    Ngaylap = model.NGAYLAP,
                    Trangthai = model.TRANGTHAI ?? "Chưa thanh toán",
                    Thanhtiencd = tongTien
                };

                _context.Phieuchidinhs.Add(phieuChiDinh);
                await _context.SaveChangesAsync();

                // ✅ 4. Thêm danh sách chi tiết chỉ định
                foreach (var dv in model.DanhSachDV)
                {
                    var ct = new Chitietcd
                    {
                        Mapcd = model.MAPCD,
                        Madv = dv.MADV,
                        Mactdv = dv.MACTDV,
                        Mota = model.MOTA,
                        Ketqua = "Chưa có",
                        Hinhanh = "no_image.png"
                    };

                    _context.Chitietcds.Add(ct);
                }

                await _context.SaveChangesAsync();

                //return Ok(new
                //{
                //    message = "Lưu phiếu chỉ định thành công!",
                //    tongTien
                //});
                return Ok(new
                {
                    message = "Lưu phiếu chỉ định thành công!",
                    mapcd = model.MAPCD,
                    tongTien
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lưu phiếu chỉ định!", error = ex.Message });
            }
        }

        // GET: api/Phieuchidinhs/GetChiTietByMaPCD/{mapcd}
        [HttpGet("GetChiTietByMaPCD/{mapcd}")]
        public async Task<IActionResult> GetChiTietByMaPCD(string mapcd)
        {
            try
            {
                var result = await (
                    from ct in _context.Chitietcds
                    join dv in _context.Danhmucdichvus on ct.Madv equals dv.Madv
                    join ctdv in _context.CtDichvus on ct.Mactdv equals ctdv.Mactdv
                    join ph in _context.Phongkhams on ctdv.Maphong equals ph.Maphong
                    where ct.Mapcd == mapcd
                    select new
                    {
                        MAPCD = ct.Mapcd,
                        MADV = ct.Madv,
                        MACTDV = ct.Mactdv,
                        TENCTDV = ctdv.TenCtdv,
                        TENPHONG = ph.Tenphong
                    }
                ).ToListAsync();

                if (result == null || result.Count == 0)
                    return NotFound(new { message = "Không tìm thấy chi tiết phiếu chỉ định!" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"🔥 Lỗi GetChiTietByMaPCD: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi khi lấy chi tiết phiếu chỉ định!", error = ex.Message });
            }
        }

        //[HttpGet("GetChiTietPCD_By_DV/{maDV}/{maCTDV}/{MAPCD}")]
        //public async Task<IActionResult> GetChiTietPCD_By_DV(string maDV, string maCTDV, string MAPCD)
        //{
        //    try
        //    {
        //        var result = await (
        //            from cd in _context.Phieuchidinhs
        //            join ct in _context.Chitietcds on cd.Mapcd equals ct.Mapcd
        //            join dv in _context.Danhmucdichvus on ct.Madv equals dv.Madv
        //            where ct.Madv == maDV && ct.Mactdv == maCTDV && cd.Mapcd == MAPCD
        //            select new
        //            {
        //                MAPCD = cd.Mapcd,
        //                MAPK = cd.Mapk,
        //                TENDV = dv.Tendv,
        //                NGAYLAP = cd.Ngaylap,
        //                MOTA = ct.Mota,
        //                KETQUA = ct.Ketqua,
        //                HINHANH = ct.Hinhanh
        //            }
        //        ).FirstOrDefaultAsync();

        //        if (result == null)
        //            return NotFound(new { message = "Không tìm thấy chi tiết dịch vụ!" });

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Lỗi lấy chi tiết!", error = ex.Message });
        //    }
        //}

        [HttpGet("GetChiTietPCD_By_DV/{maDV}/{maCTDV}/{MAPCD}")]
        public async Task<IActionResult> GetChiTietPCD_By_DV(string maDV, string maCTDV, string MAPCD)
        {
            try
            {
                var result = await (
                    from cd in _context.Phieuchidinhs
                    join ct in _context.Chitietcds on cd.Mapcd equals ct.Mapcd
                    join dv in _context.Danhmucdichvus on ct.Madv equals dv.Madv
                    join pk in _context.Phieukhambenhs on cd.Mapk equals pk.Mapk
                    join bn in _context.Benhnhans on pk.Mabn equals bn.Mabn
                    where ct.Madv == maDV && ct.Mactdv == maCTDV && cd.Mapcd == MAPCD
                    select new
                    {
                        // ✅ Thông tin phiếu chỉ định
                        MAPCD = cd.Mapcd,
                        MAPK = cd.Mapk,
                        NGAYLAP = cd.Ngaylap,

                        // ✅ Thông tin dịch vụ
                        MADV = ct.Madv,
                        MACTDV = ct.Mactdv,
                        TENDV = dv.Tendv,

                        // ✅ Thông tin bệnh nhân
                        MABN = bn.Mabn,
                        TENBN = bn.Tenbn,

                        // ✅ Chi tiết dịch vụ
                        MOTA = ct.Mota,
                        KETQUA = ct.Ketqua,
                        HINHANH = ct.Hinhanh
                    }
                ).FirstOrDefaultAsync();

                if (result == null)
                    return NotFound(new { message = "Không tìm thấy chi tiết dịch vụ!" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy chi tiết dịch vụ!", error = ex.Message });
            }
        }


        [HttpGet("ThucHienDichVuHomNay")]
        public async Task<IActionResult> LayDanhSachDichVuHomNay()
        {
            try
            {

                var today = DateTime.Today;

                var danhSach = await _context.Phieuchidinhs
                    .Include(p => p.MapkNavigation)
                        .ThenInclude(pk => pk.MabnNavigation)
                    .Where(p => p.Ngaylap.HasValue &&
                                p.Ngaylap.Value.Date == today &&
                                p.Trangthai == "Đã thanh toán")
                    .Select(p => new PhongKhamAPI.Dtos.PhieuChiDinhDto
                    {
                        MaPCD = p.Mapcd,
                        MaPK = p.Mapk,
                        MaBN = p.MapkNavigation.MabnNavigation.Mabn,
                        TenBN = p.MapkNavigation.MabnNavigation.Tenbn,
                        NgayLap = p.Ngaylap,
                        ThanhTienCD = (decimal)p.Thanhtiencd,
                        TrangThai = p.Trangthai
                    })
                    .ToListAsync();



                return Ok(danhSach);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách dịch vụ hôm nay: " + ex.Message });
            }
        }
        // PUT: api/Phieuchidinhs/CapNhatChiTietCD
        [HttpPut("CapNhatChiTietCD")]
        public async Task<IActionResult> CapNhatChiTietCD([FromBody] CapNhatChiTietCDDto model)
        {
            if (model == null)
                return BadRequest("Dữ liệu không hợp lệ.");

            try
            {
                var chitiet = await _context.Chitietcds
                    .FirstOrDefaultAsync(c => c.Mapcd == model.Mapcd
                                           && c.Madv == model.Madv
                                           && c.Mactdv == model.Mactdv);

                if (chitiet == null)
                    return NotFound("Không tìm thấy chi tiết phiếu chỉ định tương ứng.");

                chitiet.Ketqua = model.Ketqua;
                chitiet.Hinhanh = model.Hinhanh;

                _context.Entry(chitiet).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cập nhật thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }
        // PUT: api/Phieuchidinhs/CapNhatTrangThai/{mapcd}
        [HttpPut("CapNhatTrangThai/{mapcd}")]
        public async Task<IActionResult> CapNhatTrangThai(string mapcd)
        {
            try
            {
                var phieu = await _context.Phieuchidinhs.FirstOrDefaultAsync(p => p.Mapcd == mapcd);

                if (phieu == null)
                    return NotFound("Không tìm thấy phiếu chỉ định.");

                // ✅ Cập nhật trạng thái
                phieu.Trangthai = "Đã thực hiện dịch vụ";

                _context.Entry(phieu).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cập nhật trạng thái thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }

    }
}
