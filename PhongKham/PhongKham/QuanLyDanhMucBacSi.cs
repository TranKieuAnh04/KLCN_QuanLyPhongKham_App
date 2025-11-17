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
    public partial class QuanLyDanhMucBacSi : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBenhNhan _apiBenhNhan;
        private readonly ApiBacSi _apiBacSi = new ApiBacSi();
        private bool _isLoaded = false;
        public QuanLyDanhMucBacSi(DangNhapResponse nguoiDung)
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
        private void GanAnhChoDanhSach(List<BacSiDto> danhSachBacSi)
        {
            string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
            string imageFolder = Path.Combine(projectRoot, "PhongKham", "hinhanh", "BacSi");
            string defaultImagePath = Path.Combine(imageFolder, "no_image.png");

            int imageColWidth = 300;
            int imageRowHeight = 150;

            foreach (var bs in danhSachBacSi)
            {
                string path = string.IsNullOrEmpty(bs.HinhAnh) ? defaultImagePath : Path.Combine(imageFolder, bs.HinhAnh);

                Image img;
                if (File.Exists(path))
                    img = Image.FromFile(path);
                else
                    img = Image.FromFile(defaultImagePath);

                bs.ImageObject = ResizeImage(img, imageColWidth, imageRowHeight);
            }

            dgvDSBacSi.DataSource = new BindingList<BacSiDto>(danhSachBacSi);
        }

        private async Task LoadDonViCboAsync()
        {
            try
            {
                // Xóa dữ liệu cũ nếu có
                guna2CboTenDonVi.Items.Clear();

                // Thêm mục mặc định
                guna2CboTenDonVi.Items.Add("Tất cả");

                // Lấy danh sách đơn vị từ API
                var dsDonVi = await _apiBacSi.LayTatCaDonViBacSi();

                // Thêm tên các khoa vào ComboBox
                foreach (var donvi in dsDonVi)
                {
                    guna2CboTenDonVi.Items.Add(donvi.Tendonvi);
                }

                // Mặc định chọn mục đầu tiên
                guna2CboTenDonVi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load đơn vị: {ex.Message}");
            }
        }
        private async void QuanLyDanhMucBacSi_Load(object sender, EventArgs e)
        {
            dgvDSBacSi.Rows.Clear();
            if (_nguoiDung == null)
            {
                MessageBox.Show("Không có thông tin người dùng. Vui lòng đăng nhập lại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var danhSachBacSi = await _apiBacSi.LayTatCaBacSiAsync();

                if (danhSachBacSi == null || danhSachBacSi.Count == 0)
                {
                    MessageBox.Show("Không có bác sĩ nào thuộc đơn vị này.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Resize ảnh và bind DataGridView
                GanAnhChoDanhSach(danhSachBacSi);

                // Cấu hình DataGridView (chỉ cần làm 1 lần)
                dgvDSBacSi.AutoGenerateColumns = false;

                // Cấu hình cột ảnh
                if (dgvDSBacSi.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Normal; // Không zoom
                    imgCol.Width = 300;
                    imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Cấu hình row
                dgvDSBacSi.RowTemplate.Height = 150;
                dgvDSBacSi.AllowUserToResizeRows = false;
                dgvDSBacSi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                // Căn giữa nội dung các ô khác
                dgvDSBacSi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Tắt tự động co cột
                dgvDSBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách bác sĩ:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 👉 Tạo menu chuột phải
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Xem thông tin chi tiết", null, btnXemThongTinChiTiet_Click);
            menu.Items.Add("Lịch làm việc", null, btnlịchLàmViệc_Click);
            // 👉 Gán vào DataGridView
            dgvDSBacSi.ContextMenuStrip = menu;
            await LoadDonViCboAsync();
            // ✅ Đặt cờ sau khi form load xong
            _isLoaded = true;
        }

        private async void guna2TxtTimBS_TextChanged(object sender, EventArgs e)
        {
            string keyword = guna2TxtTimBS.Text.Trim();
            var api = new ApiBacSi();

            List<BacSiDto> list;

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu textbox trống -> load tất cả bác sĩ
                list = await api.LayTatCaBacSiAsync(); // bạn cần viết API FE gọi API backend trả về tất cả
            }
            else
            {
                list = await api.TimKiemBacSiAsync(keyword);
            }

            //dgvDSBacSi.DataSource = list;
            //dgvDSBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Resize ảnh và bind DataGridView
            GanAnhChoDanhSach(list);
            // Cấu hình DataGridView (chỉ cần làm 1 lần)
            dgvDSBacSi.AutoGenerateColumns = false;

            // Cấu hình cột ảnh
            if (dgvDSBacSi.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Normal; // Không zoom
                imgCol.Width = 300;
                imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Cấu hình row
            dgvDSBacSi.RowTemplate.Height = 150;
            dgvDSBacSi.AllowUserToResizeRows = false;
            dgvDSBacSi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // Căn giữa nội dung các ô khác
            dgvDSBacSi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Tắt tự động co cột
            dgvDSBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        private async Task LoadDanhSachBacSiAsync()
        {
            try
            {
                string selectedDonVi = guna2CboTenDonVi.SelectedItem?.ToString();
                if (selectedDonVi == "Tất cả") selectedDonVi = null;

                DateTime? ngayChon = DateTimeTGTiepNhan.Checked
                    ? (DateTime?)DateTimeTGTiepNhan.Value.Date
                    : null;

                var list = await _apiBacSi.LayBacSiTheoNgayVaDonViAsync(ngayChon, selectedDonVi);

                // Bind DataGridView
                dgvDSBacSi.DataSource = null;
                dgvDSBacSi.DataSource = list;

                GanAnhChoDanhSach(list); // xử lý ảnh nếu có

                dgvDSBacSi.AutoGenerateColumns = false;
                dgvDSBacSi.RowTemplate.Height = 150;
                dgvDSBacSi.AllowUserToResizeRows = false;
                dgvDSBacSi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgvDSBacSi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (dgvDSBacSi.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Normal;
                    imgCol.Width = 150;
                    imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load danh sách bác sĩ: {ex.Message}");
            }
        }

        private async void guna2CboTenDonVi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return; // ✅ Ngăn gọi sớm khi form chưa load xong
            await LoadDanhSachBacSiAsync();
        }

        private async void DateTimeTGTiepNhan_ValueChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return; // ✅ Ngăn gọi sớm khi form chưa load xong
            await LoadDanhSachBacSiAsync();
        }

        private async void guna2BtnHuy_Click(object sender, EventArgs e)
        {
            await LoadDonViCboAsync();
            if (_nguoiDung == null)
            {
                MessageBox.Show("Không có thông tin người dùng. Vui lòng đăng nhập lại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var danhSachBacSi = await _apiBacSi.LayTatCaBacSiAsync();

                if (danhSachBacSi == null || danhSachBacSi.Count == 0)
                {
                    MessageBox.Show("Không có bác sĩ nào thuộc đơn vị này.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Resize ảnh và bind DataGridView
                GanAnhChoDanhSach(danhSachBacSi);

                // Cấu hình DataGridView (chỉ cần làm 1 lần)
                dgvDSBacSi.AutoGenerateColumns = false;

                // Cấu hình cột ảnh
                if (dgvDSBacSi.Columns["ImageObject"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Normal; // Không zoom
                    imgCol.Width = 300;
                    imgCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Cấu hình row
                dgvDSBacSi.RowTemplate.Height = 150;
                dgvDSBacSi.AllowUserToResizeRows = false;
                dgvDSBacSi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                // Căn giữa nội dung các ô khác
                dgvDSBacSi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Tắt tự động co cột
                dgvDSBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách bác sĩ:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemThongTinChiTiet_Click(object sender, EventArgs e)
        {

        }

        private void btnlịchLàmViệc_Click(object sender, EventArgs e)
        {

        }
    }
}
