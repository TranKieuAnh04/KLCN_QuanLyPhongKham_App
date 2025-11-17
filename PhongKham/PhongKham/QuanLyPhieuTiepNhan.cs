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
    public partial class QuanLyPhieuTiepNhan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiChiTietLichKham _apiChiTiet = new ApiChiTietLichKham();
        private readonly ApiPhongKham _apiPhongKham = new ApiPhongKham();
        private List<PhongKhamDto> _dsPhong = new List<PhongKhamDto>();


        public QuanLyPhieuTiepNhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            dgvPhieuTiepNhan.ReadOnly = true;

        }
        private async Task LoadTatCaPhieuTiepNhanAsync()
        {
            try
            {
                // Gọi API lấy tất cả phiếu khám
                List<ChitietLichkhamDto> danhSach = await _apiChiTiet.LayTatCaChitietLichkhamAsync();

                if (danhSach == null || danhSach.Count == 0)
                {
                    dgvPhieuTiepNhan.DataSource = null;
                    MessageBox.Show("Chưa có phiếu khám nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Gán dữ liệu vào DataGridView
                dgvPhieuTiepNhan.AutoGenerateColumns = false; // nếu bạn đã tạo Header thủ công
                dgvPhieuTiepNhan.DataSource = danhSach;


                // Optional: căn giữa cột nút
                foreach (DataGridViewColumn col in dgvPhieuTiepNhan.Columns)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải phiếu tiếp nhận: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task LoadDanhSachPhongKhamAsync()
        {
            try
            {
                _dsPhong = await _apiPhongKham.LayTatCaPhongKhamAsync();

                if (_dsPhong == null || _dsPhong.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu phòng khám.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 🔹 Tìm đúng cột combobox có Name = "Column8"
                var colPhong = dgvPhieuTiepNhan.Columns["Tenphong"] as DataGridViewComboBoxColumn;
                if (colPhong != null)
                {
                    colPhong.DataSource = _dsPhong;
                    colPhong.DisplayMember = "TenPhong"; // Hiển thị tên phòng
                    colPhong.ValueMember = "MaPhong";    // Giá trị thực tế
                    colPhong.DataPropertyName = "Maphong"; // ánh xạ thuộc tính trong DTO
                    colPhong.FlatStyle = FlatStyle.Flat;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phòng khám: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async  void QuanLyPhieuTiepNhan_Load(object sender, EventArgs e)
        {
            await LoadDanhSachPhongKhamAsync();
            await LoadTatCaPhieuTiepNhanAsync();
           
        }

        private void dgvPhieuTiepNhan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            dgvPhieuTiepNhan.ReadOnly = false; // ✅ Cho phép chỉnh sửa toàn bảng tạm thời

            // Chỉ cho phép sửa Triệu chứng và Tên phòng
            string[] editableColumns = { "Trieuchung", "Tenphong" }; // "Column8" là Tên phòng (ComboBoxColumn)

            foreach (DataGridViewColumn col in dgvPhieuTiepNhan.Columns)
            {
                if (editableColumns.Contains(col.Name))
                {
                    col.ReadOnly = false;
                    col.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else
                {
                    col.ReadOnly = true;
                    col.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private async void dgvPhieuTiepNhan_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Kiểm tra xem cột vừa thay đổi có phải là cột "Tenphong" (ComboBox)
                if (dgvPhieuTiepNhan.Columns[e.ColumnIndex].Name == "Tenphong" && e.RowIndex >= 0)
                {
                    // Lấy dòng hiện tại
                    var row = dgvPhieuTiepNhan.Rows[e.RowIndex];

                    // Lấy mã phòng từ combobox (ValueMember = MaPhong)
                    var maPhong = row.Cells["Tenphong"].Value?.ToString();

                    if (string.IsNullOrEmpty(maPhong)) return;

                    // ✅ Cập nhật cột Maphong
                    row.Cells["Maphong"].Value = maPhong;

                    // ✅ Gọi API để lấy STT theo phòng
                    int sttMoi = await _apiPhongKham.LaySTTTheoPhongAsync(maPhong);

                    // ✅ Cập nhật vào cột STT
                    row.Cells["STT"].Value = sttMoi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật STT theo phòng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLuuTT_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPhieuTiepNhan.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một dòng để lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var row = dgvPhieuTiepNhan.CurrentRow;
                string maptn = row.Cells["Maptn"].Value?.ToString();
                if (string.IsNullOrEmpty(maptn))
                {
                    MessageBox.Show("Không tìm thấy mã phiếu tiếp nhận.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string trieuchung = row.Cells["Trieuchung"].Value?.ToString();
                string maPhong = row.Cells["Maphong"].Value?.ToString();
                int stt = Convert.ToInt32(row.Cells["STT"].Value ?? 1);

                if (string.IsNullOrEmpty(maPhong))
                {
                    MessageBox.Show("Vui lòng chọn phòng khám.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new ChitietLichkhamDto
                {
                    Maptn = maptn,
                    Trieuchung = trieuchung,
                    Maphong = maPhong,
                    Stt = stt,
                    Ngaytiepnhan = DateTime.Now,
                    Manv = _nguoiDung?.MaNguoiDung
                };

                string ketQua = await _apiChiTiet.CapNhatChiTietLichKhamAsync(maptn, dto);

                if (ketQua != null)
                {
                    MessageBox.Show("Cập nhật phiếu tiếp nhận thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvPhieuTiepNhan.ReadOnly = true;

                    // 🧩 Cập nhật lại đúng ngữ cảnh hiển thị hiện tại
                    if (string.IsNullOrEmpty(txtTimKiem.Text.Trim()))
                    {
                        await LoadTatCaPhieuTiepNhanAsync();
                    }
                    else
                    {
                        var ketQuaTim = await _apiChiTiet.TimKiemChiTietLichKhamAsync(txtTimKiem.Text.Trim());
                        dgvPhieuTiepNhan.DataSource = ketQuaTim;
                    }
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu thông tin: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnClearTimKiem.Visible = !string.IsNullOrEmpty(txtTimKiem.Text);
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;
            await LoadTatCaPhieuTiepNhanAsync();
        }

        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();

                if (string.IsNullOrEmpty(keyword))
                {
                    await LoadTatCaPhieuTiepNhanAsync();
                    return;
                }

                var ketQua = await _apiChiTiet.TimKiemChiTietLichKhamAsync(keyword);

                if (ketQua == null || ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phiếu tiếp nhận phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dgvPhieuTiepNhan.DataSource = ketQua;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
