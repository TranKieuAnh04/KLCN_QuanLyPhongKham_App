using PhongKham.ApiServices;
using PhongKham.Interfaces;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class FormQuanLyBenhNhan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBenhNhan _apiBenhNhan;
        private readonly IFormCha _formCha;
        private System.Threading.CancellationTokenSource _searchTokenSource;
        private List<BenhNhanDto> _danhSachHienTai = new List<BenhNhanDto>();
        public FormQuanLyBenhNhan(DangNhapResponse nguoidung, IFormCha formCha)
        {
            InitializeComponent();
            _nguoiDung = nguoidung;
            _apiBenhNhan = new ApiBenhNhan();
            _formCha = formCha;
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
        

            // 👉 Gán vào DataGridView
            dgvBenhNhan.ContextMenuStrip = menu;
        }

        private async void FormQuanLyBenhNhan_Load(object sender, EventArgs e)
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

      

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;
            await LoadTatCaBenhNhanAsync();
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

    

        private void dgvBenhNhan_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvBenhNhan.ClearSelection();
                dgvBenhNhan.Rows[e.RowIndex].Selected = true;
                dgvBenhNhan.CurrentCell = dgvBenhNhan.Rows[e.RowIndex].Cells[0];
            }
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

            // ✅ Mở form tạo hồ sơ mới cho bệnh nhân đến khám trực tiếp
            var formHoSo = new FormTaoHoSoB1(
                nguoiDung: _nguoiDung,
                isFromLichHen: false,   // ⬅️ vì không phải đến từ phiếu hẹn
                maBN: maBN,
                maDK: null,              // chưa có mã đăng ký
                formCha: _formCha,
                data: null
            );

            _formCha.OpenChildForm(formHoSo);
            _formCha.LabelTieuDe.Text = "TẠO HỒ SƠ MỚI";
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
            //    dgvBenhNhan.DataSource = new List<BenhNhanDto> { benhNhan };
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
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

                if (string.IsNullOrEmpty(keyword))
                {
                    _danhSachHienTai = await _apiBenhNhan.LayTatCaBenhNhanAsync();
                    dgvBenhNhan.DataSource = _danhSachHienTai;
                    return;
                }

                var danhSach = await _apiBenhNhan.TimKiemBenhNhanTheoTuKhoaAsync(keyword);

                if (danhSach == null || danhSach.Count == 0)
                {
                    dgvBenhNhan.DataSource = new List<BenhNhanDto>(); // giữ khung DataGridView
                    return;
                }

                _danhSachHienTai = danhSach;
                dgvBenhNhan.DataSource = _danhSachHienTai;
            }
            catch (TaskCanceledException) { }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async  void btnClearTimKiem_Click_1(object sender, EventArgs e)
        {
            //txtTimKiem.Clear();
            //btnClearTimKiem.Visible = false;
            //await LoadTatCaBenhNhanAsync();
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;

            try
            {
                var danhSach = await _apiBenhNhan.LayTatCaBenhNhanAsync();
                dgvBenhNhan.DataSource = danhSach;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải lại danh sách bệnh nhân: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
