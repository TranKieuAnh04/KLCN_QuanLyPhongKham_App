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
    public partial class FormQuanLyPhieuTiepNhan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiChiTietLichKham _apiChiTiet = new ApiChiTietLichKham();
        private readonly ApiPhongKham _apiPhongKham = new ApiPhongKham();
        private List<PhongKhamDto> _dsPhong = new List<PhongKhamDto>();
        private System.Threading.CancellationTokenSource _searchTokenSourceChiTiet;
        //private List<DonViDto> _dsDonVi = new List<DonViDto>();
        private List<DonViPhongDto> _dsDonViPhong;

        public FormQuanLyPhieuTiepNhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            dgvPhieuTiepNhan.ReadOnly = true;
        }
        private async Task TaiDanhSachPhieuTiepNhanAsync()
        {
            try
            {
                // Lấy danh sách phiếu tiếp nhận
                var danhSach = await _apiChiTiet.LayTatCaChitietLichkhamAsync();

                if (danhSach == null || danhSach.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu phiếu tiếp nhận nào.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dgvPhieuTiepNhan.AutoGenerateColumns = false;
                dgvPhieuTiepNhan.DataSource = danhSach;

                // 🔹 Lấy danh sách phòng khám từ API
                var dsPhong = await _apiPhongKham.LayTatCaPhongKhamAsync(); // List<PhongKhamDto>

                // Gán dữ liệu cho ComboBox Mã phòng
                var colMaphong = (DataGridViewComboBoxColumn)dgvPhieuTiepNhan.Columns["Maphong"];
                colMaphong.DataSource = dsPhong;
                colMaphong.DisplayMember = "Maphong";  // hiển thị mã phòng
                colMaphong.ValueMember = "Maphong";    // giá trị thực tế cũng là mã phòng
                colMaphong.DataPropertyName = "Maphong"; // ánh xạ với DTO ChitietLichkhamDto
                colMaphong.FlatStyle = FlatStyle.Flat;

                // 🔹 Lấy danh sách đơn vị từ API (nếu cần)
                var dsDonVi = await _apiPhongKham.LayTatCaDonViAsync();
                var colTendonvi = (DataGridViewComboBoxColumn)dgvPhieuTiepNhan.Columns["Tendonvi"];
                colTendonvi.DataSource = dsDonVi;
                colTendonvi.DisplayMember = "Tendonvi";
                colTendonvi.ValueMember = "Madonvi";
                colTendonvi.DataPropertyName = "Madonvi";
                colTendonvi.FlatStyle = FlatStyle.Flat;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải phiếu tiếp nhận: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // ✅ Comparer để loại trùng khi gộp danh sách phòng
        public class PhongKhamComparer : IEqualityComparer<PhongKhamDto>
        {
            public bool Equals(PhongKhamDto x, PhongKhamDto y)
            {
                return x.Maphong == y.Maphong;
            }

            public int GetHashCode(PhongKhamDto obj)
            {
                return obj.Maphong?.GetHashCode() ?? 0;
            }
        }


        private async void FormQuanLyPhieuTiepNhan_Load(object sender, EventArgs e)
        {
            //await LoadDanhSachDonViAsync();
            //await LoadTatCaPhieuTiepNhanAsync();
            await TaiDanhSachPhieuTiepNhanAsync();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            dgvPhieuTiepNhan.ReadOnly = false; // ✅ Cho phép chỉnh sửa toàn bảng tạm thời

            // Chỉ cho phép sửa Triệu chứng và Tên phòng
            string[] editableColumns = { "Trieuchung", "Maphong","Tendonvi" }; // "Column8" là Tên phòng (ComboBoxColumn)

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
                        await TaiDanhSachPhieuTiepNhanAsync();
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
       
        private async void dgvPhieuTiepNhan_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                var row = dgvPhieuTiepNhan.Rows[e.RowIndex];
                var columnName = dgvPhieuTiepNhan.Columns[e.ColumnIndex].Name;

                if (columnName == "Tendonvi")
                {
                    // 👉 Lấy đúng MÃ ĐƠN VỊ, không phải tên
                    string maDonVi = row.Cells["Tendonvi"].Value?.ToString();
                    if (string.IsNullOrEmpty(maDonVi)) return;

                    // Lấy danh sách phòng theo mã đơn vị
                    var dsPhongTheoDonVi = await _apiPhongKham.LayPhongTheoDonViAsync(maDonVi);

                    var comboCell = row.Cells["Maphong"] as DataGridViewComboBoxCell;
                    if (dsPhongTheoDonVi != null && dsPhongTheoDonVi.Count > 0)
                    {
                        comboCell.DataSource = dsPhongTheoDonVi;
                        comboCell.DisplayMember = "Maphong";
                        comboCell.ValueMember = "Maphong";

                        // Gán giá trị mặc định
                        comboCell.Value = dsPhongTheoDonVi.First().Maphong;

                        // Cập nhật STT
                        int sttMoi = await _apiPhongKham.LaySTTTheoPhongAsync(dsPhongTheoDonVi.First().Maphong);
                        row.Cells["STT"].Value = sttMoi;
                    }
                    else
                    {
                        comboCell.DataSource = null;
                        comboCell.Value = null;
                        row.Cells["STT"].Value = null;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật Mã phòng/STT theo đơn vị: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            // btnClearTimKiem.Visible = !string.IsNullOrEmpty(txtTimKiem.Text);
            // Hiện/ẩn nút Clear
            btnClearTimKiem.Visible = !string.IsNullOrWhiteSpace(txtTimKiem.Text);

            // Hủy tìm kiếm cũ nếu đang gõ tiếp
            _searchTokenSourceChiTiet?.Cancel();
            _searchTokenSourceChiTiet = new System.Threading.CancellationTokenSource();
            var token = _searchTokenSourceChiTiet.Token;

            try
            {
                // Debounce 300ms
                await Task.Delay(300, token);

                string keyword = txtTimKiem.Text.Trim();

                // Nếu rỗng -> tải lại danh sách gốc
                if (string.IsNullOrEmpty(keyword))
                {
                    var danhSach = await _apiChiTiet.LayTatCaChitietLichkhamAsync();
                    dgvPhieuTiepNhan.DataSource = danhSach;
                    return;
                }

                // Gọi API tìm kiếm
                var danhSachKetQua = await _apiChiTiet.TimKiemChiTietLichKhamAsync(keyword);

                // Nếu không có kết quả -> giữ khung DataGridView trống
                if (danhSachKetQua == null || danhSachKetQua.Count == 0)
                {
                    dgvPhieuTiepNhan.DataSource = new List<ChitietLichkhamDto>();
                    return;
                }

                // Hiển thị kết quả tìm kiếm
                dgvPhieuTiepNhan.DataSource = danhSachKetQua;
            }
            catch (TaskCanceledException)
            {
                // Người dùng tiếp tục gõ -> bỏ qua tìm kiếm cũ
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm phiếu tiếp nhận: {ex.Message}",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;

        }



        private void dgvPhieuTiepNhan_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is ArgumentException)
            {
                // Bỏ qua lỗi ComboBoxCell value không hợp lệ
                e.ThrowException = false;
            }
        }

        private void dgvPhieuTiepNhan_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPhieuTiepNhan.IsCurrentCellDirty)
            {
                dgvPhieuTiepNhan.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private async void btnLuuTT_Click_1(object sender, EventArgs e)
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
                        await TaiDanhSachPhieuTiepNhanAsync();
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

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
