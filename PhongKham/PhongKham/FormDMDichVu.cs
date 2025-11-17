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
    public partial class FormDMDichVu : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        public FormDMDichVu(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        private void LoadDonViTinhCbo()
        {
            guna2CboDVT.Items.Clear(); // Xóa dữ liệu cũ nếu có
            guna2CboDVT.Items.AddRange(new string[]
            {
        "viên",
        "vỉ",
        "gói",
        "ống",
        "tuýp",
        "chai"
            });

            guna2CboDVT.SelectedIndex = 0; // ✅ Mặc định chọn mục đầu tiên (viên)

        }
        private async Task LoadDanhMucThuocAsync()
        {

            try
            {
                var api = new ApiToaThuoc();
                var dsThuoc = await api.LayDanhMucThuoc_DGAsync();

                guna2DataGridViewDM_Thuoc.Rows.Clear();

                foreach (var t in dsThuoc)
                {
                    // ✅ Xử lý HSD: chuyển sang dd/MM/yyyy nếu hợp lệ
                    string hsdFormat = t.hsd;
                    if (DateTime.TryParse(t.hsd, out DateTime hsdDate))
                    {
                        hsdFormat = hsdDate.ToString("dd/MM/yyyy");
                    }

                    // ✅ Xử lý HSD: chuyển sang dd/MM/yyyy nếu hợp lệ
                    string ngayCapNhatFormat = t.ngayCapNhat;
                    if (DateTime.TryParse(t.ngayCapNhat, out DateTime ngayCapNhatDate))
                    {
                        ngayCapNhatFormat = ngayCapNhatDate.ToString("dd/MM/yyyy");
                    }

                    // ✅ Xử lý Đơn giá: format dạng 1.000 đ
                    string donGiaFormat = string.Format("{0:N0} đ", t.DonGia);

                    // ✅ Thêm dòng vào DataGridView
                    guna2DataGridViewDM_Thuoc.Rows.Add(
                        t.MaThuoc,
                        t.TenThuoc,
                        hsdFormat,
                        t.SOLUONGTON,
                        donGiaFormat,
                        t.donvitinh,
                        ngayCapNhatFormat
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh mục thuốc: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadDanhMucDichVuAsync()
        {
            try
            {
                guna2DataGridViewDM_DV.Rows.Clear(); // Xóa dữ liệu cũ

                var api = new ApiPhieuChiDinh();
                var dsDichVu = await api.LayDanhMucDichVuGiaMoiNhatAsync();

                if (dsDichVu == null || dsDichVu.Count == 0)
                    return;



                foreach (var dv in dsDichVu)
                {
                    // ✅ Xử lý HSD: chuyển sang dd/MM/yyyy nếu hợp lệ
                    string ngayCapNhatFormat = dv.NgayCapNhat;
                    if (DateTime.TryParse(dv.NgayCapNhat, out DateTime NgayCapNhatDate))
                    {
                        ngayCapNhatFormat = NgayCapNhatDate.ToString("dd/MM/yyyy");
                    }

                    // ✅ Xử lý Đơn giá: format dạng 1.000 đ
                    string donGiaFormat = string.Format("{0:N0} đ", dv.DonGia);

                    guna2DataGridViewDM_DV.Rows.Add(
                        dv.Madv,
                        dv.Tendv,
                        donGiaFormat,
                        ngayCapNhatFormat
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục dịch vụ: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private async void FormDMDichVu_Load(object sender, EventArgs e)
        {
            await LoadDanhMucDichVuAsync();
            await LoadDanhMucThuocAsync(); // 🔹 Gọi hàm load thuốc khi form load
            try
            {
                var api = new ApiToaThuoc();
                string maThuocMoi = await api.TaoMaThuocMoiAsync();
                if (!string.IsNullOrEmpty(maThuocMoi))
                {
                    guna2TxtMaThuoc.Text = maThuocMoi;
                }
                else
                {
                    guna2TxtMaThuoc.Text = "Không tạo được mã mới!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo mã thuốc mới: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 🔹 Load dữ liệu combobox đơn vị tính
            LoadDonViTinhCbo();
        }

        private async void guna2BtnCapNhatThuoc_Click(object sender, EventArgs e)
        {
            int soLuong = 0;
            if (!int.TryParse(guna2TextSL.Text.Trim(), out soLuong))
            {
                MessageBox.Show("Số lượng thuốc phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔹 Lấy dữ liệu từ form
                var model = new ThuocDto
                {
                    MaThuoc = guna2TxtMaThuoc.Text.Trim(),
                    TenThuoc = guna2TextTenThuoc.Text.Trim(),
                    hsd = dateTimePickerHSD.Value.ToString("yyyy-MM-dd"),
                    // 🔹 Thêm dòng này để gửi ngày cập nhật
                    ngayCapNhat = DateTime.Now.ToString("yyyy-MM-dd"), // ✅ Bắt buộc theo BE
                    SOLUONGTON = soLuong,
                    DonGia = decimal.TryParse(guna2TextDonGia.Text.Trim(), out var gia) ? gia : 0,

                    donvitinh = guna2CboDVT.SelectedItem?.ToString().Trim() ?? ""

                };

                if (string.IsNullOrEmpty(model.MaThuoc))
                {
                    MessageBox.Show("Vui lòng chọn thuốc cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Gọi API cập nhật thuốc
                var api = new ApiToaThuoc();
                bool result = await api.CapNhatThuoc_QLAsync(model);

                if (result)
                {
                    MessageBox.Show(" Cập nhật thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tải lại danh sách thuốc sau khi cập nhật
                    await LoadDanhMucThuocAsync();

                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật thuốc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2DataGridViewDM_Thuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var row = guna2DataGridViewDM_Thuoc.Rows[e.RowIndex];
                string maThuoc = row.Cells["MATHUOC"].Value?.ToString();
                if (string.IsNullOrEmpty(maThuoc)) return;

                var api = new ApiToaThuoc();
                var thuoc = await api.LayChiTietThuocAsync(maThuoc);
                if (thuoc != null)
                {
                    // TextBox
                    guna2TxtMaThuoc.Text = thuoc.MATHUOC ?? "";
                    guna2TextTenThuoc.Text = thuoc.TENTHUOC ?? "";
                    guna2TextDonGia.Text = Math.Round(thuoc.DONGIA).ToString("0", System.Globalization.CultureInfo.InvariantCulture);


                    // Gán số lượng tồn hiện tại cho textbox
                    guna2TextSL.Text = thuoc.SOLUONGTON.ToString();


                    guna2CboDVT.DropDownStyle = ComboBoxStyle.DropDownList;

                    if (!string.IsNullOrWhiteSpace(thuoc.DONVITINH))
                    {
                        // Tìm vị trí item khớp (không phân biệt hoa thường)
                        int index = guna2CboDVT.Items
                            .Cast<string>()
                            .ToList()
                            .FindIndex(x => x.Equals(thuoc.DONVITINH, StringComparison.OrdinalIgnoreCase));

                        if (index >= 0)
                        {
                            guna2CboDVT.SelectedIndex = index;
                        }
                        else
                        {
                            // Nếu DVT từ BE chưa có trong list thì thêm vào và chọn
                            guna2CboDVT.Items.Add(thuoc.DONVITINH);
                            guna2CboDVT.SelectedItem = thuoc.DONVITINH;
                        }
                    }


                    // Hạn sử dụng
                    if (DateTime.TryParse(thuoc.HSD, out DateTime hsd))
                        dateTimePickerHSD.Value = hsd;
                }
                else
                {
                    MessageBox.Show("Không lấy được chi tiết thuốc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy chi tiết thuốc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2TxtTimThuoc_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = guna2TxtTimThuoc.Text.Trim();
                var api = new ApiToaThuoc();

                List<ThuocDto> danhSachThuoc;

                if (string.IsNullOrEmpty(keyword))
                {
                    // 🔹 Nếu ô tìm kiếm trống → hiển thị toàn bộ danh sách thuốc

                    danhSachThuoc = await api.LayDanhMucThuoc_DGAsync();
                }
                else
                {
                    // 🔹 Nếu có từ khóa => tìm theo tên
                    danhSachThuoc = await api.TimThuocTheoTenQLAsync(keyword);
                }

                // 🔹 Xóa dữ liệu cũ trên DataGridView
                guna2DataGridViewDM_Thuoc.Rows.Clear();

                //// 🔹 Hiển thị dữ liệu mới
                //foreach (var item in danhSachThuoc)
                //{
                //    guna2DataGridViewDM_Thuoc.Rows.Add(item.MaThuoc, item.TenThuoc, item.hsd, item.SOLUONGTON, item.DonGia, item.donvitinh);
                //}

                foreach (var t in danhSachThuoc)
                {
                    // ✅ Xử lý HSD: chuyển sang dd/MM/yyyy nếu hợp lệ
                    string hsdFormat = t.hsd;
                    if (DateTime.TryParse(t.hsd, out DateTime hsdDate))
                    {
                        hsdFormat = hsdDate.ToString("dd/MM/yyyy");
                    }

                    // ✅ Xử lý Đơn giá: format dạng 1.000 đ
                    string donGiaFormat = string.Format("{0:N0} đ", t.DonGia);

                    // ✅ Thêm dòng vào DataGridView
                    guna2DataGridViewDM_Thuoc.Rows.Add(
                        t.MaThuoc,
                        t.TenThuoc,
                        hsdFormat,
                        t.SOLUONGTON,
                        donGiaFormat,
                        t.donvitinh
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách thuốc: " + ex.Message, "Lỗi");
            }
        }

        private async void guna2DataGridViewDM_DV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string madv = guna2DataGridViewDM_DV.Rows[e.RowIndex].Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(madv)) return;

            var api = new ApiPhieuChiDinh();
            var dv = await api.LayChiTietDichVuTheoMaAsync(madv);

            if (dv == null) return;


            guna2TxtMaDV.Text = dv.Madv;
            guna2TxtTenDV.Text = dv.Tendv;
            //guna2TxtDonGia.Text = dv.DonGia.ToString();
            //guna2TxtDonGia.Text = dv.DonGia.ToString("N0"); // => format "120,000"
            guna2TxtDonGia.Text = Math.Round(dv.DonGia).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
            
            if (!string.IsNullOrEmpty(dv.NgayCapNhat))
                dateTimePickerNCN_DV.Value = DateTime.Parse(dv.NgayCapNhat);
        }

        private async void guna2BtnCapNhat_DV_Click(object sender, EventArgs e)
        {
            var dv = new DichVuDto
            {
                Madv = guna2TxtMaDV.Text.Trim(),
                Tendv = guna2TxtTenDV.Text.Trim(),
                DonGia = decimal.Parse(guna2TxtDonGia.Text.Trim()),
                NgayCapNhat = dateTimePickerNCN_DV.Value.ToString("yyyy-MM-dd")
            };

            var api = new ApiPhieuChiDinh();
            bool ok = await api.CapNhatGiaDichVuAsync(dv);

            if (ok)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDanhMucDichVuAsync(); // Load lại bảng
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
