using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class FormThemNhanVien : Form
    {
        private ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private DangNhapResponse _nguoiDung;
        private string _maQuyenMacDinh;
        private readonly TrangChuNhanVien _formCha;
        private string _maNhanVien;
        private FormOverlay _overlay;

        public FormThemNhanVien(DangNhapResponse nguoiDung, FormOverlay overlay)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _overlay = overlay;
        }
        private async Task KhoiTaoFormAsync()
        {
            try
            {
                // Thiết lập giới tính mặc định
                rdbNam.Checked = true;
                rdbNu.Checked = false;

                // Thông tin người đăng nhập
                if (_nguoiDung != null)
                {
                    txtMaTK.Text = _nguoiDung.MaNguoiDung;
                    txtDonVi.Text = _nguoiDung.TenDonVi;

                    txtLoaiNV.Text = _nguoiDung.LoaiNhanVien; // tên loại nhân viên
                    txtLoaiNV.Tag = _nguoiDung.MaLoaiNhanVien;
                }

                // Gọi API tạo mã bác sĩ mới
                string maMoi = await _apiNhanVien.TaoMaBacSiMoiAsync();
                if (!string.IsNullOrEmpty(maMoi) && !maMoi.StartsWith("❌"))
                    txtMaNhanVien.Text = maMoi;

                // Gọi API lấy quyền mặc định
                var quyenMacDinh = await _apiNhanVien.LayQuyenMacDinhAsync();
                if (quyenMacDinh != null)
                {
                    txtQuyen.Text = quyenMacDinh.MoTaQuyen;
                    txtQuyen.Tag = quyenMacDinh.MaQuyen;
                }

                // Hiển thị ảnh mặc định
                string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
                string imageFolder = Path.Combine(projectRoot, "PhongKham", "hinhanh", "NhanVien");
                string defaultImagePath = Path.Combine(imageFolder, "no_image.png");

                if (File.Exists(defaultImagePath))
                {
                    pictAvatar.Image = Image.FromFile(defaultImagePath);
                    pictAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                    pictAvatar.Tag = null;
                }

                // Reset các ô nhập
                txtTenNV.Clear();
                txtSDT.Clear();
                txtEmail.Clear();
                dtpNgaySinh.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void FormThemNhanVien_Load(object sender, EventArgs e)
        {
            await KhoiTaoFormAsync();
        }

        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Title = "Chọn ảnh bác sĩ";
                    openFile.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        pictAvatar.Image = Image.FromFile(openFile.FileName);
                        pictAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                        pictAvatar.Tag = openFile.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async  void btnThemNV_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Lấy thông tin từ form
                string maNV = txtMaNhanVien.Text.Trim();
                string tenNV = txtTenNV.Text.Trim();
                string gioiTinh = rdbNam.Checked ? "Nam" : "Nữ";
                DateTime ngaySinh = dtpNgaySinh.Value;
                string sdt = txtSDT.Text.Trim();
                string maDonVi = _nguoiDung?.MaDonVi;
                string maQuyen = txtQuyen.Tag?.ToString();
                string maLoaiNV = txtLoaiNV.Tag?.ToString();
                string email = txtEmail.Text.Trim();

                // 2️⃣ Xử lý ảnh
                string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
                string imageFolder = Path.Combine(projectRoot, "PhongKham", "hinhanh", "NhanVien");
                if (!Directory.Exists(imageFolder))
                    Directory.CreateDirectory(imageFolder);

                string imagePath = Path.Combine(imageFolder, $"{maNV}.jpg");

                if (pictAvatar.Tag != null && File.Exists(pictAvatar.Tag.ToString()))
                    File.Copy(pictAvatar.Tag.ToString(), imagePath, true);
                else
                {
                    string defaultImagePath = Path.Combine(imageFolder, "no_image.png");
                    if (File.Exists(defaultImagePath))
                        File.Copy(defaultImagePath, imagePath, true);
                }

                // 3️⃣ Gửi API
                // 3️⃣ Gửi API
                var dto = new ThemNhanVienDto
                {
                    MaNV = maNV,
                    TenNV =tenNV,
                    GioiTinh = gioiTinh,
                    NgaySinh = ngaySinh,
                    SDT = sdt,
                    Email = email,
                    MaQuyen = maQuyen,
                    MaDonVi = maDonVi,
                    HinhAnh = $"{maNV}.jpg",
                    MaLoaiNV = maLoaiNV,
                    MaNVQL = txtMaTK.Text.Trim() // <-- thêm dòng này
                };


                string ketQua = await _apiNhanVien.ThemNhanVienMoiAsync(dto);
                MessageBox.Show(ketQua, "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4️⃣ Nếu thành công → reset form
                if (ketQua.Contains("✅"))
                    await KhoiTaoFormAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
            if (_overlay != null && !_overlay.IsDisposed)
                _overlay.Close();

            // ✅ Trả lại focus cho form cha nếu có
            if (this.Owner != null)
            {
                this.Owner.Activate();
                this.Owner.BringToFront();
            }
        }
    }
}
