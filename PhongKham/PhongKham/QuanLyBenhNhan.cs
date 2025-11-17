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

namespace PhongKham
{
    public partial class QuanLyBenhNhan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBenhNhan _apiBenhNhan;
        public QuanLyBenhNhan(DangNhapResponse nguoidung)
        {
            InitializeComponent();
            _nguoiDung = nguoidung;
            _apiBenhNhan = new ApiBenhNhan();
        }
        private async Task LoadTatCaBenhNhanAsync()

        {
            dgvBenhNhan.ReadOnly = true;
            var danhSach = await _apiBenhNhan.LayTatCaBenhNhanAsync();

            if (danhSach != null)
            {
                dgvBenhNhan.DataSource = danhSach;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 👉 Tạo menu chuột phải
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Đăng ký khám mới", null, DangKyKhamMoi_Click);
            menu.Items.Add("Chỉnh sửa phiếu tiếp nhận", null, ChinhSuaPhieuTiepNhan_Click);

            // 👉 Gán vào DataGridView
            dgvBenhNhan.ContextMenuStrip = menu;
        }
        private async void QuanLyBenhNhan_Load(object sender, EventArgs e)
        {
            await LoadTatCaBenhNhanAsync();
            var api = new ApiBenhNhan();
            var danhSach = await api.LayTatCaBenhNhanAsync();

            if (danhSach != null)
            {
                dgvBenhNhan.DataSource = danhSach;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    string keyword = txtTimKiem.Text.Trim();

            //    if (string.IsNullOrWhiteSpace(keyword))
            //    {
            //        MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        return;
            //    }

            //    if (_apiBenhNhan == null)
            //    {
            //        MessageBox.Show("API chưa được khởi tạo!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    var benhNhan = await _apiBenhNhan.TimKiemBenhNhanTheoTuKhoaAsync(keyword);

            //    if (benhNhan == null)
            //    {
            //        MessageBox.Show("Không tìm thấy bệnh nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        dgvBenhNhan.DataSource = null;
            //        return;
            //    }

            //    if (dgvBenhNhan == null)
            //    {
            //        MessageBox.Show("Bảng dữ liệu (dgvBenhNhan) chưa được khởi tạo!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    // ✅ Nếu mọi thứ ổn, hiển thị dữ liệu
            //    // 🔹 Hiển thị danh sách tìm được
            //    _danhSachHienTai = ketQua;     // ✅ trực tiếp gán danh sách trả về
            //    dgvBenhNhan.DataSource = _danhSachHienTai;

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;
            await LoadTatCaBenhNhanAsync();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnClearTimKiem.Visible = !string.IsNullOrEmpty(txtTimKiem.Text);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvBenhNhan.DataSource == null || dgvBenhNhan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 👉 Cho phép sửa tổng thể
            dgvBenhNhan.ReadOnly = false;

            // 👉 Danh sách các cột được phép chỉnh sửa
            string[] cotChoPhepSua = { "Tenbn", "Ngaysinh", "Gioitinh", "Cccd", "Diachi", "Sdt", "Email", "TheBHYT" };

            // 👉 Duyệt tất cả cột và set quyền sửa + đổi màu nền
            foreach (DataGridViewColumn col in dgvBenhNhan.Columns)
            {
                if (cotChoPhepSua.Contains(col.Name))
                {
                    col.ReadOnly = false; // được sửa
                    col.DefaultCellStyle.BackColor = Color.LightYellow; // tô nền vàng nhạt để dễ nhận biết
                }
                else
                {
                    col.ReadOnly = true;  // khóa lại
                    col.DefaultCellStyle.BackColor = Color.White; // giữ màu nền bình thường
                }
            }

            MessageBox.Show("Bạn có thể chỉnh sửa thông tin bệnh nhân trong các cột cho phép.",
                "Chế độ chỉnh sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private async void btnLuuTT_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBenhNhan.DataSource == null || dgvBenhNhan.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 👉 Lấy hàng đang được chọn
                if (dgvBenhNhan.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân cần lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 👉 Lấy dữ liệu từ DataGridView
                var row = dgvBenhNhan.CurrentRow;
                var dto = new BenhNhanDto
                {
                    MaBN = row.Cells["Mabn"].Value?.ToString(),
                    TenBN = row.Cells["Tenbn"].Value?.ToString(),
                    NgaySinh = DateTime.TryParse(row.Cells["Ngaysinh"].Value?.ToString(), out var ns) ? ns : (DateTime?)null,
                    GioiTinh = row.Cells["Gioitinh"].Value?.ToString(),
                    CCCD = row.Cells["Cccd"].Value?.ToString(),
                    DiaChi = row.Cells["Diachi"].Value?.ToString(),
                    SDT = row.Cells["Sdt"].Value?.ToString(),
                    Email = row.Cells["Email"].Value?.ToString(),
                    TheBHYT = row.Cells["TheBHYT"].Value?.ToString()
                };

                // 👉 Gọi API cập nhật
                var (success, error) = await _apiBenhNhan.CapNhatBenhNhanAsync(dto);

                if (success)
                {
                    MessageBox.Show("Cập nhật thông tin bệnh nhân thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvBenhNhan.ReadOnly = true; // khóa lại sau khi lưu
                    await LoadTatCaBenhNhanAsync(); // reload lại danh sách
                }
                else
                {
                    MessageBox.Show($"Cập nhật thất bại!\nChi tiết: {error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void contextMenuBenhNhan_Opening(object sender, CancelEventArgs e)
        {

        }

        private void DangKyKhamMoi_Click(object sender, EventArgs e)
        {
            if (dgvBenhNhan.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maBN = dgvBenhNhan.CurrentRow.Cells["MaBN"].Value?.ToString();

            if (string.IsNullOrEmpty(maBN))
            {
                MessageBox.Show("Không tìm thấy mã bệnh nhân!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Mở form tạo hồ sơ mới
            var form = new TaoHoSoB1(
                nguoiDung: _nguoiDung,  // biến người dùng hiện tại
                isFromLichHen: false,   // không phải từ lịch hẹn
                maBN: maBN              // bệnh nhân cũ
            );

            form.ShowDialog();

        }

        private void ChinhSuaPhieuTiepNhan_Click(object sender, EventArgs e)
        {

        }

        private void dgvBenhNhan_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void dgvBenhNhan_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvBenhNhan.ClearSelection();
                dgvBenhNhan.Rows[e.RowIndex].Selected = true;
                dgvBenhNhan.CurrentCell = dgvBenhNhan.Rows[e.RowIndex].Cells[0];
            }
        }
    }
}