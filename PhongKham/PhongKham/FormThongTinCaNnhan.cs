using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Drawing;
using System.IO;
namespace PhongKham
{
    public partial class FormThongTinCaNnhan : Form
    {
        private string _maDonVi;
        private string _maQuyen;
        private string _maQuanLy;
        private string _maVaiTro;
        private string _matKhauCu = "";
        private readonly DangNhapResponse _nguoiDung;  // Lưu người đăng nhập
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private readonly ApiBacSi _apiBacSi = new ApiBacSi();

        public FormThongTinCaNnhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        private void SetReadOnlyState(bool isReadOnly)
        {
            // Các trường được phép sửa
            txtHoten.ReadOnly = isReadOnly;
            txtEmail.ReadOnly = isReadOnly;
            txtSDT.ReadOnly = isReadOnly;
            txtMatKhau.ReadOnly = isReadOnly;
            dtpNgaysinh.Enabled = !isReadOnly;
            cboGioiTinh.Enabled = !isReadOnly;

            // Các trường khác luôn readonly
            txtTenDN.ReadOnly = true;
            txtDonVi.ReadOnly = true;
            txtNguoiQuanLy.ReadOnly = true;
            txtVaiTro.ReadOnly = true;
            txtQuyen.ReadOnly = true;

            // Nút điều khiển
            btnSua.Enabled = isReadOnly;
            btnLuuTT.Enabled = !isReadOnly;
        }

        //private async Task LoadThongTinCaNhanAsync()
        //{
        //    try
        //    {
        //        if (_nguoiDung == null || string.IsNullOrEmpty(_nguoiDung.MaNguoiDung))
        //        {
        //            MessageBox.Show("Không tìm thấy thông tin người dùng đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        // ✅ Nhận diện loại tài khoản dựa theo mã
        //        string ma = _nguoiDung.MaNguoiDung;

        //        if (ma.StartsWith("BS")) // ===> Bác sĩ
        //        {
        //            var bacSi = await _apiBacSi.LayBacSiTheoMaAsync(ma);

        //            if (bacSi == null)
        //            {
        //                MessageBox.Show("Không tìm thấy thông tin bác sĩ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                return;
        //            }

        //            // Gán dữ liệu bác sĩ
        //            txtMaSo.Text = bacSi.MaBS;
        //            txtHoten.Text = bacSi.TenBS;
        //            dtpNgaysinh.Value = bacSi.NgaySinh ?? DateTime.Now;
        //            cboGioiTinh.Text = bacSi.GioiTinh;
        //            txtSDT.Text = bacSi.SDT;
        //            txtEmail.Text = bacSi.Email;
        //            txtDonVi.Text = bacSi.TenDonVi;
        //            txtQuyen.Text = bacSi.TenQuyen;
        //            txtNguoiQuanLy.Text = bacSi.TenTruongKhoa ?? "Không có";
        //            txtVaiTro.Text = "Bác sĩ";

        //            _maDonVi = bacSi.MaDonVi;
        //            _maQuyen = bacSi.MaQuyen;
        //            _maQuanLy = bacSi.MaTruongKhoa;

        //            if (bacSi.TaiKhoans != null && bacSi.TaiKhoans.Any())
        //            {
        //                var tk = bacSi.TaiKhoans.First();
        //                txtTenDN.Text = tk.TenDangNhap;
        //                txtMatKhau.Text = tk.MatKhau;
        //                dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
        //            }
        //            LoadAvatar(bacSi.MaBS, "BS");
        //            SetReadOnlyState(true);
        //            return;
        //        }
        //        else
        //        {
        //            // ===> Nếu không phải BS thì coi là nhân viên
        //            var nhanVien = await _apiNhanVien.LayNhanVienTheoMaAsync(ma);
        //            if (nhanVien == null)
        //            {
        //                MessageBox.Show("Không tìm thấy thông tin nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                return;
        //            }

        //            // Gán dữ liệu nhân viên
        //            txtMaSo.Text = nhanVien.MaNV;
        //            txtHoten.Text = nhanVien.TenNV;
        //            dtpNgaysinh.Value = nhanVien.NgaySinh ?? DateTime.Now;
        //            cboGioiTinh.Text = nhanVien.GioiTinh;
        //            txtSDT.Text = nhanVien.SDT;
        //            txtEmail.Text = nhanVien.Email;
        //            txtQuyen.Text = nhanVien.TenQuyen;
        //            txtDonVi.Text = nhanVien.TenDonVi;
        //            txtNguoiQuanLy.Text = nhanVien.TenNVQuanLy;
        //            txtVaiTro.Text = nhanVien.LoaiNhanVien;

        //            _maDonVi = nhanVien.MaDonVi;
        //            _maQuyen = nhanVien.MaQuyen;
        //            _maVaiTro = nhanVien.MaLoaiNhanVien;
        //            _maQuanLy = nhanVien.MaNVQuanLy;

        //            if (nhanVien.TaiKhoans != null && nhanVien.TaiKhoans.Any())
        //            {
        //                var tk = nhanVien.TaiKhoans.First();
        //                txtTenDN.Text = tk.TenDangNhap;
        //                txtMatKhau.Text = tk.MatKhau;
        //                dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
        //            }
        //            LoadAvatar(nhanVien.MaNV, "NV");
        //            SetReadOnlyState(true);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Lỗi khi tải thông tin cá nhân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private async Task LoadThongTinCaNhanAsync()
        {
            try
            {
                if (_nguoiDung == null || string.IsNullOrEmpty(_nguoiDung.MaNguoiDung))
                {
                    MessageBox.Show("Không tìm thấy thông tin người dùng đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string ma = _nguoiDung.MaNguoiDung;

                if (ma.StartsWith("BS")) // Bác sĩ
                {
                    var bacSi = await _apiBacSi.LayBacSiTheoMaAsync(ma);
                    if (bacSi == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin bác sĩ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    txtMaSo.Text = bacSi.MaBS;
                    txtHoten.Text = bacSi.TenBS;
                    dtpNgaysinh.Value = bacSi.NgaySinh ?? DateTime.Now;
                    cboGioiTinh.Text = bacSi.GioiTinh;
                    txtSDT.Text = bacSi.SDT;
                    txtEmail.Text = bacSi.Email;
                    txtDonVi.Text = bacSi.TenDonVi;
                    txtQuyen.Text = bacSi.TenQuyen;
                    txtNguoiQuanLy.Text = bacSi.TenTruongKhoa ?? "Không có";
                    txtVaiTro.Text = "Bác sĩ";

                    _maDonVi = bacSi.MaDonVi;
                    _maQuyen = bacSi.MaQuyen;
                    _maQuanLy = bacSi.MaTruongKhoa;

                    if (bacSi.TaiKhoans != null && bacSi.TaiKhoans.Any())
                    {
                        var tk = bacSi.TaiKhoans.First();
                        txtTenDN.Text = tk.TenDangNhap;
                        _matKhauCu = tk.MatKhau; // lưu hash cũ
                        txtMatKhau.Text = ""; // không hiển thị hash
                        dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
                    }

                    LoadAvatar(bacSi.MaBS, "BS");
                    SetReadOnlyState(true);
                    return;
                }
                else
                {
                    var nhanVien = await _apiNhanVien.LayNhanVienTheoMaAsync(ma);
                    if (nhanVien == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    txtMaSo.Text = nhanVien.MaNV;
                    txtHoten.Text = nhanVien.TenNV;
                    dtpNgaysinh.Value = nhanVien.NgaySinh ?? DateTime.Now;
                    cboGioiTinh.Text = nhanVien.GioiTinh;
                    txtSDT.Text = nhanVien.SDT;
                    txtEmail.Text = nhanVien.Email;
                    txtQuyen.Text = nhanVien.TenQuyen;
                    txtDonVi.Text = nhanVien.TenDonVi;
                    txtNguoiQuanLy.Text = nhanVien.TenNVQuanLy;
                    txtVaiTro.Text = nhanVien.LoaiNhanVien;

                    _maDonVi = nhanVien.MaDonVi;
                    _maQuyen = nhanVien.MaQuyen;
                    _maVaiTro = nhanVien.MaLoaiNhanVien;
                    _maQuanLy = nhanVien.MaNVQuanLy;

                    if (nhanVien.TaiKhoans != null && nhanVien.TaiKhoans.Any())
                    {
                        var tk = nhanVien.TaiKhoans.First();
                        txtTenDN.Text = tk.TenDangNhap;
                        _matKhauCu = tk.MatKhau; // lưu hash cũ
                        txtMatKhau.Text = ""; // không hiển thị hash
                        dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
                    }

                    LoadAvatar(nhanVien.MaNV, "NV");
                    SetReadOnlyState(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin cá nhân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAvatar(string maNguoiDung, string loaiNguoiDung)
        {
            try
            {
                string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
                string folder = loaiNguoiDung == "BS"
                    ? Path.Combine(projectRoot, "PhongKham", "hinhanh", "BacSi")
                    : Path.Combine(projectRoot, "PhongKham", "hinhanh", "NhanVien");


                string filePath = Path.Combine(folder, $"{maNguoiDung}.jpg");

                if (!File.Exists(filePath))
                {
                    filePath = Path.Combine(folder, "no_image.png"); // fallback
                }

                picAvatar.Image = Image.FromFile(filePath);
                picAvatar.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch
            {
                picAvatar.Image = null;
            }
        }

        private async void FormThongTinCaNnhan_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });

            txtMatKhau.UseSystemPasswordChar = true;

            await LoadThongTinCaNhanAsync();
        }


        private void btnSua_Click_1(object sender, EventArgs e)
        {
            SetReadOnlyState(false);
        }

        private async void btnLuuTT_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (_nguoiDung == null || string.IsNullOrEmpty(_nguoiDung.MaNguoiDung))
                {
                    MessageBox.Show("Không tìm thấy thông tin người dùng đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string ma = _nguoiDung.MaNguoiDung;

                if (ma.StartsWith("BS")) // Bác sĩ
                {
                    // Chuẩn bị TaiKhoanDto
                    var tk = new TaiKhoanDto
                    {
                        TenDangNhap = txtTenDN.Text
                    };
                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        tk.MatKhau = txtMatKhau.Text; // chỉ đổi mật khẩu khi có input

                    var dto = new CapNhatBacSiDto
                    {
                        MaBS = txtMaSo.Text,
                        TenBS = txtHoten.Text,
                        GioiTinh = cboGioiTinh.Text,
                        NgaySinh = dtpNgaysinh.Value,
                        SDT = txtSDT.Text,
                        Email = txtEmail.Text,
                        MaDonVi = _maDonVi,
                        MaQuyen = _maQuyen,
                        MaTruongKhoa = _maQuanLy,
                        TaiKhoans = new List<TaiKhoanDto> { tk }
                    };

                    Console.WriteLine("=== DTO Bác sĩ gửi đi ===");
                    Console.WriteLine(JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));

                    var response = await _apiBacSi.CapNhatBacSiAsync(dto);

                    if (response.StartsWith("❌"))
                    {
                        MessageBox.Show($"Cập nhật thất bại: {response}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    await LoadThongTinCaNhanAsync();
                }
                else // Nhân viên
                {
                    var tk = new TaiKhoanDto
                    {
                        TenDangNhap = txtTenDN.Text
                    };
                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        tk.MatKhau = txtMatKhau.Text; // chỉ đổi mật khẩu khi có input

                    var dto = new NhanVienChiTietDto
                    {
                        MaNV = txtMaSo.Text,
                        TenNV = txtHoten.Text,
                        GioiTinh = cboGioiTinh.Text,
                        NgaySinh = dtpNgaysinh.Value,
                        SDT = txtSDT.Text,
                        Email = txtEmail.Text,
                        MaDonVi = _maDonVi,
                        TenDonVi = txtDonVi.Text,
                        MaQuyen = _maQuyen,
                        TenQuyen = txtQuyen.Text,
                        MaNVQuanLy = _maQuanLy,
                        TenNVQuanLy = txtNguoiQuanLy.Text,
                        MaLoaiNhanVien = _maVaiTro,
                        LoaiNhanVien = txtVaiTro.Text,
                        TaiKhoans = new List<TaiKhoanDto> { tk }
                    };

                    Console.WriteLine("=== DTO Nhân viên gửi đi ===");
                    Console.WriteLine(JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));

                    bool result = await _apiNhanVien.CapNhatThongTinNhanVienAsync(dto);

                    if (!result)
                    {
                        MessageBox.Show("❌ Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    await LoadThongTinCaNhanAsync();
                }

                SetReadOnlyState(true);
                MessageBox.Show("✅ Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu thông tin: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //try
            //{
            //    if (_nguoiDung == null || string.IsNullOrEmpty(_nguoiDung.MaNguoiDung))
            //    {
            //        MessageBox.Show("Không tìm thấy thông tin người dùng đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    string ma = _nguoiDung.MaNguoiDung;

            //    if (ma.StartsWith("BS")) // Bác sĩ
            //    {
            //        var dto = new CapNhatBacSiDto
            //        {
            //            MaBS = txtMaSo.Text,
            //            TenBS = txtHoten.Text,
            //            GioiTinh = cboGioiTinh.Text,
            //            NgaySinh = dtpNgaysinh.Value,
            //            SDT = txtSDT.Text,
            //            Email = txtEmail.Text,
            //            MaDonVi = _maDonVi,
            //            MaQuyen = _maQuyen,

            //            MaTruongKhoa = _maQuanLy,
            //            TaiKhoans = new List<TaiKhoanDto>
            //             {
            //        new TaiKhoanDto
            //        {
            //            TenDangNhap = txtTenDN.Text,
            //            MatKhau = txtMatKhau.Text
            //        }
            //    }

            //    };

            //        Console.WriteLine("=== DTO Bác sĩ gửi đi ===");
            //        Console.WriteLine(JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));

            //        var response = await _apiBacSi.CapNhatBacSiAsync(dto);

            //        if (response.StartsWith("❌"))
            //        {
            //            MessageBox.Show($"Cập nhật thất bại: {response}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            return;
            //        }

            //        var bacSiMoi = await _apiBacSi.LayBacSiTheoMaAsync(dto.MaBS);
            //        if (bacSiMoi != null)
            //        {
            //            txtMaSo.Text = bacSiMoi.MaBS;
            //            txtHoten.Text = bacSiMoi.TenBS;
            //            dtpNgaysinh.Value = bacSiMoi.NgaySinh ?? DateTime.Now;
            //            cboGioiTinh.Text = bacSiMoi.GioiTinh;
            //            txtSDT.Text = bacSiMoi.SDT;
            //            txtEmail.Text = bacSiMoi.Email;

            //            _maDonVi = bacSiMoi.MaDonVi;
            //            _maQuyen = bacSiMoi.MaQuyen;
            //            _maQuanLy = bacSiMoi.MaTruongKhoa;
            //            if (bacSiMoi.TaiKhoans != null && bacSiMoi.TaiKhoans.Any())
            //            {
            //                var tk = bacSiMoi.TaiKhoans.First();
            //                txtTenDN.Text = tk.TenDangNhap;
            //                txtMatKhau.Text = tk.MatKhau;
            //                dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
            //            }
            //            LoadAvatar(bacSiMoi.MaBS, "BS");
            //        }
            //    }
            //    else // Nhân viên
            //    {
            //        var dto = new NhanVienChiTietDto
            //        {
            //            MaNV = txtMaSo.Text,
            //            TenNV = txtHoten.Text,
            //            GioiTinh = cboGioiTinh.Text,
            //            NgaySinh = dtpNgaysinh.Value,
            //            SDT = txtSDT.Text,
            //            Email = txtEmail.Text,
            //            MaDonVi = _maDonVi,
            //            TenDonVi = txtDonVi.Text,
            //            MaQuyen = _maQuyen,
            //            TenQuyen = txtQuyen.Text,
            //            MaNVQuanLy = _maQuanLy,
            //            TenNVQuanLy = txtNguoiQuanLy.Text,
            //            MaLoaiNhanVien = _maVaiTro,
            //            LoaiNhanVien = txtVaiTro.Text,
            //            TaiKhoans = new List<TaiKhoanDto>
            //    {
            //        new TaiKhoanDto
            //        {
            //            TenDangNhap = txtTenDN.Text,
            //            MatKhau = txtMatKhau.Text
            //        }
            //    }
            //        };

            //        Console.WriteLine("=== DTO Nhân viên gửi đi ===");
            //        Console.WriteLine(JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));

            //        bool result = await _apiNhanVien.CapNhatThongTinNhanVienAsync(dto);

            //        if (!result)
            //        {
            //            MessageBox.Show("❌ Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            return;
            //        }

            //        var nhanVienMoi = await _apiNhanVien.LayNhanVienTheoMaAsync(dto.MaNV);
            //        if (nhanVienMoi != null)
            //        {
            //            txtMaSo.Text = nhanVienMoi.MaNV;
            //            txtHoten.Text = nhanVienMoi.TenNV;
            //            dtpNgaysinh.Value = nhanVienMoi.NgaySinh ?? DateTime.Now;
            //            cboGioiTinh.Text = nhanVienMoi.GioiTinh;
            //            txtSDT.Text = nhanVienMoi.SDT;
            //            txtEmail.Text = nhanVienMoi.Email;
            //            txtQuyen.Text = nhanVienMoi.TenQuyen;
            //            txtDonVi.Text = nhanVienMoi.TenDonVi;
            //            txtNguoiQuanLy.Text = nhanVienMoi.TenNVQuanLy;
            //            txtVaiTro.Text = nhanVienMoi.LoaiNhanVien;
            //            _maDonVi = nhanVienMoi.MaDonVi;
            //            _maQuyen = nhanVienMoi.MaQuyen;
            //            _maQuanLy = nhanVienMoi.MaNVQuanLy;
            //            _maVaiTro = nhanVienMoi.MaLoaiNhanVien;

            //            if (nhanVienMoi.TaiKhoans != null && nhanVienMoi.TaiKhoans.Any())
            //            {
            //                var tk = nhanVienMoi.TaiKhoans.First();
            //                txtTenDN.Text = tk.TenDangNhap;
            //                txtMatKhau.Text = tk.MatKhau;
            //                dtpNgayTao.Value = tk.NgayTao ?? DateTime.Now;
            //            }

            //            LoadAvatar(nhanVienMoi.MaNV, "NV");
            //        }
            //    }

            //    SetReadOnlyState(true);
            //    MessageBox.Show("✅ Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi lưu thông tin: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //try
            //{
            //    // 1️⃣ Chuẩn bị DTO từ các control
            //    var dto = new BacSiChiTietDto
            //    {
            //        MaBS = txtMaSo.Text,
            //        TenBS = txtHoten.Text,
            //        GioiTinh = cboGioiTinh.Text,
            //        NgaySinh = dtpNgaysinh.Value,
            //        SDT = txtSDT.Text,
            //        Email = txtEmail.Text,
            //        MaDonVi = _maDonVi,
            //        MaQuyen = _maQuyen,


            //        MaTruongKhoa = _maQuanLy
            //    };

            //    // 2️⃣ Debug: in ra JSON DTO gửi đi
            //    Console.WriteLine("=== DTO Bác sĩ Gửi Đi ===");
            //    Console.WriteLine(JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));

            //    // 3️⃣ Gọi API cập nhật bác sĩ
            //    string result = await _apiBacSi.CapNhatBacSiAsync(dto);

            //    // 4️⃣ Kiểm tra kết quả
            //    if (result.StartsWith("❌"))
            //    {
            //        MessageBox.Show($"Cập nhật thất bại: {result}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    // 5️⃣ Load lại thông tin bác sĩ sau khi cập nhật
            //    var bacSiMoi = await _apiBacSi.LayBacSiTheoMaAsync(dto.MaBS);

            //    // 6️⃣ Debug: in dữ liệu load lại
            //    Console.WriteLine("=== DTO Bác sĩ Load Lại ===");
            //    Console.WriteLine(JsonSerializer.Serialize(bacSiMoi, new JsonSerializerOptions { WriteIndented = true }));

            //    // 7️⃣ Cập nhật giao diện với dữ liệu load lại
            //    if (bacSiMoi != null)
            //    {
            //        txtMaSo.Text = bacSiMoi.MaBS;
            //        txtHoten.Text = bacSiMoi.TenBS;
            //        dtpNgaysinh.Value = bacSiMoi.NgaySinh ?? DateTime.Now;
            //        cboGioiTinh.Text = bacSiMoi.GioiTinh;
            //        txtSDT.Text = bacSiMoi.SDT;
            //        txtEmail.Text = bacSiMoi.Email;


            //        _maDonVi = bacSiMoi.MaDonVi;
            //        _maQuyen = bacSiMoi.MaQuyen;
            //        _maQuanLy = bacSiMoi.MaTruongKhoa;
            //    }

            //    // 8️⃣ Khóa các textbox sau khi lưu (tương tự Nhân viên)
            //    SetReadOnlyState(true);

            //    MessageBox.Show("✅ Cập nhật thông tin bác sĩ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi lưu thông tin bác sĩ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            // }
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
            //                TenDonVi = txtDonVi.Text,
            //                MaQuyen = _maQuyen,
            //                TenQuyen = txtQuyen.Text,
            //                MaNVQuanLy = _maQuanLy,
            //                TenNVQuanLy = txtNguoiQuanLy.Text,

            //                // ✅ Gán MaLoaiNhanVien
            //                MaLoaiNhanVien = _maVaiTro,
            //                LoaiNhanVien = txtVaiTro.Text,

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

            //            //// 6️⃣ In ra dữ liệu load lại để debug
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
            //                txtVaiTro.Text = nhanVienMoi.LoaiNhanVien;
            //                _maDonVi = nhanVienMoi.MaDonVi;
            //                _maQuyen = nhanVienMoi.MaQuyen;
            //                _maQuanLy = nhanVienMoi.MaNVQuanLy;
            //                _maVaiTro = nhanVienMoi.MaLoaiNhanVien;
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
