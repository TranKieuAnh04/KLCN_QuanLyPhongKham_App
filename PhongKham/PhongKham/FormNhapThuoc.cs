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

    public partial class FormNhapThuoc : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private int nguongCanhBao = 50; // mặc định số lượng tối thiểu
        private int tgHSD = 30;          // mặc định 30 ngày hạn

        
        public FormNhapThuoc( DangNhapResponse nguoiDung)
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
                MessageBox.Show($"Lỗi khi load danh mục thuốc: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhMucThuoc_CanhBao()
        {
            try
            {
                foreach (DataGridViewRow row in guna2DataGridViewDM_Thuoc.Rows)
                {
                    bool isSoLuongThap = false;
                    bool isSapHetHan = false;

                    // 🔹 Kiểm tra số lượng
                    if (row.Cells["SOLUONGTONN"].Value != null &&
                        int.TryParse(row.Cells["SOLUONGTONN"].Value.ToString(), out int soLuong))
                    {
                        if (soLuong < nguongCanhBao)
                            isSoLuongThap = true;
                    }

                    // 🔹 Kiểm tra hạn sử dụng
                    if (row.Cells["HSD"].Value != null &&
                        DateTime.TryParse(row.Cells["HSD"].Value.ToString(), out DateTime hsdDate))
                    {
                        var ngayConLai = (hsdDate - DateTime.Today).TotalDays;
                        if (ngayConLai <= tgHSD)
                            isSapHetHan = true;
                    }

                    // 🔹 Gán màu: ưu tiên cả hai
                    if (isSoLuongThap && isSapHetHan)
                    {
                        // Cả hai cảnh báo → màu cam
                        row.DefaultCellStyle.BackColor = Color.Orange;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                    else if (isSoLuongThap)
                    {
                        row.DefaultCellStyle.BackColor = Color.Yellow;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else if (isSapHetHan)
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi highlight thuốc cảnh báo: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void FormNhapThuoc_Load(object sender, EventArgs e)
        {
            this.Width = Screen.PrimaryScreen.WorkingArea.Width - 200;
            this.Height = Screen.PrimaryScreen.WorkingArea.Height - 100;

            this.Left = (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2;
            this.Top = (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2;
            await LoadDanhMucThuocAsync(); // 🔹 Gọi hàm load thuốc khi form load
            LoadDanhMucThuoc_CanhBao(); // 🔹 Gọi hàm load thuốc khi form load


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

        private async void guna2BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maThuoc = guna2TxtMaThuoc.Text.Trim();
                string tenThuoc = guna2TextTenThuoc.Text.Trim();
                string hsd = dateTimePickerHSD.Value.ToString("yyyy-MM-dd");
                int soLuong;
                if (!int.TryParse(guna2TextSL.Text.Trim(), out soLuong))
                {
                    MessageBox.Show("Số lượng thuốc phải là số hợp lệ!", "Lỗi nhập liệu",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal donGia = decimal.Parse(guna2TextDonGia.Text.Trim());
                string dvt = guna2CboDVT.SelectedItem?.ToString().Trim() ?? "";


                if (string.IsNullOrEmpty(maThuoc) || string.IsNullOrEmpty(tenThuoc) || string.IsNullOrEmpty(dvt))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin thuốc!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // ngăn không cho tiếp tục
                }


                // 🧠 Tạo đối tượng gửi đi
                var thuoc = new DanhMucThuocRequest
                {
                    mathuoc = maThuoc,
                    tenthuoc = tenThuoc,
                    hsd = hsd,
                    soluongton = soLuong,    // numericUpDownSL.Value
                    dongia = donGia,
                    donvitinh = dvt,
                    ngayCapNhat = DateTime.Now.ToString("yyyy-MM-dd")  // gửi ngày hiện tại
                };

                // ✅ 1️⃣ GỌI API LƯU TRƯỚC
                var api = new ApiToaThuoc();
                bool ketQua = await api.LuuThuocAsync(thuoc);


                if (ketQua)
                {
                    MessageBox.Show(" Lưu thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ 2️⃣ SAU ĐÓ MỚI LOAD LẠI DANH MỤC
                    await LoadDanhMucThuocAsync();
                    LoadDanhMucThuoc_CanhBao(); // 🔹 Gọi hàm load thuốc khi form load

                }
                else
                {
                    MessageBox.Show("Lưu thuốc thất bại khi gửi về Backend!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // 3️⃣ Reset form nhập

                guna2TextTenThuoc.Clear();
                guna2TextDonGia.Clear();
                guna2TextSL.Clear();
                guna2CboDVT.SelectedIndex = 0;
                dateTimePickerHSD.Value = DateTime.Now;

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
                MessageBox.Show($"Lỗi khi thêm thuốc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2BtnHuy_Click(object sender, EventArgs e)
        {
            var api = new ApiToaThuoc();
            string maThuocMoi = await api.TaoMaThuocMoiAsync();
            var dsThuoc = await api.LayDanhMucThuoc_DGAsync();


            if (!string.IsNullOrEmpty(maThuocMoi))
            {
                guna2TxtMaThuoc.Text = maThuocMoi;
            }
            else
            {
                guna2TxtMaThuoc.Text = "Không tạo được mã mới!";
            }
            //guna2TxtMaThuoc.Clear();
            guna2TextTenThuoc.Clear();
            guna2TextDonGia.Clear();

            guna2CboDVT.SelectedIndex = 0; // reset combobox
            dateTimePickerHSD.Value = DateTime.Now; // đặt lại ngày mặc định
            guna2TextSL.Clear();

            guna2TextTenThuoc.Focus(); // đưa con trỏ về textbox đầu tiên
        }

        private async void guna2BtnCapNhat_Click(object sender, EventArgs e)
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
                bool result = await api.CapNhatThuocAsync(model);

                if (result)
                {
                    MessageBox.Show(" Cập nhật thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tải lại danh sách thuốc sau khi cập nhật
                    await LoadDanhMucThuocAsync();
                    LoadDanhMucThuoc_CanhBao(); // 🔹 Gọi hàm load thuốc khi form load
                }
                else
                {
                    MessageBox.Show(" Cập nhật thất bại! Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật thuốc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2DataGridViewDM_Thuoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
            LoadDanhMucThuoc_CanhBao(); // 🔹 Gọi hàm load thuốc khi form load
        }

        private void guna2TxtCanhBao_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(guna2TxtCanhBao.Text, out int newNguong))
            {
                nguongCanhBao = newNguong;
            }
            else
            {
                nguongCanhBao = 50; // mặc định nếu nhập không hợp lệ
            }

            LoadDanhMucThuoc_CanhBao(); // highlight lại
        }

        private void guna2TxtTGHSD_TextChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng nhập có phải số nguyên không
            if (int.TryParse(guna2TxtTGHSD.Text.Trim(), out int tgNhap))
            {
                tgHSD = tgNhap; // cập nhật tgHSD mới
            }
            else
            {
                // Nếu không phải số, reset tgHSD về mặc định
                tgHSD = 30;

            }
            LoadDanhMucThuoc_CanhBao();
        }

        private async void guna2BtnXoaThuoc_Click(object sender, EventArgs e)
        {
            // Mặc định tgHSD = 30 nếu TextBox rỗng hoặc nhập sai
            int tgHSD = 30;
            if (!string.IsNullOrWhiteSpace(guna2TxtTGHSD.Text.Trim()) &&
                int.TryParse(guna2TxtTGHSD.Text.Trim(), out int tg))
            {
                tgHSD = tg;
            }

            try
            {
                var api = new ApiToaThuoc();
                bool result = await api.CapNhatSapHetHanAsync(tgHSD);

                if (result)
                {
                    MessageBox.Show("✅ Đã cập nhật thuốc sắp hết hạn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Load lại danh sách thuốc và highlight cảnh báo
                    await LoadDanhMucThuocAsync();
                    LoadDanhMucThuoc_CanhBao();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật thuốc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
