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
    public partial class QuanLyDanhMucNhanVien : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBenhNhan _apiBenhNhan;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private bool _isLoaded = false;
        public QuanLyDanhMucNhanVien(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _apiBenhNhan = new ApiBenhNhan();
        }
        private Image ResizeImage(Image img, int width, int height)
        {
            Bitmap b = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, width, height);
            }
            return b;
        }
        private void GanAnhChoDanhSach(List<NhanVienDto> danhSachNhanVien)
        {
            string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
            string imageFolder = Path.Combine(projectRoot, "PhongKham", "hinhanh", "NhanVien");
            string defaultImagePath = Path.Combine(imageFolder, "no_image.png");

            int imageColWidth = 300;
            int imageRowHeight = 150;

            foreach (var bs in danhSachNhanVien)
            {
                string path = string.IsNullOrEmpty(bs.HinhAnh) ? defaultImagePath : Path.Combine(imageFolder, bs.HinhAnh);

                Image img;
                if (File.Exists(path))
                    img = Image.FromFile(path);
                else
                    img = Image.FromFile(defaultImagePath);

                bs.ImageObject = ResizeImage(img, imageColWidth, imageRowHeight);
            }

            dgvDSNhanVien.DataSource = new BindingList<NhanVienDto>(danhSachNhanVien);
        }

        private async Task LoadDonViCboAsync()
        {
            try
            {
                // Xóa dữ liệu cũ nếu có
                guna2CboDonVi.Items.Clear();

                // Thêm mục mặc định
                guna2CboDonVi.Items.Add("Tất cả");

                // Lấy danh sách đơn vị từ API
                var dsDonVi = await _apiNhanVien.LayTatCaDonViNhanVien();

                // Thêm tên các khoa vào ComboBox
                foreach (var donvi in dsDonVi)
                {
                    guna2CboDonVi.Items.Add(donvi.Tendonvi);
                }

                // Mặc định chọn mục đầu tiên
                guna2CboDonVi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load đơn vị: {ex.Message}");
            }
        }
        private async void QuanLyDanhMucNhanVien_Load(object sender, EventArgs e)
        {
            dgvDSNhanVien.Rows.Clear();
            if (_nguoiDung == null)
            {
                MessageBox.Show("Không có thông tin người dùng. Vui lòng đăng nhập lại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ Bước 1: Load đơn vị trước nhưng KHÔNG kích hoạt event
                _isLoaded = false;
                await LoadDonViCboAsync();

                // ✅ Bước 2: Load toàn bộ danh sách nhân viên
                var danhSachNhanVien = await _apiNhanVien.LayNhanVienAsync();
                if (danhSachNhanVien == null || danhSachNhanVien.Count == 0)
                {
                    MessageBox.Show("Không có nhân viên nào.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ Bước 3: Hiển thị ảnh
                GanAnhChoDanhSach(danhSachNhanVien);

                // ✅ Cấu hình hiển thị DataGridView
                dgvDSNhanVien.AutoGenerateColumns = false;
                if (dgvDSNhanVien.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Normal;
                    imgCol.Width = 300;
                    imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                dgvDSNhanVien.RowTemplate.Height = 150;
                dgvDSNhanVien.AllowUserToResizeRows = false;
                dgvDSNhanVien.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgvDSNhanVien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách nhân viên:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // ✅ Gán menu chuột phải
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Xem thông tin chi tiết", null, btnXemThongTinChiTiet_Click);
            menu.Items.Add("Lịch làm việc", null, btnlịchLàmViệc_Click);
            dgvDSNhanVien.ContextMenuStrip = menu;

            // ✅ Cuối cùng mới cho phép trigger event
            _isLoaded = true;
        }

        private async void guna2TxtTimNV_TextChanged(object sender, EventArgs e)
        {
            string keyword = guna2TxtTimNV.Text.Trim();
            var api = new ApiNhanVienTiepNhan();

            List<NhanVienDto> list;

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu không nhập thì lấy toàn bộ nhân viên
                list = await api.LayNhanVienAsync();
            }
            else
            {
                // Nếu có nhập thì tìm kiếm
                list = await api.TimKiemNhanVienAsync(keyword);
            }

            // Gán dữ liệu cho DataGridView
            GanAnhChoDanhSach(list); // Hàm này bạn viết tương tự GanAnhChoDanhSach bác sĩ

            dgvDSNhanVien.AutoGenerateColumns = false;

            if (dgvDSNhanVien.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Normal;
                imgCol.Width = 300;
                imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvDSNhanVien.RowTemplate.Height = 150;
            dgvDSNhanVien.AllowUserToResizeRows = false;
            dgvDSNhanVien.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvDSNhanVien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDSNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }
        private async Task LoadDanhSachNhanVienAsync()
        {
            try
            {
                string selectedDonVi = guna2CboDonVi.SelectedItem?.ToString();
                if (selectedDonVi == "Tất cả") selectedDonVi = null;

                DateTime? ngayChon = DateTimeTGTiepNhan.Checked
                    ? (DateTime?)DateTimeTGTiepNhan.Value.Date
                    : null;

                var list = await _apiNhanVien.LayNhanVienTheoNgayVaDonViAsync(ngayChon, selectedDonVi);

                dgvDSNhanVien.DataSource = null;
                dgvDSNhanVien.DataSource = list;

                GanAnhChoDanhSach(list); // nếu bạn có xử lý ảnh riêng

                dgvDSNhanVien.AutoGenerateColumns = false;
                dgvDSNhanVien.RowTemplate.Height = 150;
                dgvDSNhanVien.AllowUserToResizeRows = false;
                dgvDSNhanVien.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgvDSNhanVien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (dgvDSNhanVien.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Normal;
                    imgCol.Width = 150;
                    imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load danh sách nhân viên: {ex.Message}");
            }
            _isLoaded = true;

        }

        private async void guna2CboDonVi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return; // ✅ Ngăn gọi sớm khi form chưa load xong
            await LoadDanhSachNhanVienAsync();
        }

        private async void DateTimeTGTiepNhan_ValueChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return; // ✅ Ngăn gọi sớm khi form chưa load xong
            await LoadDanhSachNhanVienAsync();
        }

        private async void guna2BtnHuy_Click(object sender, EventArgs e)
        {
            LoadDonViCboAsync();
            if (_nguoiDung == null)
            {
                MessageBox.Show("Không có thông tin người dùng. Vui lòng đăng nhập lại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var danhSachNhanVien = await _apiNhanVien.LayNhanVienAsync();

                if (danhSachNhanVien == null || danhSachNhanVien.Count == 0)
                {
                    MessageBox.Show("Không có bác sĩ nào thuộc đơn vị này.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Resize ảnh và bind DataGridView
                GanAnhChoDanhSach(danhSachNhanVien);

                // Cấu hình DataGridView (chỉ cần làm 1 lần)
                dgvDSNhanVien.AutoGenerateColumns = false;

                // Cấu hình cột ảnh
                if (dgvDSNhanVien.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Normal; // Không zoom
                    imgCol.Width = 300;
                    imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Cấu hình row
                dgvDSNhanVien.RowTemplate.Height = 150;
                dgvDSNhanVien.AllowUserToResizeRows = false;
                dgvDSNhanVien.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                // Căn giữa nội dung các ô khác
                dgvDSNhanVien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Tắt tự động co cột
                dgvDSNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách nhân viên:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Xem thông tin chi tiết", null, btnXemThongTinChiTiet_Click);
            menu.Items.Add("Lịch làm việc", null, btnlịchLàmViệc_Click);
            // 👉 Gán vào DataGridView
            dgvDSNhanVien.ContextMenuStrip = menu;
        }

        private void btnXemThongTinChiTiet_Click(object sender, EventArgs e)
        {

        }

        private void btnlịchLàmViệc_Click(object sender, EventArgs e)
        {

        }
    }
    
}
