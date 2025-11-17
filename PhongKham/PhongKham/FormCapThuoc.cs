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
    public partial class FormCapThuoc : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiToaThuoc _api = new ApiToaThuoc();
        private List<ToaThuocDaThanhToanModel> _danhSachGoc = new List<ToaThuocDaThanhToanModel>();

        public FormCapThuoc(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        private void HienThiDanhSach(List<ToaThuocDaThanhToanModel> list)
        {
            guna2DataGridViewDS_BN_THUOC.Rows.Clear();

            foreach (var item in list)
            {
                int rowIndex = guna2DataGridViewDS_BN_THUOC.Rows.Add();
                guna2DataGridViewDS_BN_THUOC.Rows[rowIndex].Cells["MATT"].Value = item.matt;
                guna2DataGridViewDS_BN_THUOC.Rows[rowIndex].Cells["MABN"].Value = item.mabn;
                guna2DataGridViewDS_BN_THUOC.Rows[rowIndex].Cells["TENBN"].Value = item.tenbn;
            }
        }
        private async void FormCapThuoc_Load(object sender, EventArgs e)
        {
            try
            {
                // Gọi API
                _danhSachGoc = await _api.LayDanhSachDaThanhToanAsync();
                // Hiển thị
                HienThiDanhSach(_danhSachGoc);

                txtMaBN.Text = "";
                txtTenBN.Text = "";
                txtGioiTinh.Text = "";
                txtCCCD.Text = "";
                txtDiaChi.Text = "";
                txtSDT.Text = "";
                txtBHYT.Text = "";
                txtMaPK.Text = "";
                txtChuanDoan.Text = "";
                txtKetLuan.Text = "";

                txtMaTT.Text = "";
                txtGhiChu.Text = "";
                txtThanhTien.Text = "";
                txtTrangThai.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải dữ liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void guna2DataGridViewDS_BN_THUOC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Nếu click vào header hoặc ngoài vùng hợp lệ thì bỏ qua
                if (e.RowIndex < 0)
                    return;

                // Lấy mã toa thuốc từ dòng đang chọn
                string matt = guna2DataGridViewDS_BN_THUOC.Rows[e.RowIndex].Cells["MATT"].Value?.ToString();
                if (string.IsNullOrEmpty(matt))
                {
                    MessageBox.Show("Không tìm thấy mã toa thuốc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Gọi API lấy chi tiết toa thuốc
                var chiTiet = await _api.LayChiTietToaTheoMATTAsync(matt);

                if (chiTiet == null)
                {
                    MessageBox.Show("Không thể tải chi tiết toa thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Hiển thị thông tin vào các TextBox
                txtMaBN.Text = chiTiet.MABN;
                txtTenBN.Text = chiTiet.TENBN;
                txtGioiTinh.Text = chiTiet.GIOITINH;
                txtCCCD.Text = chiTiet.CCCD;
                txtDiaChi.Text = chiTiet.DIACHI;
                txtSDT.Text = chiTiet.SDT;
                txtBHYT.Text = chiTiet.THEBHYT;

                txtMaPK.Text = chiTiet.MAPK;
                txtChuanDoan.Text = chiTiet.CHANDOAN;
                txtKetLuan.Text = chiTiet.KETLUAN;

                txtMaTT.Text = chiTiet.MATT;
                txtGhiChu.Text = chiTiet.GHICHU;
                txtThanhTien.Text = chiTiet.THANHTIENTT?.ToString("N0") + " đ";
                txtTrangThai.Text = chiTiet.TRANGTHAI;

                // 🔹 Đổ danh sách thuốc vào DataGridView chi tiết
                guna2DataGridViewCT_Thuoc.Rows.Clear();
                foreach (var thuoc in chiTiet.DanhSachThuoc)
                {
                    int rowIndex = guna2DataGridViewCT_Thuoc.Rows.Add();
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["MATHUOC"].Value = thuoc.MATHUOC;
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["TENTHUOC"].Value = thuoc.TENTHUOC;
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["SONGAYUONG"].Value = thuoc.SONGAYUONG;
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["SANG"].Value = thuoc.SANG;
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["TRUA"].Value = thuoc.TRUA;
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["TOI"].Value = thuoc.TOI;
                    guna2DataGridViewCT_Thuoc.Rows[rowIndex].Cells["TONGSOLUONG"].Value = thuoc.TONGSOLUONG;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị chi tiết toa thuốc: {ex.Message}",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2TxtTimMaTT_TextChanged(object sender, EventArgs e)
        {
            string keyword = guna2TxtTimMaTT.Text.Trim().ToLower();

            // Nếu rỗng → Hiển thị lại toàn bộ
            if (string.IsNullOrEmpty(keyword))
            {
                HienThiDanhSach(_danhSachGoc);
                return;
            }

            // Lọc theo MATT, MABN, TENBN
            var ketQua = _danhSachGoc.Where(x =>
                x.matt.ToLower().Contains(keyword) ||
                x.mabn.ToLower().Contains(keyword) ||
                x.tenbn.ToLower().Contains(keyword)
            ).ToList();

            // Hiển thị danh sách lọc
            HienThiDanhSach(ketQua);
        }

        private async Task LoadDanhSachDaThanhToanAsync()
        {
            try
            {
                var danhSach = await _api.LayDanhSachDaThanhToanAsync();

                guna2DataGridViewDS_BN_THUOC.Rows.Clear();

                foreach (var item in danhSach)
                {
                    int rowIndex = guna2DataGridViewDS_BN_THUOC.Rows.Add();
                    guna2DataGridViewDS_BN_THUOC.Rows[rowIndex].Cells["MATT"].Value = item.matt;
                    guna2DataGridViewDS_BN_THUOC.Rows[rowIndex].Cells["MABN"].Value = item.mabn;
                    guna2DataGridViewDS_BN_THUOC.Rows[rowIndex].Cells["TENBN"].Value = item.tenbn;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách toa thuốc: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2BtnDaCapThuoc_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔹 1. Lấy mã toa thuốc từ ô nhập
                string matt = txtMaTT.Text.Trim();

                if (string.IsNullOrEmpty(matt))
                {
                    MessageBox.Show("Vui lòng nhập mã toa thuốc cần cấp phát!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //// 🔹 2. Gọi API cập nhật trạng thái
                //bool result = await _api.CapPhatThuocAsync(matt);

                //// 🔹 3. Kiểm tra kết quả trả về
                //if (result)
                //{
                //    MessageBox.Show($"Đã cập nhật toa thuốc {matt} thành 'Đã cấp phát thuốc'!",
                //                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //    // 🔹 4. Cập nhật trực tiếp trong bảng (nếu có dòng tương ứng)
                //    foreach (DataGridViewRow row in guna2DataGridViewDS_BN_THUOC.Rows)
                //    {
                //        if (row.Cells["MATT"].Value != null &&
                //            row.Cells["MATT"].Value.ToString().Equals(matt, StringComparison.OrdinalIgnoreCase))
                //        {
                //            if (guna2DataGridViewDS_BN_THUOC.Columns.Contains("TRANGTHAI"))
                //            {
                //                row.Cells["TRANGTHAI"].Value = "Đã cấp phát thuốc";
                //            }
                //            break;
                //        }
                //    }

                //    // 🔹 5. Xóa nội dung ô tìm kiếm (tuỳ bạn)
                //    guna2TxtTimMaTT.Clear();
                //}


                string result = await _api.CapPhatThuocAsync(matt);

                if (result == "OK")
                {
                    MessageBox.Show($"Đã cấp phát thuốc cho toa {matt}!",
                                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 🔹 4. Cập nhật trực tiếp trong bảng (nếu có dòng tương ứng)
                    foreach (DataGridViewRow row in guna2DataGridViewDS_BN_THUOC.Rows)
                    {
                        if (row.Cells["MATT"].Value != null &&
                            row.Cells["MATT"].Value.ToString().Equals(matt, StringComparison.OrdinalIgnoreCase))
                        {
                            if (guna2DataGridViewDS_BN_THUOC.Columns.Contains("TRANGTHAI"))
                            {
                                row.Cells["TRANGTHAI"].Value = "Đã cấp phát thuốc";
                            }
                            break;
                        }
                    }

                    // 🔹 5. Xóa nội dung ô tìm kiếm (tuỳ bạn)
                    guna2TxtTimMaTT.Clear();
                }
                else
                {
                    // Hiện ra nguyên message từ API (trong đó có thông báo 'không đủ tồn kho')
                    MessageBox.Show(result,
                                    "Không thể cấp phát thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Dừng lại, không reset form
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trong quá trình cập nhật: {ex.Message}",
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadDanhSachDaThanhToanAsync();
            // 1️⃣ Xóa nội dung textbox & label bệnh nhân
            txtMaBN.Text = "";
            txtTenBN.Text = "";
            txtGioiTinh.Text = "";
            txtCCCD.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = "";
            txtBHYT.Text = "";

            txtMaPK.Text = "";
            txtChuanDoan.Text = "";
            txtKetLuan.Text = "";

            txtMaTT.Text = "";
            txtGhiChu.Text = "";
            txtThanhTien.Text = "";
            txtTrangThai.Text = "";


            guna2TxtTimMaTT.Clear();

            // 2️⃣ Xóa bảng chi tiết thuốc
            guna2DataGridViewCT_Thuoc.Rows.Clear();
        }

        private async void guna2BtnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Xóa nội dung textbox & label bệnh nhân
                txtMaBN.Text = "";
                txtTenBN.Text = "";
                txtGioiTinh.Text = "";
                txtCCCD.Text = "";
                txtDiaChi.Text = "";
                txtSDT.Text = "";
                txtBHYT.Text = "";

                txtMaPK.Text = "";
                txtChuanDoan.Text = "";
                txtKetLuan.Text = "";

                txtMaTT.Text = "";
                txtGhiChu.Text = "";
                txtThanhTien.Text = "";
                txtTrangThai.Text = "";


                guna2TxtTimMaTT.Clear();

                // 2️⃣ Xóa bảng chi tiết thuốc
                guna2DataGridViewCT_Thuoc.Rows.Clear();

                // 3️⃣ Nạp lại danh sách toa thuốc như lúc đầu
                await LoadDanhSachDaThanhToanAsync();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới giao diện: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
