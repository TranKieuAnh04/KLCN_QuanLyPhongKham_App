using Microsoft.AspNetCore.Mvc;
using PhongKhamAPI.Models;
using PhongKhamAPI.Dtos;
using PhongKhamAPI.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using static PhongKhamAPI.Dtos.ForgotPasswordDtos;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DA_QL_PHONGKHAM_FULLContext _context;

        public AuthController(DA_QL_PHONGKHAM_FULLContext context)
        {
            _context = context;
        }
        //[HttpPost("DangNhap")]
        //public IActionResult DangNhap([FromBody] DangNhapRequest request)
        //{
        //    // Hash mật khẩu người dùng nhập
        //    string hashedPassword = HashPassword(request.MatKhau);

        //    // Tìm tài khoản trong DB với mật khẩu đã hash
        //    var user = _context.Taikhoans
        //        .FirstOrDefault(u => u.Tendn == request.TenDangNhap && u.Matkhau == hashedPassword);

        //    if (user == null)
        //        return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });

        //    // Lấy thông tin quyền
        //    var quyen = _context.Quyens.FirstOrDefault(q => q.Maquyen == user.Maquyen);

        //    // Lấy họ tên theo loại người dùng
        //    string hoTen = "Admin"; // Mặc định
        //    string maNguoiDung = null;

        //    if (!string.IsNullOrEmpty(user.Mabs))
        //    {
        //        var bacSi = _context.Bacsis.FirstOrDefault(b => b.Mabs == user.Mabs);
        //        hoTen = bacSi?.Tenbs ?? "Bác sĩ";
        //        maNguoiDung = user.Mabs;
        //    }
        //    else if (!string.IsNullOrEmpty(user.Manv))
        //    {
        //        var nhanVien = _context.Nhanviens.FirstOrDefault(nv => nv.Manv == user.Manv);
        //        hoTen = nhanVien?.Tennv ?? "Nhân viên";
        //        maNguoiDung = user.Manv;
        //    }
        //    else
        //    {
        //        maNguoiDung = user.Matk; // Admin
        //    }

        //    // Tạo đối tượng phản hồi
        //    var response = new DangNhapResponse
        //    {
        //        MaNguoiDung = maNguoiDung,
        //        TenDangNhap = user.Tendn,
        //        VaiTro = quyen?.Motaquyen ?? "Không xác định",
        //        HoTen = hoTen
        //    };

        //    return Ok(response);
        //}
        [HttpPost("DangNhap")]
        public IActionResult DangNhap([FromBody] DangNhapRequest request)
        {
            // 1️⃣ Hash mật khẩu người dùng nhập
            string hashedPassword = HashPassword(request.MatKhau);

            // 2️⃣ Tìm tài khoản theo tên đăng nhập và mật khẩu hash
            var user = _context.Taikhoans
                .FirstOrDefault(u => u.Tendn == request.TenDangNhap && u.Matkhau == hashedPassword);

            if (user == null)
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });

            // 3️⃣ Lấy quyền
            var quyen = _context.Quyens.FirstOrDefault(q => q.Maquyen == user.Maquyen);

            // 4️⃣ Khởi tạo các biến
            string hoTen = "Admin";
            string maNguoiDung = null;
            string loaiNhanVien = null;
            string maDonVi = null;
            string tenDonVi = null;

            // 5️⃣ Xác định loại người dùng và đơn vị
            if (!string.IsNullOrEmpty(user.Mabs)) // Bác sĩ
            {
                var bacSi = _context.Bacsis
                    .Include(b => b.MadonviNavigation)
                    .FirstOrDefault(b => b.Mabs == user.Mabs);

                hoTen = bacSi?.Tenbs ?? "Bác sĩ";
                maNguoiDung = user.Mabs;

                maDonVi = bacSi?.Madonvi;
                tenDonVi = bacSi?.MadonviNavigation?.Tendonvi;
            }
            else if (!string.IsNullOrEmpty(user.Manv)) // Nhân viên
            {
                var nhanVien = (from nv in _context.Nhanviens
                                join lnv in _context.Loainhanviens
                                on nv.Maloainv equals lnv.Maloainv into tmp
                                from lnv in tmp.DefaultIfEmpty()
                                join dv in _context.Donvis
                                on nv.Madonvi equals dv.Madonvi into tmp2
                                from dv in tmp2.DefaultIfEmpty()
                                where nv.Manv == user.Manv
                                select new
                                {
                                    nv.Tennv,
                                    Loai = lnv.Tenloainv,
                                    nv.Madonvi,
                                    TenDonVi = dv.Tendonvi
                                }).FirstOrDefault();

                hoTen = nhanVien?.Tennv ?? "Nhân viên";
                loaiNhanVien = nhanVien?.Loai ?? "Không rõ loại";
                maNguoiDung = user.Manv;

                maDonVi = nhanVien?.Madonvi;
                tenDonVi = nhanVien?.TenDonVi;
            }
            else // Admin/Giám đốc
            {
                maNguoiDung = user.Matk;
                maDonVi = null;
                tenDonVi = null;
            }

            // 6️⃣ Tạo response đầy đủ
            var response = new DangNhapResponse
            {
                MaNguoiDung = maNguoiDung,
                TenDangNhap = user.Tendn,
                VaiTro = quyen?.Motaquyen ?? "Không xác định",
                HoTen = hoTen,
                LoaiNhanVien = loaiNhanVien,
                MaDonVi = maDonVi,       // ✅ Thêm đơn vị
                TenDonVi = tenDonVi      // ✅ Thêm tên đơn vị
            };

            return Ok(response);
        }


        private void SendResetCodeEmail(string toEmail, string code)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress("anhhieumaithuc@gmail.com", "Phòng Khám Đa Khoa HTP");
                mail.To.Add(toEmail);
                mail.Subject = "🔒 Mã xác nhận đặt lại mật khẩu";

                string htmlBody = $@"
        <html>
        <head>
            <meta charset='UTF-8'>
            <style>
                body {{
                    font-family: Arial, sans-serif;
                    background-color: #f4f6f9;
                    margin: 0;
                    padding: 0;
                }}
                .container {{
                    max-width: 600px;
                    margin: 40px auto;
                    background: #ffffff;
                    border-radius: 10px;
                    box-shadow: 0 2px 8px rgba(0,0,0,0.1);
                    overflow: hidden;
                }}
                .header {{
                    background-color: #007bff;
                    color: white;
                    text-align: center;
                    padding: 20px;
                }}
                .header img {{
                    width: 80px;
                    height: auto;
                    display: block;
                    margin: 0 auto 10px auto;
                }}
                .header h1 {{
                    margin: 0;
                    font-size: 22px;
                    font-weight: bold;
                }}
                .content {{
                    padding: 30px;
                    color: #333;
                }}
                .code-box {{
                    background-color: #f2f7ff;
                    border: 2px dashed #007bff;
                    border-radius: 8px;
                    text-align: center;
                    padding: 15px;
                    font-size: 28px;
                    letter-spacing: 4px;
                    color: #007bff;
                    font-weight: bold;
                    margin: 20px 0;
                }}
                .footer {{
                    background-color: #f4f6f9;
                    text-align: center;
                    color: #777;
                    font-size: 13px;
                    padding: 15px;
                }}
                .footer a {{
                    color: #007bff;
                    text-decoration: none;
                }}
            </style>
        </head>
        <body>
            <div class='container'>
                <div class='header'>
                    <!-- 🏥 Thay link ảnh logo tại đây -->
                    <img src='https://ibb.co/TD5c2Ghg' alt='Logo Phòng Khám' />
                    <h1>Phòng Khám Đa Khoa HTP</h1>
                </div>
                <div class='content'>
                    <p>Xin chào,</p>
                    <p>Bạn vừa yêu cầu <b>đặt lại mật khẩu</b> cho tài khoản tại <b>Phòng Khám Đa Khoa HTP</b>.</p>
                    <p>Vui lòng sử dụng mã xác nhận dưới đây để tiếp tục quá trình:</p>
                    <div class='code-box'>{code}</div>
                    <p>Mã này có hiệu lực trong <b>10 phút</b>. Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này.</p>
                    <p>Trân trọng,<br>Đội ngũ hỗ trợ Phòng Khám Đa Khoa HTP</p>
                </div>
                <div class='footer'>
                    © 2025 Phòng Khám Đa Khoa HTP. Mọi quyền được bảo lưu.<br>
                    <a href='https://phongkhamhtp.vn'>Trang chủ</a> |
                    <a href='https://phongkhamhtp.vn/lien-he'>Liên hệ hỗ trợ</a>
                </div>
            </div>
        </body>
        </html>";

                mail.IsBodyHtml = true;
                mail.Body = htmlBody;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("anhhieumaithuc@gmail.com", "wovhsiylekpypvoj"); // App Password
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }


        [HttpPost("send-reset-code")]
        public IActionResult SendResetCode([FromBody] SendCodeRequest req)
        {
            var bacSi = _context.Bacsis.FirstOrDefault(b => b.Email == req.Email);
            var nhanVien = _context.Nhanviens.FirstOrDefault(nv => nv.Email == req.Email);

            if (bacSi == null && nhanVien == null)
                return BadRequest(new { success = false, message = "Email không tồn tại trong hệ thống!" });

            Taikhoan taiKhoan = null;
            if (bacSi != null)
                taiKhoan = _context.Taikhoans.FirstOrDefault(tk => tk.Mabs == bacSi.Mabs);
            else if (nhanVien != null)
                taiKhoan = _context.Taikhoans.FirstOrDefault(tk => tk.Manv == nhanVien.Manv);

            if (taiKhoan == null)
                return BadRequest(new { success = false, message = "Không tìm thấy tài khoản tương ứng!" });

            // Tạo mã 6 chữ số
            var code = new Random().Next(100000, 999999).ToString();
            taiKhoan.ResetCode = code;
            taiKhoan.ResetExpiry = DateTime.Now.AddMinutes(10);
            _context.SaveChanges();

            try
            {
                SendResetCodeEmail(req.Email, code);
                return Ok(new { success = true, message = "Đã gửi mã xác nhận đến email." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = "Lỗi khi gửi email: " + ex.Message });
            }
        }

        [HttpPost("verify-reset-code")]
        public IActionResult VerifyResetCode([FromBody] VerifyCodeRequest req)
        {
            var bacSi = _context.Bacsis.FirstOrDefault(b => b.Email == req.Email);
            var nhanVien = _context.Nhanviens.FirstOrDefault(nv => nv.Email == req.Email);

            if (bacSi == null && nhanVien == null)
                return BadRequest(new { success = false, message = "Email không tồn tại!" });

            Taikhoan taiKhoan = null;
            if (bacSi != null)
                taiKhoan = _context.Taikhoans.FirstOrDefault(tk => tk.Mabs == bacSi.Mabs);
            else if (nhanVien != null)
                taiKhoan = _context.Taikhoans.FirstOrDefault(tk => tk.Manv == nhanVien.Manv);

            if (taiKhoan == null)
                return BadRequest(new { success = false, message = "Không tìm thấy tài khoản!" });

            if (taiKhoan.ResetCode != req.Code)
                return BadRequest(new { success = false, message = "Mã xác nhận sai!" });

            if (taiKhoan.ResetExpiry < DateTime.Now)
                return BadRequest(new { success = false, message = "Mã đã hết hạn!" });

            return Ok(new { success = true, message = "Xác nhận thành công!" });
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequest req)
        {
            var bacSi = _context.Bacsis.FirstOrDefault(b => b.Email == req.Email);
            var nhanVien = _context.Nhanviens.FirstOrDefault(nv => nv.Email == req.Email);

            if (bacSi == null && nhanVien == null)
                return BadRequest(new { success = false, message = "Email không tồn tại!" });

            Taikhoan taiKhoan = null;
            if (bacSi != null)
                taiKhoan = _context.Taikhoans.FirstOrDefault(tk => tk.Mabs == bacSi.Mabs);
            else if (nhanVien != null)
                taiKhoan = _context.Taikhoans.FirstOrDefault(tk => tk.Manv == nhanVien.Manv);

            if (taiKhoan == null)
                return BadRequest(new { success = false, message = "Không tìm thấy tài khoản tương ứng!" });

            // Cập nhật mật khẩu mới (hash)
            taiKhoan.Matkhau = HashPassword(req.NewPassword);
            taiKhoan.ResetCode = null;
            taiKhoan.ResetExpiry = null;
            _context.SaveChanges();

            return Ok(new { success = true, message = "Đặt lại mật khẩu thành công!" });
        }
    }
}
