using PhongKham.ApiServices;
using PhongKham.Interfaces;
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
    public partial class FormXepLichLamViecNhanVien : Form
    {
        private DangNhapResponse _nguoiDung;
        private readonly FormNhanVienQuanLyTiepNhan _formCha;
        private string _maNhanVien;
        private System.Threading.CancellationTokenSource _searchTokenSource;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        public FormXepLichLamViecNhanVien(DangNhapResponse nguoiDung, FormNhanVienQuanLyTiepNhan formCha, string maNhanVien)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formCha = formCha;
            _maNhanVien = maNhanVien;
        }

        /// <summary>
        /// Resize ảnh về đúng kích thước khung
        /// </summary>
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

        private async void FormXepLichLamViecNhanVien_Load(object sender, EventArgs e)
        {
            if (_nguoiDung == null)
            {
                MessageBox.Show("Không có thông tin người dùng. Vui lòng đăng nhập lại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var danhSachNhanVien = await _apiNhanVien.LayNhanVienTheoDonViAsync(_nguoiDung.MaDonVi);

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
        }

        private void dgvDSNhanVien_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Chọn row khi click chuột phải
                if (e.RowIndex >= 0)
                {
                    dgvDSNhanVien.ClearSelection();
                    dgvDSNhanVien.Rows[e.RowIndex].Selected = true;

                    // Hiển thị context menu tại vị trí chuột
                    contextMenuNhanVien.Show(Cursor.Position);
                }
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvDSNhanVien.SelectedRows.Count > 0)
            {
                var row = dgvDSNhanVien.SelectedRows[0];
                var nhanVien = row.DataBoundItem as NhanVienDto;

                if (nhanVien != null)
                {
                    // ✅ Truyền thêm thông tin người dùng đăng nhập vào
                    FormChiTietCaLamViec formChiTiet = new FormChiTietCaLamViec(nhanVien.MaNV,"NV", _nguoiDung);
                    formChiTiet.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xem chi tiết.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnXepLich_Click(object sender, EventArgs e)
        {
            int nam = DateTime.Now.Year;
            int thang = DateTime.Now.Month;
            string maNguoiPhanCa = _nguoiDung.MaNguoiDung; // nên là người phân ca, không phải mã bác sĩ

            var api = new ApiBacSi();
            string ketQua = await api.AutoPhanCaTheoThangAsync(nam, thang, maNguoiPhanCa);

            MessageBox.Show(ketQua, "Kết quả phân ca tự động",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThembacSi_Click(object sender, EventArgs e)
        {
            FormOverlay overlay = new FormOverlay(this);
            overlay.Show();

            // ✅ Mở form thêm bác sĩ và truyền overlay vào
            FormThemNhanVien frm = new FormThemNhanVien(_nguoiDung, overlay);
            frm.StartPosition = FormStartPosition.CenterParent;

            // Khi form thêm đóng → đóng overlay và đưa focus lại cho form cha
            frm.FormClosed += (s, args) =>
            {
                if (overlay != null && !overlay.IsDisposed)
                    overlay.Close();

                // ✅ Lấy lại focus cho form cha
                this.Activate();
                this.Focus();
                this.BringToFront();
            };

            frm.ShowDialog(this);
        }

        private async void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnClearTimKiem.Visible = !string.IsNullOrWhiteSpace(txtTimKiem.Text);

            _searchTokenSource?.Cancel();
            _searchTokenSource = new System.Threading.CancellationTokenSource();
            var token = _searchTokenSource.Token;

            try
            {
                await Task.Delay(300, token); // debounce
                string keyword = txtTimKiem.Text.Trim();

                List<NhanVienDto> ketQua;
                if (string.IsNullOrEmpty(keyword))
                {
                    ketQua = await _apiNhanVien.LayNhanVienTheoDonViAsync(_nguoiDung.MaDonVi);
                }
                else
                {
                    if (keyword.All(char.IsDigit))
                        ketQua = await _apiNhanVien.TimKiemNhanVienTheoDonViAsync(_nguoiDung.MaDonVi, sdt: keyword);
                    else
                        ketQua = await _apiNhanVien.TimKiemNhanVienTheoDonViAsync(_nguoiDung.MaDonVi, tenNV: keyword);
                }

                // ✅ Resize ảnh và bind lại DataGridView
                GanAnhChoDanhSach(ketQua);
            }
            catch (TaskCanceledException) { }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Tìm kiếm nhân viên: {ex.Message}");
            }
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;

            try
            {
                var danhSachBacSi = await _apiNhanVien.LayNhanVienTheoDonViAsync(_nguoiDung.MaDonVi);

                // ✅ Resize ảnh và bind DataGridView
                GanAnhChoDanhSach(danhSachBacSi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load lại danh sách bác sĩ: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
