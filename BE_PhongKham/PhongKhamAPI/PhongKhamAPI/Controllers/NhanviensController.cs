using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;
using PhongKhamAPI.Dtos;
using PhongKhamAPI.Models;
using System.Security.Cryptography;
using System.Text;
namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanviensController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public NhanviensController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }


        // GET: api/Nhanviens/ThongTinChiTiet/{maNV}
        //[HttpGet("ThongTinChiTiet/{maNV}")]
        //public async Task<ActionResult<object>> GetThongTinChiTiet(string maNV)
        //{
        //    var nhanvien = await _context.Nhanviens
        //        .Include(n => n.MadonviNavigation)
        //        .Include(n => n.MaquyenNavigation)
        //        .Include(n => n.ManvqlNavigation)
        //        .Include(n => n.Taikhoans)
        //         .Include(n => n.MaloainvNavigation)
        //        .FirstOrDefaultAsync(n => n.Manv == maNV);

        //    if (nhanvien == null)
        //        return NotFound(new { message = "Không tìm thấy nhân viên!" });

        //    // Trả về dữ liệu có cấu trúc gọn gàng hơn
        //    var result = new
        //    {
        //        MaNV = nhanvien.Manv,
        //        TenNV = nhanvien.Tennv,
        //        GioiTinh = nhanvien.Gioitinh,
        //        NgaySinh = nhanvien.Ngaysinh,
        //        SDT = nhanvien.Sdt,
        //        Email = nhanvien.Email,
        //        HinhAnh = nhanvien.Hinhanh,
        //        MaDonVi = nhanvien.Madonvi,
        //        TenDonVi = nhanvien.MadonviNavigation?.Tendonvi,
        //        MaQuyen = nhanvien.Maquyen,
        //        TenQuyen = nhanvien.MaquyenNavigation?.Motaquyen,
        //        MaNVQuanLy = nhanvien.Manvql,
        //        TenNVQuanLy = nhanvien.ManvqlNavigation?.Tennv,
        //        MaLoaiNhanVien = nhanvien.MaloainvNavigation?.Maloainv,
        //        LoaiNhanVien = nhanvien.MaloainvNavigation?.Tenloainv,
        //        TaiKhoans = nhanvien.Taikhoans.Select(t => new
        //        {
        //            TenDangNhap = t.Tendn,
        //            MatKhau = t.Matkhau,
        //            NgayTao = t.Ngaytao
        //        })
        //    };

        //    return Ok(result);
        //}
        // GET: api/Nhanviens/ThongTinChiTiet/{maNV}
        [HttpGet("ThongTinChiTiet/{maNV}")]
        public async Task<ActionResult<object>> GetThongTinChiTiet(string maNV)
        {
            var nhanvien = await _context.Nhanviens
                .Include(n => n.MadonviNavigation)
                .Include(n => n.MaquyenNavigation)
                .Include(n => n.ManvqlNavigation)
                .Include(n => n.Taikhoans)
                .Include(n => n.MaloainvNavigation)
                .FirstOrDefaultAsync(n => n.Manv == maNV);

            if (nhanvien == null)
                return NotFound(new { message = "Không tìm thấy nhân viên!" });

            // Trả mật khẩu đúng trong DB (hash sẵn)
            var result = new
            {
                MaNV = nhanvien.Manv,
                TenNV = nhanvien.Tennv,
                GioiTinh = nhanvien.Gioitinh,
                NgaySinh = nhanvien.Ngaysinh,
                SDT = nhanvien.Sdt,
                Email = nhanvien.Email,
                HinhAnh = nhanvien.Hinhanh,
                MaDonVi = nhanvien.Madonvi,
                TenDonVi = nhanvien.MadonviNavigation?.Tendonvi,
                MaQuyen = nhanvien.Maquyen,
                TenQuyen = nhanvien.MaquyenNavigation?.Motaquyen,
                MaNVQuanLy = nhanvien.Manvql,
                TenNVQuanLy = nhanvien.ManvqlNavigation?.Tennv,
                MaLoaiNhanVien = nhanvien.MaloainvNavigation?.Maloainv,
                LoaiNhanVien = nhanvien.MaloainvNavigation?.Tenloainv,
                TaiKhoans = nhanvien.Taikhoans.Select(t => new
                {
                    TenDangNhap = t.Tendn,
                    MatKhau = t.Matkhau, // trả đúng hash trong DB
                    NgayTao = t.Ngaytao
                })
            };

            return Ok(result);
        }


        // Hàm chuyển mật khẩu sang hash
        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }



        // PUT: api/NhanVien/capnhat
        [HttpPut("capnhat")]
        public async Task<IActionResult> CapNhatThongTin([FromBody] NhanVienChiTietDto dto)
        {
            try
            {
                // 1️⃣ Kiểm tra dữ liệu đầu vào
                if (dto == null)
                    return BadRequest(new { message = "Dữ liệu gửi lên không hợp lệ." });

                if (string.IsNullOrWhiteSpace(dto.MaNV))
                    return BadRequest(new { message = "Mã nhân viên không hợp lệ." });

                // 2️⃣ Tìm nhân viên trong DB
                var nhanVien = await _context.Nhanviens
                    .Include(nv => nv.Taikhoans)
                    .FirstOrDefaultAsync(nv => nv.Manv == dto.MaNV);

                if (nhanVien == null)
                    return NotFound(new { message = "Không tìm thấy nhân viên." });

                // 3️⃣ Kiểm tra họ tên hợp lệ
                if (string.IsNullOrWhiteSpace(dto.TenNV))
                    return BadRequest(new { message = "Họ tên không được để trống." });

                if (!Regex.IsMatch(dto.TenNV, @"^[a-zA-ZÀ-ỹ\s]+$"))
                    return BadRequest(new { message = "Họ tên không được chứa ký tự đặc biệt hoặc số." });

                // 4️⃣ Kiểm tra định dạng email
                if (!string.IsNullOrEmpty(dto.Email) &&
                    !Regex.IsMatch(dto.Email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
                    return BadRequest(new { message = "Email không đúng định dạng." });

                // 5️⃣ Cập nhật thông tin cơ bản
                nhanVien.Tennv = dto.TenNV;
                nhanVien.Gioitinh = dto.GioiTinh;
                if (dto.NgaySinh.HasValue)
                    nhanVien.Ngaysinh = DateOnly.FromDateTime(dto.NgaySinh.Value);
                nhanVien.Sdt = dto.SDT;
                nhanVien.Email = dto.Email;

                // 🔹 Thêm phần cập nhật đơn vị, quyền và nhân viên quản lý
                nhanVien.Madonvi = dto.MaDonVi;
                nhanVien.Maquyen = dto.MaQuyen;
                nhanVien.Maloainv = dto.MaLoaiNhanVien;
                nhanVien.Manvql = dto.MaNVQuanLy;


          
                // 6️⃣ Cập nhật thông tin tài khoản nếu có
                if (dto.TaiKhoans != null && dto.TaiKhoans.Any())
                {
                    var tkDto = dto.TaiKhoans.First();
                    var taiKhoan = nhanVien.Taikhoans.FirstOrDefault();

                    if (taiKhoan != null)
                    {
                        taiKhoan.Tendn = tkDto.TenDangNhap;

                        // ✅ Chỉ hash nếu người dùng nhập mật khẩu mới
                        if (!string.IsNullOrWhiteSpace(tkDto.MatKhau))
                        {
                            taiKhoan.Matkhau = HashPassword(tkDto.MatKhau);
                        }
                        // nếu tkDto.MatKhau trống, giữ nguyên mật khẩu cũ
                    }
                    else
                    {
                        nhanVien.Taikhoans.Add(new Taikhoan
                        {
                            Tendn = tkDto.TenDangNhap,
                            Matkhau = !string.IsNullOrWhiteSpace(tkDto.MatKhau) ? HashPassword(tkDto.MatKhau) : "", // hoặc null
                            Ngaytao = DateTime.Now,
                            Manv = nhanVien.Manv
                        });
                    }
                }




                // 7️⃣ Lưu thay đổi
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cập nhật thông tin nhân viên thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }


        // ✅ API: Lấy nhân viên theo mã đơn vị
        [HttpGet("TheoDonVi/{maDonVi}")]
        public async Task<ActionResult<IEnumerable<NhanVienDto>>> GetNhanVienTheoDonVi(string maDonVi)
        {
            var danhSachNhanVien = await _context.Nhanviens
                .Where(nv => nv.Madonvi == maDonVi) // lọc theo mã đơn vị
                .Include(nv => nv.MadonviNavigation)
                .Include(nv => nv.MaquyenNavigation)
                .Include(nv => nv.ManvqlNavigation)
                .Include(nv => nv.MaloainvNavigation)
                .Select(nv => new NhanVienDto
                {
                    MaNV = nv.Manv,
                    TenNV = nv.Tennv,
                    GioiTinh = nv.Gioitinh,
                    NgaySinh = nv.Ngaysinh,
                    SDT = nv.Sdt,
                    Email = nv.Email,
                    TenDonVi = nv.MadonviNavigation != null ? nv.MadonviNavigation.Tendonvi : null,
                    TenQuyen = nv.MaquyenNavigation != null ? nv.MaquyenNavigation.Motaquyen : null,
                    TenNguoiQuanLy = nv.ManvqlNavigation != null ? nv.ManvqlNavigation.Tennv : null,
                    TenVaiTro = nv.MaloainvNavigation != null ? nv.MaloainvNavigation.Tenloainv : null,
                    HinhAnh = nv.Hinhanh
                })
                .ToListAsync();

            if (danhSachNhanVien == null || danhSachNhanVien.Count == 0)
                return NotFound(new { message = "Không có dữ liệu nhân viên cho đơn vị này!" });

            return Ok(danhSachNhanVien);
        }
        // ✅ API: Lấy lịch làm việc theo mã nhân viên
        [HttpGet("lichlamviec/{maNV}")]
        public async Task<IActionResult> GetLichLamViecTheoNhanVien(string maNV)
        {
            try
            {
                var lichLam = await (from pc in _context.Bangphancongs
                                     join nv in _context.Nhanviens on pc.Manv equals nv.Manv
                                     join ca in _context.CaLamviecs on pc.Maca equals ca.Maca
                                     join phong in _context.Phongkhams on pc.Maphong equals phong.Maphong
                                     where pc.Manv == maNV
                                     select new LichLamViecDto
                                     {
                                         MaNV = nv.Manv,
                                         TenNV = nv.Tennv,
                                         NgayLamViec = pc.Ngaylam.ToDateTime(TimeOnly.MinValue),
                                         CaLam = ca.Tenca,
                                         MaPhong = phong.Maphong,
                                         GioBatDau = ca.Giobatdau,
                                         GioKetThuc = ca.Gioketthuc
                                     }).ToListAsync();

                if (lichLam == null || !lichLam.Any())
                    return NotFound(new { message = "Không tìm thấy lịch làm việc cho nhân viên này." });

                return Ok(lichLam);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lấy lịch làm việc.", error = ex.Message });
            }
        }
        // ✅ API: Tạo mã nhân viên mới
        [HttpGet("TaoMaMoi")]
        // ✅ API: Tạo mã nhân viên mới
        [HttpGet("TaoMaNhanVienMoi")]
        public async Task<IActionResult> TaoMaNhanVienMoi()
        {
            try
            {
                string newCode = await GenerateNewMaNhanVien();
                return Ok(new { MaNhanVienMoi = newCode });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi tạo mã nhân viên mới.", error = ex.Message });
            }
        }


        // ✅ API: Lấy quyền mặc định khi thêm nhân viên
        [HttpGet("MacDinh")]
        public IActionResult LayQuyenMacDinhKhithemNhanVien()
        {
            // Giả sử quyền mặc định cho nhân viên là "Q005" (thay đổi theo DB)
            var quyenMacDinh = _context.Quyens.FirstOrDefault(q => q.Maquyen == "Q006");
            if (quyenMacDinh == null) return NotFound();
            return Ok(new { quyenMacDinh.Maquyen, quyenMacDinh.Motaquyen });
        }

        // ✅ API: Thêm nhân viên mới
        [HttpPost("ThemNhanVienMoi")]
        public async Task<IActionResult> ThemNhanVienMoi([FromBody] ThemNhanVienDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Dữ liệu gửi lên không hợp lệ!" });

            if (string.IsNullOrEmpty(dto.TenNV) || string.IsNullOrEmpty(dto.GioiTinh))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tên và giới tính nhân viên!" });

            // 🔎 Kiểm tra tên trùng
            var trungTen = await _context.Nhanviens.AnyAsync(nv => nv.Tennv == dto.TenNV);
            if (trungTen)
                return Conflict(new { message = "Tên nhân viên đã tồn tại!" });

            // 🆕 Gọi hàm tạo mã nhân viên mới
            string newMaNV = await GenerateNewMaNhanVien();

            // --- Gán quyền mặc định nếu chưa có ---
            string maQuyen = dto.MaQuyen ?? "Q006"; // ví dụ: Q006 = quyền nhân viên
            string maLoaiNV = dto.MaLoaiNV ?? "LQ001"; // mặc định loại nhân viên tiếp nhận

            var nhanVien = new Nhanvien
            {
                Manv = newMaNV,
                Tennv = dto.TenNV,
                Gioitinh = dto.GioiTinh,
                Ngaysinh = dto.NgaySinh.HasValue ? DateOnly.FromDateTime(dto.NgaySinh.Value) : (DateOnly?)null,
                Sdt = dto.SDT,
                Email = dto.Email,
                Hinhanh = dto.HinhAnh,
                Madonvi = dto.MaDonVi,
                Maquyen = maQuyen,
                Maloainv = maLoaiNV,
                Manvql = dto.MaNVQL
            };

            try
            {
                _context.Nhanviens.Add(nhanVien);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Thêm nhân viên thành công!",
                    data = new
                    {
                        nhanVien.Manv,
                        nhanVien.Tennv,
                        nhanVien.Gioitinh,
                        nhanVien.Ngaysinh,
                        nhanVien.Sdt,
                        nhanVien.Email,
                        nhanVien.Madonvi,
                        nhanVien.Maquyen,
                        nhanVien.Maloainv,
                        nhanVien.Manvql
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi thêm nhân viên.", error = ex.Message });
            }
        }

        // 🧩 Hàm sinh mã nhân viên mới
        private async Task<string> GenerateNewMaNhanVien()
        {
            string prefix = "NV";

            var lastNV = await _context.Nhanviens
                .OrderByDescending(nv => nv.Manv)
                .Select(nv => nv.Manv)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastNV))
                return prefix + "001";

            if (int.TryParse(lastNV.Substring(prefix.Length), out int lastNumber))
                return prefix + (lastNumber + 1).ToString("D3");

            return prefix + "001";
        }

        private bool NhanvienExists(string id)
        {
            return _context.Nhanviens.Any(e => e.Manv == id);
        }





        // ✅ API: Tìm kiếm bác sĩ theo Mã BS, Tên, SDT hoặc Email
        [HttpGet("TimKiem")]
        public async Task<IActionResult> TimKiemNhanVien(
     [FromQuery] string? maDonVi,
     [FromQuery] string? maNV,
     [FromQuery] string? tenNV,
     [FromQuery] string? sdt,
     [FromQuery] string? email)
        {
            try
            {
                var query = _context.Nhanviens
                    .Include(nv => nv.MadonviNavigation)
                    .Include(nv => nv.MaquyenNavigation)
                    .Include(nv => nv.ManvqlNavigation)
                    .AsQueryable();

                // ✅ Lọc theo khoa trước tiên
                if (!string.IsNullOrEmpty(maDonVi))
                    query = query.Where(nv => nv.Madonvi == maDonVi);

                // Lọc theo các tiêu chí khác
                if (!string.IsNullOrEmpty(maNV))
                    query = query.Where(nv => nv.Manv.Contains(maNV));

                if (!string.IsNullOrEmpty(tenNV))
                    query = query.Where(nv => nv.Tennv.Contains(tenNV));

                if (!string.IsNullOrEmpty(sdt))
                    query = query.Where(nv => nv.Sdt.Contains(sdt));

                if (!string.IsNullOrEmpty(email))
                    query = query.Where(nv => nv.Email.Contains(email));

                var ketQua = await query
                    .Select(nv => new NhanVienDto
                    {
                        MaNV = nv.Manv,
                        TenNV = nv.Tennv,
                        GioiTinh = nv.Gioitinh,
                        NgaySinh = nv.Ngaysinh,
                        SDT = nv.Sdt,
                        Email = nv.Email,
                        MaDonVi = nv.Madonvi,
                        TenDonVi = nv.MadonviNavigation != null ? nv.MadonviNavigation.Tendonvi : null,
                        TenQuyen = nv.MaquyenNavigation != null ? nv.MaquyenNavigation.Motaquyen : null,
                        TenNguoiQuanLy = nv.ManvqlNavigation != null ? nv.ManvqlNavigation.Manvql : null,
                        HinhAnh = nv.Hinhanh
                    })
                    .ToListAsync();

                if (!ketQua.Any())
                    return NotFound(new { message = "Không tìm thấy bác sĩ phù hợp!" });

                return Ok(ketQua);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi tìm kiếm bác sĩ.", error = ex.Message });
            }
        }


        [HttpGet("TatCa")]
        public async Task<IActionResult> LayTatCaNhanVien()
        {
            try
            {
                var ds = await _context.Nhanviens
                    .Include(nv => nv.MadonviNavigation)   // Đơn vị
                    .Include(nv => nv.MaquyenNavigation)   // Quyền
                    .Include(nv => nv.ManvqlNavigation)    // Người quản lý
                    .Include(nv => nv.MaloainvNavigation)  // Loại nhân viên
                    .Select(nv => new NhanVienDto
                    {
                        MaNV = nv.Manv,
                        TenNV = nv.Tennv ?? "",
                        GioiTinh = nv.Gioitinh ?? "",
                        // NgaySinh = nv.Ngaysinh.HasValue ? nv.Ngaysinh.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                        NgaySinh = nv.Ngaysinh,
                        SDT = nv.Sdt ?? "",
                        Email = nv.Email ?? "",
                        TenDonVi = nv.MadonviNavigation != null ? nv.MadonviNavigation.Tendonvi : "",
                        TenQuyen = nv.MaquyenNavigation != null ? nv.MaquyenNavigation.Motaquyen : "",
                        TenNguoiQuanLy = nv.ManvqlNavigation != null ? nv.ManvqlNavigation.Tennv : "",
                        TenVaiTro = nv.MaloainvNavigation != null ? nv.MaloainvNavigation.Tenloainv : "",
                        HinhAnh = nv.Hinhanh ?? ""
                        //ImageObject = null
                    })
                    .ToListAsync();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi lấy danh sách nhân viên: " + ex.Message });
            }
        }
        [HttpGet("TimKiem_NV")]
        public async Task<IActionResult> TimKiemNhanVien([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(new List<object>()); // Nếu không nhập thì trả về danh sách rỗng

            keyword = keyword.Trim();

            var ds = await _context.Nhanviens
                .Include(nv => nv.MadonviNavigation)
                .Include(nv => nv.MaquyenNavigation)
                .Include(nv => nv.ManvqlNavigation)
                .Include(nv => nv.MaloainvNavigation) // ✅ nếu muốn lấy vai trò
                .Where(nv => nv.Manv.Contains(keyword) || nv.Tennv.Contains(keyword))
                .Select(nv => new NhanVienDto
                {
                    MaNV = nv.Manv,
                    TenNV = nv.Tennv ?? "",
                    GioiTinh = nv.Gioitinh ?? "",
                    //NgaySinh = nv.Ngaysinh.HasValue
                    //    ? new DateTime(nv.Ngaysinh.Value.Year, nv.Ngaysinh.Value.Month, nv.Ngaysinh.Value.Day)
                    //    : (DateTime?)null,
                    NgaySinh = nv.Ngaysinh,
                    SDT = nv.Sdt ?? "",
                    Email = nv.Email ?? "",
                    TenDonVi = nv.MadonviNavigation != null ? nv.MadonviNavigation.Tendonvi : "",
                    TenQuyen = nv.MaquyenNavigation != null ? nv.MaquyenNavigation.Motaquyen : "",
                    TenNguoiQuanLy = nv.ManvqlNavigation != null ? nv.ManvqlNavigation.Tennv : "",
                    TenVaiTro = nv.MaloainvNavigation != null ? nv.MaloainvNavigation.Tenloainv : "", // ✅
                    HinhAnh = nv.Hinhanh ?? "",
                    //ImageObject = null
                })
                .ToListAsync();

            return Ok(ds);
        }
        [HttpGet("TatCa/DonVi/NhanVien")]
        public async Task<IActionResult> LayTatCaDonViNhanVien()
        {
            var ds = await _context.Donvis
                .Where(d => string.Compare(d.Madonvi, "DVI018") >= 0 && string.Compare(d.Madonvi, "DVI021") <= 0)
                .OrderBy(d => d.Madonvi)
                .Select(d => new { d.Madonvi, d.Tendonvi })
                .ToListAsync();

            return Ok(ds);
        }

        [HttpGet("TheoNgayVaDonVi")]
        public async Task<IActionResult> LayNhanVienTheoNgayVaDonVi([FromQuery] DateTime? ngay, [FromQuery] string? tenDonVi)
        {
            try
            {
                if (tenDonVi == "Tất cả")
                    tenDonVi = null; // ✅ nếu chọn tất cả thì bỏ điều kiện lọc đơn vị

                var query = _context.Bangphancongs
                    .Include(bp => bp.ManvNavigation)
                        .ThenInclude(nv => nv.MadonviNavigation)
                    .Include(bp => bp.ManvNavigation)
                        .ThenInclude(nv => nv.MaquyenNavigation)
                    .Include(bp => bp.ManvNavigation)
                        .ThenInclude(nv => nv.ManvqlNavigation)
                    .AsQueryable();

                // Lọc theo ngày nếu có
                if (ngay.HasValue)
                    query = query.Where(bp => bp.Ngaylam == DateOnly.FromDateTime(ngay.Value));

                var dsPhanCong = await query.ToListAsync();

                var ds = dsPhanCong
                    .Where(bp => bp.ManvNavigation != null &&
                                 (string.IsNullOrEmpty(tenDonVi) || bp.ManvNavigation.MadonviNavigation.Tendonvi == tenDonVi))
                    .Select(bp => new NhanVienDto
                    {
                        MaNV = bp.ManvNavigation.Manv,
                        TenNV = bp.ManvNavigation.Tennv ?? "",
                        GioiTinh = bp.ManvNavigation.Gioitinh ?? "",
                        //NgaySinh = bp.ManvNavigation.Ngaysinh.HasValue
                        //    ? bp.ManvNavigation.Ngaysinh.Value.ToDateTime(TimeOnly.MinValue)
                        //    : (DateTime?)null,
                        NgaySinh = bp.ManvNavigation.Ngaysinh,  // ✅ đã là DateOnly?


                        SDT = bp.ManvNavigation.Sdt ?? "",
                        Email = bp.ManvNavigation.Email ?? "",
                        TenDonVi = bp.ManvNavigation.MadonviNavigation?.Tendonvi ?? "",
                        TenQuyen = bp.ManvNavigation.MaquyenNavigation?.Motaquyen ?? "",
                        TenNguoiQuanLy = bp.ManvNavigation.ManvqlNavigation?.Tennv ?? "",
                        HinhAnh = bp.ManvNavigation.Hinhanh ?? ""
                        //ImageObject = null
                    })
                    .ToList();

                return Ok(ds);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi lấy danh sách nhân viên: " + ex.Message });
            }
        }
    }
}
