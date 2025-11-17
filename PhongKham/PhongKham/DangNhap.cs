using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhongKham.ApiServices;
using PhongKham.Models;
//using System.Text.Json;
using Newtonsoft.Json;
namespace PhongKham
{
    public partial class DangNhap : Form
    {
        private readonly ApiDangNhap _apiDangNhap = new ApiDangNhap();
        public DangNhap()
        {
            InitializeComponent();
        }

        private void llbQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormQuenMatKhau quenMatKhauForm = new FormQuenMatKhau();
            quenMatKhauForm.Show();
            this.Hide();
        }

        private async void guna2BtnDangNhap_Click(object sender, EventArgs e)
        {
            string username = guna2TxtTaiKhoan.Text.Trim();
            string password = guna2TxtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔹 Gọi API đăng nhập thật
                var result = await _apiDangNhap.DangNhapAsync(username, password);

                if (result == null)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu, hoặc API không phản hồi!",
                                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 🔹 Nếu đăng nhập thành công
                MessageBox.Show($"Xin chào {result.HoTen}!\nVai trò: {result.VaiTro}",
                    "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form nextForm = null;

                switch (result.VaiTro)
                {
                    case "Admin":
                        nextForm = new TrangChuAdmin(result);
                        break;

                    case "Giám đốc":
                        nextForm = new FormBanGiamDoc(result);
                        break;

                    case "Trưởng khoa":
                        nextForm = new TrangChuTruongKhoa(result);
                        break;

                    case "Bác sĩ":
                        nextForm = new FormBacSi(result);
                        break;
                    case "Nhân viên quản lý":
                        // ✅ Phân loại nhân viên quản lý theo LoaiQuanLy (hoặc LoaiNhanVien nếu API đã có)
                        switch (result.LoaiNhanVien)
                        {
                            case "Nhân viên tiếp nhận":
                                nextForm = new FormNhanVienQuanLyTiepNhan(result);
                                break;

                            case "Nhân viên dịch vụ":
                                nextForm = new FormNhanVienQuanLyDichVu(result);
                                break;

                            case "Nhân viên thu ngân":
                                nextForm = new FormNhanVienQuanLyThuNgan(result);
                                break;

                            case "Nhân viên cấp thuốc":
                                nextForm = new FormNhanVienQuanLyCapPhatThuoc(result);
                                break;

                            default:
                                MessageBox.Show($"Loại nhân viên quản lý '{result.LoaiNhanVien}' chưa được hỗ trợ.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                        }
                        break;

                    case "Nhân viên":
                        // ✅ Phân nhánh theo loại nhân viên từ DB
                        switch (result.LoaiNhanVien)
                        {
                            case "Nhân viên tiếp nhận":
                                nextForm = new FormNhanVienTiepNhan(result);
                                break;

                            case "Nhân viên dịch vụ":
                                nextForm = new FormNhanVienDichVu(result);
                                break;

                            case "Nhân viên thu ngân":
                                nextForm = new FormNhanVienThuNgan(result);
                                break;

                            case "Nhân viên cấp thuốc":
                                nextForm = new FormNhanVienCapPhatThuoc(result);
                                break;

                            default:
                                MessageBox.Show($"Loại nhân viên '{result.LoaiNhanVien}' chưa được hỗ trợ.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                               // nextForm = new FormNhanVien(result);
                                break;
                        }
                        break;

                    default:
                        MessageBox.Show("Không xác định được vai trò người dùng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        guna2BtnDangNhap.Enabled = true;
                        return;
                }


                if (nextForm == null)
                {
                    MessageBox.Show("Vai trò không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                nextForm.Show();
                this.Hide();

            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Không thể kết nối tới server! Vui lòng kiểm tra API đang chạy.",
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đăng nhập: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }
    }
    
}
