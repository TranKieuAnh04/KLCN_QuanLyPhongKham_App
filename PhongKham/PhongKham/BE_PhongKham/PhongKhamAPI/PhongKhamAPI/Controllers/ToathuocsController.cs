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
    public class ToathuocsController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public ToathuocsController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }

        // ============================
        // API: Lấy toa thuốc chưa thanh toán
        // ============================
        [HttpGet("ChuaThanhToan")]
        public async Task<ActionResult<IEnumerable<object>>> GetToaThuocChuaThanhToan()
        {
            var result = await (from tt in _context.Toathuocs
                                join pkb in _context.Phieukhambenhs on tt.Mapk equals pkb.Mapk
                                join bn in _context.Benhnhans on pkb.Mabn equals bn.Mabn
                                where tt.Trangthai == "Chưa thanh toán"
                                select new
                                {
                                    MATT = tt.Matt,
                                    MABN = bn.Mabn,
                                    TENBN = bn.Tenbn
                                }).ToListAsync();

            if (result == null || result.Count == 0)
            {
                return NotFound(new { message = "Không có toa thuốc nào chưa thanh toán." });
            }

            return Ok(result);
        }

        // ============================
        // API: Lấy chi tiết toa thuốc theo mã MATT
        // ============================
        [HttpGet("ChiTietToaThuoc/{matt}")]
        public async Task<ActionResult<object>> GetChiTietToaThuocTheoMa(string matt)
        {
            // 1️⃣ Lấy thông tin toa thuốc
            var toaThuoc = await _context.Toathuocs
                .Where(t => t.Matt == matt)
                .Select(t => new
                {
                    MATT = t.Matt,
                    GHICHU = t.Ghichu,
                    THANHTIENTT = t.Thanhtientt

                })
                .FirstOrDefaultAsync();

            if (toaThuoc == null)
                return NotFound(new { message = $"Không tìm thấy toa thuốc với mã {matt}" });

            // 2️⃣ Lấy chi tiết thuốc trong toa
            var chiTietThuoc = await (from ct in _context.Chitiettoathuocs
                                      join thuoc in _context.Danhmucthuocs on ct.Mathuoc equals thuoc.Mathuoc
                                      join dg in _context.DongiaThuocs
                                          on thuoc.Mathuoc equals dg.Mathuoc
                                      where ct.Matt == matt
                                      select new
                                      {
                                          MATHUOC = thuoc.Mathuoc,
                                          TENTHUOC = thuoc.Tenthuoc,
                                          DVT = ct.Dvt,
                                          SONGAYUONG = ct.Songayuong,
                                          SANG = ct.Sang,
                                          TRUA = ct.Trua,
                                          TOI = ct.Toi,
                                          TONGSOLUONG = ct.Tongsoluong,
                                          DONGIA = dg.Dongiathuoc,
                                          THANHTIEN = ct.Tongsoluong * dg.Dongiathuoc
                                      }).ToListAsync();



            // 3️⃣ Tạo object trả về
            var response = new
            {
                ToaThuoc = toaThuoc,
                ChiTietThuoc = chiTietThuoc
            };

            return Ok(response);
        }
        // 🔹 Lấy MAPK theo MATT
        [HttpGet("GetMaPK/{maTT}")]
        public async Task<IActionResult> GetMaPKTheoToaThuoc(string maTT)
        {
            var tt = await _context.Toathuocs
                .Where(x => x.Matt == maTT)
                .Select(x => x.Mapk)
                .FirstOrDefaultAsync();

            if (tt == null)
                return NotFound(new { message = "Không tìm thấy toa thuốc hoặc không có MAPK." });

            return Ok(new { mapk = tt });
        }

        // GET: api/Toathuocs/TaoMaMoi
        [HttpGet("TaoMaMoi")]
        public async Task<ActionResult<string>> TaoMaMoi()
        {
            try
            {
                var lastID = await _context.Toathuocs
                    .OrderByDescending(t => t.Matt)
                    .Select(t => t.Matt)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(lastID))
                    return Ok("TT001");

                int number = int.Parse(lastID.Substring(2)) + 1;
                string newID = "TT" + number.ToString("000");
                return Ok(newID);
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi khi tạo mã toa thuốc mới: {ex.Message}");
            }
        }


        // 🔹 API: Lấy danh sách thuốc theo mã Bệnh Nhân
        [HttpGet("DanhSachThuocTheoBN/{maBN}")]
        public async Task<IActionResult> GetDanhSachThuocTheoBN(string maBN)
        {
            var ds = await (from bn in _context.Benhnhans
                            join pk in _context.Phieukhambenhs on bn.Mabn equals pk.Mabn
                            join tt in _context.Toathuocs on pk.Mapk equals tt.Mapk
                            join ct in _context.Chitiettoathuocs on tt.Matt equals ct.Matt
                            join t in _context.Danhmucthuocs on ct.Mathuoc equals t.Mathuoc
                            where bn.Mabn == maBN
                            select new
                            {
                                MABN = bn.Mabn,
                                TENBN = bn.Tenbn,
                                MATT = tt.Matt,
                                MAPHIEUKHAM = pk.Mapk,
                                MATHUOC = t.Mathuoc,
                                TENTHUOC = t.Tenthuoc,
                                DONVITINH = t.Donvitinh,
                                DVT = ct.Dvt,
                                SONGAYUONG = ct.Songayuong,
                                SANG = ct.Sang,
                                TRUA = ct.Trua,
                                TOI = ct.Toi,
                                TONGSOLUONG = ct.Tongsoluong
                            }).ToListAsync();

            if (ds == null || ds.Count == 0)
                return NotFound(new { message = "Không có thuốc nào được kê cho bệnh nhân này." });

            return Ok(ds);
        }


        // 🔹 API: Lấy danh sách thuốc theo mã Bệnh Nhân + Mã Phiếu Khám
        [HttpGet("DanhSachThuocTheoBN_MaPK/{maBN}/{maPK}")]
        public async Task<IActionResult> GetDanhSachThuocTheoBN_MaPK(string maBN, string maPK)
        {
            var ds = await (from bn in _context.Benhnhans
                            join pk in _context.Phieukhambenhs on bn.Mabn equals pk.Mabn
                            join tt in _context.Toathuocs on pk.Mapk equals tt.Mapk
                            join ct in _context.Chitiettoathuocs on tt.Matt equals ct.Matt
                            join t in _context.Danhmucthuocs on ct.Mathuoc equals t.Mathuoc
                            where bn.Mabn == maBN && pk.Mapk == maPK   // ✅ THÊM ĐIỀU KIỆN MAPK
                            select new
                            {
                                MABN = bn.Mabn,
                                TENBN = bn.Tenbn,
                                MATT = tt.Matt,
                                MAPHIEUKHAM = pk.Mapk,
                                MATHUOC = t.Mathuoc,
                                TENTHUOC = t.Tenthuoc,
                                DONVITINH = t.Donvitinh,
                                DVT = ct.Dvt,
                                SONGAYUONG = ct.Songayuong,
                                SANG = ct.Sang,
                                TRUA = ct.Trua,
                                TOI = ct.Toi,
                                TONGSOLUONG = ct.Tongsoluong
                            }).ToListAsync();

            if (ds == null || ds.Count == 0)
                return NotFound(new { message = "Không tìm thấy thuốc của bệnh nhân trong phiếu khám này." });

            return Ok(ds);
        }

        // 🔹 API: Lấy danh sách thuốc theo mã Bệnh Nhân + Mã Phiếu Khám + Ngày hiện tại
        [HttpGet("DanhSachThuocTheoBN_MaPK_NgayHT/{maBN}/{maPK}")]
        public async Task<IActionResult> GetDanhSachThuocTheoBN_MaPK_NgayHT(string maBN, string maPK)
        {
            try
            {
                DateTime homNay = DateTime.Today;

                var ds = await (
                    from bn in _context.Benhnhans
                    join pk in _context.Phieukhambenhs on bn.Mabn equals pk.Mabn
                    join tt in _context.Toathuocs on pk.Mapk equals tt.Mapk
                    join ct in _context.Chitiettoathuocs on tt.Matt equals ct.Matt
                    join t in _context.Danhmucthuocs on ct.Mathuoc equals t.Mathuoc
                    where bn.Mabn == maBN
                          && pk.Mapk == maPK
                          && tt.Ngaylap.HasValue              // ✅ Kiểm tra null
                          && tt.Ngaylap.Value.Date == homNay  // ✅ Chỉ lấy toa thuốc lập hôm nay
                    select new
                    {
                        MABN = bn.Mabn,
                        TENBN = bn.Tenbn,
                        MATT = tt.Matt,
                        MAPHIEUKHAM = pk.Mapk,
                        NGAYLAP = tt.Ngaylap,
                        TRANGTHAI = tt.Trangthai,
                        MATHUOC = t.Mathuoc,
                        TENTHUOC = t.Tenthuoc,
                        DONVITINH = t.Donvitinh,
                        DVT = ct.Dvt,
                        SONGAYUONG = ct.Songayuong,
                        SANG = ct.Sang,
                        TRUA = ct.Trua,
                        TOI = ct.Toi,
                        TONGSOLUONG = ct.Tongsoluong
                    }
                ).ToListAsync();

                if (ds == null || ds.Count == 0)
                    return NotFound(new { message = "Không có toa thuốc nào của bệnh nhân trong ngày hôm nay." });

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy toa thuốc!", error = ex.Message });
            }
        }

        private async Task<string> TaoMaPhieuKhamMoi()
        {
            var lastID = await _context.Phieukhambenhs
                .OrderByDescending(p => p.Mapk)
                .Select(p => p.Mapk)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastID))
                return "PK001";

            int number = int.Parse(lastID.Substring(2)) + 1;
            return "PK" + number.ToString("000");
        }

        [HttpGet("TimThuoc")]
        public async Task<IActionResult> TimThuoc([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Từ khóa tìm kiếm không hợp lệ!" });

            var thuocList = await _context.Danhmucthuocs
                .Where(t => t.Tenthuoc.Contains(keyword))
                .Select(t => new
                {
                    MaThuoc = t.Mathuoc,
                    TenThuoc = t.Tenthuoc,
                    DVT = t.Donvitinh

                })
                .ToListAsync();

            if (thuocList.Count == 0)
                return NotFound(new { message = "Không tìm thấy thuốc nào phù hợp!" });

            return Ok(thuocList);
        }

        [HttpGet("TimThuocQL")]
        public async Task<IActionResult> TimThuocQL([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Từ khóa tìm kiếm không hợp lệ!" });

            var thuocList = await _context.Danhmucthuocs
                .Where(t => t.Tenthuoc.Contains(keyword))
                .Select(t => new
                {
                    MaThuoc = t.Mathuoc,
                    TenThuoc = t.Tenthuoc,
                    HSD = t.Hsd,
                    SoLuongTon = t.Soluongton,
                    DonViTinh = t.Donvitinh,

                    // ✅ Lấy đơn giá MỚI NHẤT từ bảng DONGIA_THUOC
                    DonGia = _context.DongiaThuocs
                                .Where(g => g.Mathuoc == t.Mathuoc)
                                .OrderByDescending(g => g.Ngcapnhat)
                                .Select(g => g.Dongiathuoc)
                                .FirstOrDefault()
                })
                .ToListAsync();

            if (thuocList.Count == 0)
                return NotFound(new { message = "Không tìm thấy thuốc nào phù hợp!" });

            return Ok(thuocList);
        }


        [HttpPost("LuuToaThuoc")]
        public async Task<IActionResult> LuuToaThuoc([FromBody] ToaThuocRequest model)
        {
            if (model == null || model.DanhSachThuoc == null || model.DanhSachThuoc.Count == 0)
                return BadRequest(new { message = "Dữ liệu toa thuốc không hợp lệ!" });

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal tongThanhTien = 0;
                Phieukhambenh? phieu;

                // ✅ 1️⃣ KIỂM TRA / TẠO PHIẾU KHÁM BỆNH
                if (!string.IsNullOrEmpty(model.Mapk))
                {
                    phieu = await _context.Phieukhambenhs.FirstOrDefaultAsync(p => p.Mapk == model.Mapk);
                }
                else
                {
                    phieu = null;
                }

                if (phieu == null)
                {
                    // Kiểm tra bệnh nhân và bác sĩ
                    var bnCheck = await _context.Benhnhans.FirstOrDefaultAsync(b => b.Mabn == model.Mabn);
                    if (bnCheck == null)
                        return BadRequest(new { message = "Mã bệnh nhân không tồn tại!" });

                    var bsCheck = await _context.Bacsis.FirstOrDefaultAsync(b => b.Mabs == model.Mabs);
                    if (bsCheck == null)
                        return BadRequest(new { message = "Mã bác sĩ không tồn tại!" });

                    // Tạo mã phiếu khám mới
                    string newMapk = await TaoMaPhieuKhamMoi();

                    phieu = new Phieukhambenh
                    {
                        Mapk = newMapk,
                        Mabn = model.Mabn,
                        Mabs = model.Mabs,
                        Ngaykham = DateTime.Now.Date
                    };

                    _context.Phieukhambenhs.Add(phieu);
                    await _context.SaveChangesAsync();

                    model.Mapk = newMapk; // gán lại để liên kết với toa thuốc
                }

                // ✅ 2️⃣ TẠO TOA THUỐC
                var tt = new Toathuoc
                {
                    Matt = model.Matt,
                    Mapk = model.Mapk,
                    Ghichu = model.Ghichu,
                    Thanhtientt = 0,
                    Trangthai = model.Trangthai ?? "Chưa thanh toán",  // 🔹 giá trị mặc định
                    Ngaylap = DateTime.Now.Date // 🔹 hoặc DateTime.Now nếu DB là datetime
                };

                _context.Toathuocs.Add(tt);
                await _context.SaveChangesAsync();

                foreach (var thuocItem in model.DanhSachThuoc)
                {
                    var thuoc = await _context.Danhmucthuocs
                        .FirstOrDefaultAsync(t => t.Mathuoc == thuocItem.MaThuoc);

                    if (thuoc == null)
                        continue;

                    string dvt = thuoc.Donvitinh ?? "";

                    // Lấy giá thuốc mới nhất từ bảng DONGIA_THUOC
                    var dongiaThuoc = await _context.DongiaThuocs
                        .Where(d => d.Mathuoc == thuoc.Mathuoc)
                        .OrderByDescending(d => d.Ngcapnhat)
                        .FirstOrDefaultAsync();

                    decimal donGia = dongiaThuoc?.Dongiathuoc ?? 0;

                    tongThanhTien += donGia * thuocItem.TongSoLuong;

                    var ct = new Chitiettoathuoc
                    {
                        Matt = model.Matt,
                        Mathuoc = thuoc.Mathuoc,
                        Dvt = dvt,
                        Songayuong = thuocItem.SoNgayUong,
                        Sang = thuocItem.Sang,
                        Trua = thuocItem.Trua,
                        Toi = thuocItem.Toi,
                        Tongsoluong = thuocItem.TongSoLuong
                    };

                    _context.Chitiettoathuocs.Add(ct);
                }

                // ✅ 4️⃣ CẬP NHẬT TỔNG TIỀN
                tt.Thanhtientt = tongThanhTien;

                // ✅ 5️⃣ LƯU CUỐI CÙNG
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Lưu toa thuốc thành công!",
                    MATT = tt.Matt,
                    MAPK = model.Mapk,
                    THANHTIEN = tongThanhTien
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = $"Lỗi khi lưu toa thuốc: {ex.Message}" });
            }
        }


        // 🔹 API: Lấy danh sách toa thuốc đã thanh toán
        [HttpGet("DaThanhToanThuoc")]
        public async Task<IActionResult> GetDanhSachDaThanhToanThuoc()
        {
            try
            {
                var today = DateTime.Today; // ✅ Lấy ngày hiện tại, bỏ phần giờ
                var result = await (
                    from tt in _context.Toathuocs
                    join pk in _context.Phieukhambenhs on tt.Mapk equals pk.Mapk
                    join bn in _context.Benhnhans on pk.Mabn equals bn.Mabn
                    where tt.Trangthai == "Đã thanh toán" && tt.Ngaylap.HasValue && tt.Ngaylap.Value.Date == today
                    select new
                    {
                        // 🧾 Thông tin bệnh nhân
                        MABN = bn.Mabn,
                        TENBN = bn.Tenbn,
                        NGAYSINH = bn.Ngaysinh,
                        CCCD = bn.Cccd,
                        GIOITINH = bn.Gioitinh,
                        DIACHI = bn.Diachi,
                        SDT = bn.Sdt,
                        EMAIL = bn.Email,
                        THEBHYT = bn.Thebhyt,

                        // 💊 Thông tin toa thuốc
                        MATT = tt.Matt,
                        MAPK = tt.Mapk,
                        GHICHU = tt.Ghichu,
                        THANHTIENTT = tt.Thanhtientt,
                        NGAYLAP = tt.Ngaylap,
                        TRANGTHAI = tt.Trangthai
                    }
                ).ToListAsync();

                if (result == null || result.Count == 0)
                {
                    return NotFound(new { message = "Không có toa thuốc nào đã thanh toán!" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Lỗi khi lấy danh sách toa thuốc đã thanh toán: {ex.Message}" });
            }
        }


        // 🔹 API: Lấy chi tiết toa thuốc theo mã
        [HttpGet("ChiTiet/{matt}")]
        public async Task<IActionResult> GetChiTietToaThuoc(string matt)
        {
            try
            {
                if (string.IsNullOrEmpty(matt))
                    return BadRequest(new { message = "Mã toa thuốc không hợp lệ!" });

                // 🔹 Truy vấn thông tin toa thuốc + phiếu khám + bệnh nhân
                var toa = await (
                    from tt in _context.Toathuocs
                    join pk in _context.Phieukhambenhs on tt.Mapk equals pk.Mapk
                    join bn in _context.Benhnhans on pk.Mabn equals bn.Mabn
                    where tt.Matt == matt
                    select new
                    {
                        // 🧾 Bệnh nhân
                        MABN = bn.Mabn,
                        TENBN = bn.Tenbn,
                        NGAYSINH = bn.Ngaysinh,
                        CCCD = bn.Cccd,
                        GIOITINH = bn.Gioitinh,
                        DIACHI = bn.Diachi,
                        SDT = bn.Sdt,
                        EMAIL = bn.Email,
                        THEBHYT = bn.Thebhyt,

                        // 🧑‍⚕️ Phiếu khám
                        MAPK = pk.Mapk,
                        MABS = pk.Mabs,
                        CHANDOAN = pk.Chandoan,
                        KETLUAN = pk.Ketluan,
                        NGAYKHAM = pk.Ngaykham,

                        // 💊 Toa thuốc
                        MATT = tt.Matt,
                        GHICHU = tt.Ghichu,
                        THANHTIENTT = tt.Thanhtientt,
                        NGAYLAP = tt.Ngaylap,
                        TRANGTHAI = tt.Trangthai
                    }
                ).FirstOrDefaultAsync();

                if (toa == null)
                    return NotFound(new { message = $"Không tìm thấy toa thuốc có mã: {matt}" });

                // 🔹 Lấy danh sách chi tiết thuốc theo mã toa
                var danhSachThuoc = await (
                    from ct in _context.Chitiettoathuocs
                    join t in _context.Danhmucthuocs on ct.Mathuoc equals t.Mathuoc
                    where ct.Matt == matt
                    select new
                    {
                        MATHUOC = ct.Mathuoc,
                        TENTHUOC = t.Tenthuoc,
                        DVT = t.Donvitinh,
                        SONGAYUONG = ct.Songayuong,
                        SANG = ct.Sang,
                        TRUA = ct.Trua,
                        TOI = ct.Toi,
                        TONGSOLUONG = ct.Tongsoluong
                    }
                ).ToListAsync();

                // 🔹 Gộp kết quả lại
                var result = new
                {
                    toa.MABN,
                    toa.TENBN,
                    toa.NGAYSINH,
                    toa.CCCD,
                    toa.GIOITINH,
                    toa.DIACHI,
                    toa.SDT,
                    toa.EMAIL,
                    toa.THEBHYT,

                    toa.MAPK,
                    toa.MABS,
                    toa.CHANDOAN,
                    toa.KETLUAN,
                    toa.NGAYKHAM,

                    toa.MATT,
                    toa.GHICHU,
                    toa.THANHTIENTT,
                    toa.NGAYLAP,
                    toa.TRANGTHAI,

                    DanhSachThuoc = danhSachThuoc
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = $"Lỗi khi lấy chi tiết toa thuốc: {ex.Message}"
                });
            }
        }

        // 🔹 GET: api/Toathuocs/TimKiem?keyword=...
        [HttpGet("TimKiem")]
        public async Task<IActionResult> TimKiemToaThuoc([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Từ khóa tìm kiếm không được để trống!" });

            keyword = keyword.Trim();

            var toaThuocs = await _context.Toathuocs
                .Include(t => t.MapkNavigation)
                    .ThenInclude(pk => pk.MabnNavigation)
                .Where(t =>
                    t.Matt.Contains(keyword) ||                          // Tìm theo MATT
                    t.MapkNavigation.MabnNavigation.Mabn.Contains(keyword) ||   // Tìm theo MABN
                    t.MapkNavigation.MabnNavigation.Tenbn.Contains(keyword)     // Tìm theo TENBN
                )
                .Select(t => new
                {
                    MaTT = t.Matt,
                    MaBN = t.MapkNavigation.MabnNavigation.Mabn,
                    TenBN = t.MapkNavigation.MabnNavigation.Tenbn,
                    NgayLap = t.Ngaylap,
                    TrangThai = t.Trangthai
                })
                .ToListAsync();

            if (toaThuocs == null || toaThuocs.Count == 0)
                return NotFound(new { message = "Không tìm thấy toa thuốc nào phù hợp!" });

            return Ok(toaThuocs);
        }


        [HttpPut("CapPhatThuoc/{matt}")]
        public async Task<IActionResult> CapPhatThuoc(string matt)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Lấy Toa Thuốc
                var toaThuoc = await _context.Toathuocs.FirstOrDefaultAsync(t => t.Matt == matt);
                if (toaThuoc == null)
                    return NotFound(new { message = "Không tìm thấy mã toa thuốc!" });

                // 2. Lấy danh sách chi tiết toa thuốc
                var chiTiet = await _context.Chitiettoathuocs
                    .Where(ct => ct.Matt == matt)
                    .ToListAsync();

                if (chiTiet.Count == 0)
                    return BadRequest(new { message = "Toa thuốc không có chi tiết!" });

                // 3. Cập nhật tồn kho từng thuốc
                foreach (var item in chiTiet)
                {
                    var thuoc = await _context.Danhmucthuocs.FirstOrDefaultAsync(t => t.Mathuoc == item.Mathuoc);
                    if (thuoc == null)
                        return BadRequest(new { message = $"Không tìm thấy thuốc {item.Mathuoc}!" });

                    if (thuoc.Soluongton < item.Tongsoluong)
                        return BadRequest(new { message = $"Thuốc {thuoc.Mathuoc} - {thuoc.Tenthuoc} không đủ tồn kho!" });

                    // Trừ tồn kho
                    thuoc.Soluongton -= item.Tongsoluong;
                }

                // 4. Cập nhật trạng thái toa thuốc
                toaThuoc.Trangthai = "Đã cấp phát thuốc";

                // 5. Lưu DB
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Cấp phát thuốc thành công và cập nhật tồn kho!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi máy chủ!", error = ex.Message });
            }
        }




        [HttpPost("LuuThuoc")]
        public async Task<IActionResult> LuuThuoc([FromBody] DanhMucThuocDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Dữ liệu thuốc không hợp lệ!" });

            try
            {
                // 🔍 Kiểm tra trùng thuốc
                bool tonTai = await _context.Danhmucthuocs.AnyAsync(t => t.Mathuoc == dto.Mathuoc);
                if (tonTai)
                    return Conflict(new { message = $"Thuốc với mã '{dto.Mathuoc}' đã tồn tại!" });

                // 🧠 Thêm vào bảng DANHMUCTHUOC
                var thuoc = new Danhmucthuoc
                {
                    Mathuoc = dto.Mathuoc,
                    Tenthuoc = dto.Tenthuoc,
                    Hsd = dto.Hsd,
                    Soluongton = dto.Soluongton,
                    Donvitinh = dto.Donvitinh
                };

                _context.Danhmucthuocs.Add(thuoc);

                // 💰 Thêm giá thuốc vào bảng DONGIA_THUOC
                var dongia = new DongiaThuoc
                {
                    Mathuoc = dto.Mathuoc,
                    Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                    Dongiathuoc = dto.Dongia
                };

                _context.DongiaThuocs.Add(dongia);

                // 💾 Lưu DB
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "💊 Lưu thuốc thành công!",
                    data = new
                    {
                        thuoc.Mathuoc,
                        thuoc.Tenthuoc,
                        thuoc.Soluongton,
                        thuoc.Donvitinh,
                        dongia.Ngcapnhat,
                        dongia.Dongiathuoc
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi lưu thuốc!",
                    error = ex.Message
                });
            }
        }




        [HttpGet("ChiTietThuoc/{mathuoc}")]
        public async Task<IActionResult> ChiTietThuoc(string mathuoc)
        {
            try
            {
                var thuoc = await (
                    from t in _context.Danhmucthuocs
                    join dg in _context.DongiaThuocs
                        on t.Mathuoc equals dg.Mathuoc into dgGroup
                    from dgMoiNhat in dgGroup
                        .OrderByDescending(g => g.Ngcapnhat)
                        .Take(1) // ✅ Lấy giá mới nhất
                        .DefaultIfEmpty()
                    where t.Mathuoc == mathuoc
                    select new DanhMucThuocDto
                    {
                        Mathuoc = t.Mathuoc,
                        Tenthuoc = t.Tenthuoc,
                        Hsd = t.Hsd,
                        NgayCapNhat = dgMoiNhat != null ? dgMoiNhat.Ngcapnhat.ToString() : null,

                        Soluongton = t.Soluongton ?? 0,
                        Donvitinh = t.Donvitinh,

                        Dongia = dgMoiNhat.Dongiathuoc ?? 0 // ✅ Giá mới nhất (hoặc 0 nếu chưa có)
                    }
                ).FirstOrDefaultAsync();

                if (thuoc == null)
                    return NotFound(new { message = $"Không tìm thấy thuốc có mã '{mathuoc}'!" });

                return Ok(thuoc);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy chi tiết thuốc!", error = ex.Message });
            }
        }


        [HttpPut("CapNhatThuoc/{mathuoc}")]
        public async Task<IActionResult> CapNhatThuoc(string mathuoc, [FromBody] DanhMucThuocDto model)
        {
            if (model == null)
                return BadRequest(new { message = "Dữ liệu gửi lên rỗng!" });

            if (string.IsNullOrWhiteSpace(mathuoc) || !string.Equals(mathuoc, model.Mathuoc, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Mã thuốc trong URL và trong dữ liệu không trùng khớp!" });

            if (model.Soluongton < 0)
                return BadRequest(new { message = "Số lượng tồn không được âm!" });

            if (model.Dongia < 0)
                return BadRequest(new { message = "Đơn giá không được âm!" });

            if (string.IsNullOrWhiteSpace(model.Tenthuoc))
                return BadRequest(new { message = "Tên thuốc không được để trống!" });

            if (string.IsNullOrWhiteSpace(model.Donvitinh))
                return BadRequest(new { message = "Đơn vị tính không được để trống!" });

            DateOnly? parsedHsd = null;
            if (!string.IsNullOrWhiteSpace(model.Hsd))
            {
                string[] formats = { "yyyy-MM-dd", "yyyy/MM/dd", "dd/MM/yyyy", "dd-MM-yyyy" };
                if (!DateOnly.TryParseExact(model.Hsd.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None, out DateOnly tmpDate))
                {
                    return BadRequest(new { message = $"Không thể parse HSD: '{model.Hsd}'." });
                }
                parsedHsd = tmpDate;
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Tìm thuốc
                var thuoc = await _context.Danhmucthuocs.FirstOrDefaultAsync(t => t.Mathuoc == mathuoc);
                if (thuoc == null)
                    return NotFound(new { message = $"Không tìm thấy thuốc có mã '{mathuoc}'!" });

                // Cập nhật thông tin thuốc
                thuoc.Tenthuoc = model.Tenthuoc.Trim();
                if (parsedHsd.HasValue)
                    thuoc.Hsd = parsedHsd.Value.ToString("yyyy-MM-dd");
                if (model.Soluongton > 0)
                {
                    thuoc.Soluongton = (thuoc.Soluongton ?? 0) + model.Soluongton;
                }
                thuoc.Donvitinh = model.Donvitinh.Trim();

                // Xử lý bảng DONGIA_THUOC: xóa bản ghi cũ và thêm bản ghi mới nếu giá thay đổi
                var giaHienTai = await _context.DongiaThuocs
                                               .Where(d => d.Mathuoc == mathuoc)
                                               .OrderByDescending(d => d.Ngcapnhat)
                                               .FirstOrDefaultAsync();

                if (giaHienTai == null)
                {
                    // Nếu chưa có bản ghi giá, thêm mới
                    _context.DongiaThuocs.Add(new DongiaThuoc
                    {
                        Mathuoc = mathuoc,
                        Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                        Dongiathuoc = model.Dongia
                    });
                }
                else if (giaHienTai.Dongiathuoc != model.Dongia)
                {
                    // Nếu giá thay đổi -> xóa bản ghi cũ và thêm bản ghi mới với Ngcapnhat mới
                    _context.DongiaThuocs.Remove(giaHienTai);

                    _context.DongiaThuocs.Add(new DongiaThuoc
                    {
                        Mathuoc = mathuoc,
                        Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                        Dongiathuoc = model.Dongia
                    });
                }
                // Nếu giá không thay đổi -> không làm gì

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = $"Cập nhật thông tin thuốc '{mathuoc}' thành công!",
                    thuoc = new
                    {
                        thuoc.Mathuoc,
                        thuoc.Tenthuoc,
                        thuoc.Hsd,
                        thuoc.Soluongton,
                        thuoc.Donvitinh,
                        Dongia = model.Dongia,
                        NgayCapNhat = DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd")
                    }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new
                {
                    message = "Lỗi khi cập nhật thuốc!",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message
                });
            }
        }

        [HttpPut("CapNhatThuoc_QL/{mathuoc}")]
        public async Task<IActionResult> CapNhatThuoc_QL(string mathuoc, [FromBody] DanhMucThuocDto model)
        {
            if (model == null)
                return BadRequest(new { message = "Dữ liệu gửi lên rỗng!" });

            if (string.IsNullOrWhiteSpace(mathuoc) || !string.Equals(mathuoc, model.Mathuoc, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Mã thuốc trong URL và trong dữ liệu không trùng khớp!" });

            if (model.Soluongton < 0)
                return BadRequest(new { message = "Số lượng tồn không được âm!" });

            if (model.Dongia < 0)
                return BadRequest(new { message = "Đơn giá không được âm!" });

            if (string.IsNullOrWhiteSpace(model.Tenthuoc))
                return BadRequest(new { message = "Tên thuốc không được để trống!" });

            if (string.IsNullOrWhiteSpace(model.Donvitinh))
                return BadRequest(new { message = "Đơn vị tính không được để trống!" });

            DateOnly? parsedHsd = null;
            if (!string.IsNullOrWhiteSpace(model.Hsd))
            {
                string[] formats = { "yyyy-MM-dd", "yyyy/MM/dd", "dd/MM/yyyy", "dd-MM-yyyy" };
                if (!DateOnly.TryParseExact(model.Hsd.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None, out DateOnly tmpDate))
                {
                    return BadRequest(new { message = $"Không thể parse HSD: '{model.Hsd}'." });
                }
                parsedHsd = tmpDate;
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Tìm thuốc
                var thuoc = await _context.Danhmucthuocs.FirstOrDefaultAsync(t => t.Mathuoc == mathuoc);
                if (thuoc == null)
                    return NotFound(new { message = $"Không tìm thấy thuốc có mã '{mathuoc}'!" });

                // Cập nhật thông tin thuốc
                thuoc.Tenthuoc = model.Tenthuoc.Trim();
                if (parsedHsd.HasValue)
                    thuoc.Hsd = parsedHsd.Value.ToString("yyyy-MM-dd");

                //if (model.Soluongton > 0)
                //{
                //    thuoc.Soluongton = (thuoc.Soluongton ?? 0) + model.Soluongton;
                //}
                thuoc.Soluongton = model.Soluongton;
                thuoc.Donvitinh = model.Donvitinh.Trim();

                // Xử lý bảng DONGIA_THUOC: xóa bản ghi cũ và thêm bản ghi mới nếu giá thay đổi
                var giaHienTai = await _context.DongiaThuocs
                                               .Where(d => d.Mathuoc == mathuoc)
                                               .OrderByDescending(d => d.Ngcapnhat)
                                               .FirstOrDefaultAsync();

                if (giaHienTai == null)
                {
                    // Nếu chưa có bản ghi giá, thêm mới
                    _context.DongiaThuocs.Add(new DongiaThuoc
                    {
                        Mathuoc = mathuoc,
                        Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                        Dongiathuoc = model.Dongia
                    });
                }
                else if (giaHienTai.Dongiathuoc != model.Dongia)
                {
                    // Nếu giá thay đổi -> xóa bản ghi cũ và thêm bản ghi mới với Ngcapnhat mới
                    _context.DongiaThuocs.Remove(giaHienTai);

                    _context.DongiaThuocs.Add(new DongiaThuoc
                    {
                        Mathuoc = mathuoc,
                        Ngcapnhat = DateOnly.FromDateTime(DateTime.Now),
                        Dongiathuoc = model.Dongia
                    });
                }
                // Nếu giá không thay đổi -> không làm gì

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = $"Cập nhật thông tin thuốc '{mathuoc}' thành công!",
                    thuoc = new
                    {
                        thuoc.Mathuoc,
                        thuoc.Tenthuoc,
                        thuoc.Hsd,
                        thuoc.Soluongton,
                        thuoc.Donvitinh,
                        Dongia = model.Dongia,
                        NgayCapNhat = DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd")
                    }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new
                {
                    message = "Lỗi khi cập nhật thuốc!",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message
                });
            }
        }
        [HttpGet("KiemTraSoLuong")]
        public async Task<IActionResult> KiemTraSoLuong(string mathuoc, int soluongKe)
        {
            if (string.IsNullOrWhiteSpace(mathuoc))
                return BadRequest(new { message = "Mã thuốc không hợp lệ!" });

            var thuoc = await _context.Danhmucthuocs.FirstOrDefaultAsync(t => t.Mathuoc == mathuoc);
            if (thuoc == null)
                return NotFound(new { message = $"Không tìm thấy thuốc mã '{mathuoc}'!" });

            if (thuoc.Soluongton < soluongKe)
            {
                return Ok(new
                {
                    du = false,
                    soluongton = thuoc.Soluongton,
                    message = $"Thuốc {thuoc.Tenthuoc} chỉ còn {thuoc.Soluongton}, không đủ để kê {soluongKe}!"
                });
            }

            return Ok(new
            {
                du = true,
                soluongton = thuoc.Soluongton,
                message = "Đủ số lượng"
            });
        }

        // ThuocController.cs
        [HttpPut("CapNhatSapHetHan")]
        public async Task<IActionResult> CapNhatSapHetHan([FromQuery] int tgHSD)
        {
            try
            {
                var dsThuoc = await _context.Danhmucthuocs.ToListAsync(); // Lấy tất cả thuốc

                var ngayHienTai = DateTime.Today;

                var dsSapHetHan = dsThuoc
                    .Where(t =>
                        !string.IsNullOrEmpty(t.Hsd) &&
                        DateTime.TryParse(t.Hsd, out DateTime hsdDate) &&
                        (hsdDate - ngayHienTai).TotalDays <= tgHSD
                    )
                    .ToList();

                if (!dsSapHetHan.Any())
                    return NotFound(new { message = "Không có thuốc nào sắp hết hạn." });

                // Set SOLUONGTON = 0 và Hsd = null (trống) cho các thuốc sắp hết hạn
                foreach (var thuoc in dsSapHetHan)
                {
                    thuoc.Soluongton = 0;
                    thuoc.Hsd = null; // bỏ trống hạn sử dụng
                    _context.Danhmucthuocs.Update(thuoc);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = $"Đã cập nhật {dsSapHetHan.Count} thuốc sắp hết hạn.",
                    dsThuocCapNhat = dsSapHetHan.Select(t => new { t.Mathuoc, t.Tenthuoc, t.Soluongton, t.Hsd })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi cập nhật thuốc.", error = ex.Message });
            }
        }

    }
}
