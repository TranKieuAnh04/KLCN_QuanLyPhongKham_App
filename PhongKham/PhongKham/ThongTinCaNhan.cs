using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class ThongTinCaNhan : Form
    {
        private string _maDonVi;
        private string _maQuyen;
        private string _maQuanLy;

        private readonly DangNhapResponse _nguoiDung;  // Lưu người đăng nhập
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        public ThongTinCaNhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        // 🟩 Hàm khóa/mở các textbox và nút
        private void SetReadOnlyState(bool isReadOnly)
        {
            //txtHoten.ReadOnly = isReadOnly;
            //txtEmail.ReadOnly = isReadOnly;
            //txtSDT.ReadOnly = isReadOnly;
            //txtTenDN.ReadOnly = isReadOnly;
            //txtMatKhau.ReadOnly = isReadOnly;
            //cboGioiTinh.Enabled = !isReadOnly;
            //dtpNgaysinh.Enabled = !isReadOnly;

            //btnSua.Enabled = isReadOnly;
            //btnLuuTT.Enabled = !isReadOnly;
        }
        private async Task LoadThongTinCaNhanAsync()
        {
            //try
            //{
            //    if (_nguoiDung == null || string.IsNullOrEmpty(_nguoiDung.MaNguoiDung))
            //    {
            //        MessageBox.Show("Không tìm thấy thông tin người dùng đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    var nhanVien = await _apiNhanVien.LayNhanVienTheoMaAsync(_nguoiDung.MaNguoiDung);

            //    if (nhanVien == null)
            //    {
            //        MessageBox.Show("Không tìm thấy thông tin nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        return;
            //    }

            //    txtMaSo.Text = nhanVien.MaNV;
            //    txtHoten.Text = nhanVien.TenNV;
            //    dtpNgaysinh.Value = nhanVien.NgaySinh ?? DateTime.Now;
            //    cboGioiTinh.Text = nhanVien.GioiTinh;
            //    txtSDT.Text = nhanVien.SDT;
            //    txtEmail.Text = nhanVien.Email;
            //    txtQuyen.Text = nhanVien.TenQuyen;
            //    txtDonVi.Text = nhanVien.TenDonVi;
            //    txtNguoiQuanLy.Text = nhanVien.TenNVQuanLy;
            //    _maDonVi = nhanVien.MaDonVi;
            //    _maQuyen = nhanVien.MaQuyen;
            //    _maQuanLy = nhanVien.MaNVQuanLy;


            //    if (nhanVien.TaiKhoans != null && nhanVien.TaiKhoans.Any())
            //    {
            //        var tk = nhanVien.TaiKhoans.First();
            //        txtTenDN.Text = tk.TenDangNhap;
            //        txtMatKhau.Text = tk.MatKhau;
            //        dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
            //    }

            //    // 🔒 Sau khi load xong thì để readonly
            //    SetReadOnlyState(true);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi tải thông tin cá nhân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }
        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private async  void ThongTinCaNhan_Load(object sender, EventArgs e)
        {
            //cboGioiTinh.Items.Clear();
            //cboGioiTinh.Items.Add("Nam");
            //cboGioiTinh.Items.Add("Nữ");
            //cboGioiTinh.Items.Add("Khác");

            //txtMatKhau.UseSystemPasswordChar = true;

            //_ = LoadThongTinCaNhanAsync();
            //await LoadThongTinCaNhanAsync();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            //SetReadOnlyState(false);
        }

        private async void btnLuuTT_Click(object sender, EventArgs e)
        {
    //        try
    //        {
    //            var dto = new NhanVienChiTietDto
    //            {
    //                MaNV = txtMaSo.Text,
    //                TenNV = txtHoten.Text,
    //                GioiTinh = cboGioiTinh.Text,
    //                NgaySinh = dtpNgaysinh.Value,
    //                SDT = txtSDT.Text,
    //                Email = txtEmail.Text,
    //                MaDonVi = _maDonVi,
    //                TenDonVi = txtDonVi.Text,          // ← thêm
    //                MaQuyen = _maQuyen,
    //                TenQuyen = txtQuyen.Text,          // ← thêm
    //                MaNVQuanLy = _maQuanLy,
    //                TenNVQuanLy = txtNguoiQuanLy.Text, // ← thêm

    //                TaiKhoans = new List<TaiKhoanDto>
    //{
    //    new TaiKhoanDto
    //    {
    //        TenDangNhap = txtTenDN.Text,
    //        MatKhau = txtMatKhau.Text
    //    }
    //}
    //            };


    //            // 2️⃣ In DTO gửi đi để debug
    //            Console.WriteLine("=== DTO Gửi Đi ===");
    //            Console.WriteLine(JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));

    //            // 3️⃣ Gọi API cập nhật
    //            bool result = await _apiNhanVien.CapNhatThongTinNhanVienAsync(dto);

    //            // 4️⃣ Thông báo kết quả ban đầu
    //            if (!result)
    //            {
    //                MessageBox.Show("❌ Cập nhật thất bại. Xem console để kiểm tra chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //                return;
    //            }

    //            // 5️⃣ Load lại thông tin nhân viên sau khi cập nhật
    //            var nhanVienMoi = await _apiNhanVien.LayNhanVienTheoMaAsync(dto.MaNV);

    //            // 6️⃣ In ra dữ liệu load lại để debug
    //            Console.WriteLine("=== DTO Load Lại ===");
    //            Console.WriteLine(JsonSerializer.Serialize(nhanVienMoi, new JsonSerializerOptions { WriteIndented = true }));

    //            // 7️⃣ Cập nhật giao diện với dữ liệu load lại
    //            if (nhanVienMoi != null)
    //            {
    //                txtMaSo.Text = nhanVienMoi.MaNV;
    //                txtHoten.Text = nhanVienMoi.TenNV;
    //                dtpNgaysinh.Value = nhanVienMoi.NgaySinh ?? DateTime.Now;
    //                cboGioiTinh.Text = nhanVienMoi.GioiTinh;
    //                txtSDT.Text = nhanVienMoi.SDT;
    //                txtEmail.Text = nhanVienMoi.Email;
    //                txtQuyen.Text = nhanVienMoi.TenQuyen;
    //                txtDonVi.Text = nhanVienMoi.TenDonVi;
    //                txtNguoiQuanLy.Text = nhanVienMoi.TenNVQuanLy;
    //                _maDonVi = nhanVienMoi.MaDonVi;
    //                _maQuyen = nhanVienMoi.MaQuyen;
    //                _maQuanLy = nhanVienMoi.MaNVQuanLy;

    //                if (nhanVienMoi.TaiKhoans != null && nhanVienMoi.TaiKhoans.Any())
    //                {
    //                    var tk = nhanVienMoi.TaiKhoans.First();
    //                    txtTenDN.Text = tk.TenDangNhap;
    //                    txtMatKhau.Text = tk.MatKhau;
    //                    dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
    //                }
    //            }

    //            // 8️⃣ Khóa các textbox sau khi lưu
    //            SetReadOnlyState(true);

    //            MessageBox.Show("✅ Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show($"Lỗi khi lưu thông tin: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //        }
        }
    }
    
}
