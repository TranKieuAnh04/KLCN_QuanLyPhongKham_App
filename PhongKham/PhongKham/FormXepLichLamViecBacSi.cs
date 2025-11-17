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
    public partial class FormXepLichLamViecBacSi : Form
    {
        private DangNhapResponse _nguoiDung;
        private readonly TrangChuTruongKhoa _formCha;
        private string _maBacSi;
        private System.Threading.CancellationTokenSource _searchTokenSource;
        private readonly ApiBacSi _apiBacSi = new ApiBacSi();
        public FormXepLichLamViecBacSi(DangNhapResponse nguoiDung, TrangChuTruongKhoa formCha, string maBacSi)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formCha = formCha;
            _maBacSi = maBacSi;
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

        private async void FormXepLichLamViec_Load(object sender, EventArgs e)
        {
            if (_nguoiDung == null)
            {
                MessageBox.Show("Không có thông tin người dùng. Vui lòng đăng nhập lại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var danhSachBacSi = await _apiBacSi.LayBacSiTheoDonViAsync(_nguoiDung.MaDonVi);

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

   

 

        private void dgvDSBacSi_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Chọn row khi click chuột phải
                if (e.RowIndex >= 0)
                {
                    dgvDSBacSi.ClearSelection();
                    dgvDSBacSi.Rows[e.RowIndex].Selected = true;

                    // Hiển thị context menu tại vị trí chuột
                    contextMenuBacSi.Show(Cursor.Position);
                }
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
           if (dgvDSBacSi.SelectedRows.Count > 0)
    {
        var row = dgvDSBacSi.SelectedRows[0];
        var bacSi = row.DataBoundItem as BacSiDto;

        if (bacSi != null)
        {
                    // ✅ Truyền thêm thông tin người dùng đăng nhập vào
                    FormChiTietCaLamViec formChiTiet = new FormChiTietCaLamViec(bacSi.MaBS, "BS", _nguoiDung);
                    formChiTiet.ShowDialog();

                }
            }
    else
    {
        MessageBox.Show("Vui lòng chọn bác sĩ để xem chi tiết.",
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
            FormThemBacSi frm = new FormThemBacSi(_nguoiDung, overlay);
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

            frm.ShowDialog(this); // ✅ truyền this để WinForms biết form cha là ai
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

                List<BacSiDto> ketQua;
                if (string.IsNullOrEmpty(keyword))
                {
                    ketQua = await _apiBacSi.LayBacSiTheoDonViAsync(_nguoiDung.MaDonVi);
                }
                else
                {
                    if (keyword.All(char.IsDigit))
                        ketQua = await _apiBacSi.TimKiemBacSiTheoDonViAsync(_nguoiDung.MaDonVi, sdt: keyword);
                    else
                        ketQua = await _apiBacSi.TimKiemBacSiTheoDonViAsync(_nguoiDung.MaDonVi, tenBS: keyword);
                }

                // ✅ Resize ảnh và bind lại DataGridView
                GanAnhChoDanhSach(ketQua);
            }
            catch (TaskCanceledException) { }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Tìm kiếm bác sĩ: {ex.Message}");
            }
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;

            try
            {
                var danhSachBacSi = await _apiBacSi.LayBacSiTheoDonViAsync(_nguoiDung.MaDonVi);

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
