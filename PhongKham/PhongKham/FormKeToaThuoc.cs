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

    public partial class FormKeToaThuoc : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly string _maBN; // ✅ mã bệnh nhân được truyền vào
        private readonly string _maPK; // ✅ mã bệnh nhân được truyền vào
        private string maBS;
        private readonly ApiToaThuoc _apiToaThuoc = new ApiToaThuoc();
        public FormKeToaThuoc(string maBN, string maPK, DangNhapResponse nguoiDung, string mabs)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _maBN = maBN;
            _maPK = maPK;
            maBS = mabs;
        }

        private async void FormKeToaThuoc_Load(object sender, EventArgs e)
        {
            guna2TxtMaPK.Text = _maPK;             // Nếu muốn hiển thị mã PK luôn


            var apii = new ApiToaThuoc();
            string maTT = await apii.TaoMaTTMoiAsync();

            if (!string.IsNullOrEmpty(maTT))
                guna2TxtMaToa.Text = maTT;
            else
                MessageBox.Show("Không thể tạo mã toa thuốc mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);



            // 👉 Gọi danh sách thuốc đã kê
            var dsThuocDaKe = await apii.LayDanhSachThuocTheoBN_MaPK_NgayHTAsync(_maBN, _maPK);

            guna2DataGridViewCT_Thuoc.Rows.Clear();

            if (dsThuocDaKe.Count > 0)
            {
                foreach (var item in dsThuocDaKe)
                {
                    guna2DataGridViewCT_Thuoc.Rows.Add(
                        item.MATT,
                        item.MATHUOC,
                        item.TENTHUOC,
                        item.SONGAYUONG,
                        item.SANG,
                        item.TRUA,
                        item.TOI,
                        item.TONGSOLUONG

                    );
                }
            }

            numericUpDownSang.Value = 0;
            numericUpDownTrua.Value = 0;
            numericUpDownToi.Value = 0;
            guna2TxtSoNgayUong.Text = "0";
            guna2TxtTongThuoc.Text = "0";


            var dsThuoc = await apii.LayDanhMucThuoc_DGAsync();

            guna2DataGridViewDS_THUOC.Rows.Clear(); // Xóa dữ liệu cũ
            if (dsThuoc == null || dsThuoc.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu thuốc nào được trả về!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            foreach (var item in dsThuoc)
            {
                guna2DataGridViewDS_THUOC.Rows.Add(item.MaThuoc, item.TenThuoc);
            }

            if (guna2DataGridViewDS_THUOC.Rows.Count > 0)
            {
                // Lấy tên thuốc ở hàng đầu tiên (cột 1 là tên thuốc)
                guna2TxtTenThuoc.Text = guna2DataGridViewDS_THUOC.Rows[0].Cells[1].Value?.ToString() ?? "";
            }
        }

        private async  void guna2TxtTimThuoc_TextChanged(object sender, EventArgs e)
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
                    danhSachThuoc = await api.TimThuocTheoTenAsync(keyword);
                }

                // 🔹 Xóa dữ liệu cũ trên DataGridView
                guna2DataGridViewDS_THUOC.Rows.Clear();

                // 🔹 Hiển thị dữ liệu mới
                foreach (var item in danhSachThuoc)
                {
                    guna2DataGridViewDS_THUOC.Rows.Add(item.MaThuoc, item.TenThuoc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách thuốc: " + ex.Message, "Lỗi");
            }
        }
        private void TinhTongThuoc()
        {
            // Lấy giá trị từ các NumericUpDown
            int sang = (int)numericUpDownSang.Value;
            int trua = (int)numericUpDownTrua.Value;
            int toi = (int)numericUpDownToi.Value;

            // Lấy số ngày uống, nếu rỗng hoặc sai thì = 0
            int soNgay = 0;
            int.TryParse(guna2TxtSoNgayUong.Text, out soNgay);

            // Tính tổng thuốc = (sáng + trưa + tối) * ngày
            int tong = (sang + trua + toi) * soNgay;

            guna2TxtTongThuoc.Text = tong.ToString();
        }

        private void numericUpDownSang_ValueChanged(object sender, EventArgs e)
        {
            TinhTongThuoc();
        }

        private void numericUpDownTrua_ValueChanged(object sender, EventArgs e)
        {
            TinhTongThuoc();
        }

        private void numericUpDownToi_ValueChanged(object sender, EventArgs e)
        {
            TinhTongThuoc();
        }

        private void guna2DataGridViewDS_THUOC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra chỉ số hàng hợp lệ (không bấm vào header)
            if (e.RowIndex >= 0)
            {
                // Lấy hàng hiện tại
                DataGridViewRow row = guna2DataGridViewDS_THUOC.Rows[e.RowIndex];

                // Lấy dữ liệu từ cột "Tên thuốc" (ví dụ cột thứ 1)
                // Nếu bạn biết tên cột, nên dùng:
                // guna2TxtTenThuoc.Text = row.Cells["TENTHUOC"].Value.ToString();

                guna2TxtTenThuoc.Text = row.Cells[1].Value.ToString();  // Cột thứ 1 (index 1)
            }
        }

        private async void guna2BtnThemThuoc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(guna2TxtTenThuoc.Text))
            {
                MessageBox.Show("Vui lòng chọn thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maThuoc = guna2DataGridViewDS_THUOC.CurrentRow.Cells["MaThuoc"].Value?.ToString();
            int tongThuoc = int.Parse(guna2TxtTongThuoc.Text);

            // GỌI API KIỂM TRA SỐ LƯỢNG
            var api = new ApiToaThuoc();
            bool duThuoc = await api.KiemTraSoLuongThuoc(maThuoc, tongThuoc);
            if (!duThuoc)
            {
                // Không đủ thuốc => Thoát không thêm
                return;
            }

            // Nếu đủ thuốc => tiếp tục code cũ
            string maToaThuoc = guna2TxtMaToa.Text.Trim();
            string tenThuoc = guna2TxtTenThuoc.Text.Trim();
            int soNgayUong = int.Parse(guna2TxtSoNgayUong.Text);
            int sang = (int)numericUpDownSang.Value;
            int trua = (int)numericUpDownTrua.Value;
            int toi = (int)numericUpDownToi.Value;

            bool daTonTai = false;
            foreach (DataGridViewRow row in guna2DataGridViewCT_Thuoc.Rows)
            {
                if (row.Cells[2].Value != null && row.Cells[2].Value.ToString() == tenThuoc)
                {
                    int tongCu = int.Parse(row.Cells[7].Value.ToString());
                    int tongMoi = tongCu + tongThuoc;

                    // Kiểm tra lại lần nữa khi cộng thêm thuốc vào dòng cũ
                    bool duThuoc2 = await api.KiemTraSoLuongThuoc(maThuoc, tongMoi);
                    if (!duThuoc2)
                        return;

                    row.Cells[7].Value = tongMoi;
                    row.Cells[3].Value = (int)row.Cells[3].Value + soNgayUong;
                    row.Cells[4].Value = (int)row.Cells[4].Value + sang;
                    row.Cells[5].Value = (int)row.Cells[5].Value + trua;
                    row.Cells[6].Value = (int)row.Cells[6].Value + toi;

                    daTonTai = true;
                    break;
                }
            }

            if (!daTonTai)
            {
                guna2DataGridViewCT_Thuoc.Rows.Add(
                    maToaThuoc,
                    maThuoc,
                    tenThuoc,
                    soNgayUong,
                    sang,
                    trua,
                    toi,
                    tongThuoc
                );
            }

            numericUpDownSang.Value = 0;
            numericUpDownTrua.Value = 0;
            numericUpDownToi.Value = 0;
            guna2TxtSoNgayUong.Text = "0";
            guna2TxtTongThuoc.Text = "0";
        }

        private async void guna2BtnLuu_Click(object sender, EventArgs e)
        {
            guna2DataGridViewCT_Thuoc.EndEdit();

            if (guna2DataGridViewCT_Thuoc.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có thuốc nào trong toa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var api = new ApiToaThuoc();

            var model = new ToaThuocRequest
            {
                matt = guna2TxtMaToa.Text.Trim(),
                mapk = guna2TxtMaPK.Text.Trim(),
                mabn = _maBN,
                mabs = maBS,
                ghichu = guna2TextBtnGhiChu.Text.Trim(),
                trangthai = "Chưa thanh toán",
                danhSachThuoc = new List<ChiTietThuocRequest>()
            };

            foreach (DataGridViewRow row in guna2DataGridViewCT_Thuoc.Rows)
            {
                if (row.IsNewRow) continue;

                string maToaThuoc = row.Cells[0].Value?.ToString();
                string maThuoc = row.Cells[1].Value?.ToString();
                string tenThuoc = row.Cells[2].Value?.ToString();

                if (string.IsNullOrEmpty(maToaThuoc) || string.IsNullOrEmpty(tenThuoc))
                {
                    continue;
                }

                int soNgayUong = Convert.ToInt32(row.Cells[3].Value ?? 0);
                int sang = Convert.ToInt32(row.Cells[4].Value ?? 0);
                int trua = Convert.ToInt32(row.Cells[5].Value ?? 0);
                int toi = Convert.ToInt32(row.Cells[6].Value ?? 0);
                int tongSoLuong = (sang + trua + toi) * soNgayUong;


                model.danhSachThuoc.Add(new ChiTietThuocRequest
                {
                    MaThuoc = maThuoc,
                    SoNgayUong = soNgayUong,
                    Sang = sang,
                    Trua = trua,
                    Toi = toi,
                    TongSoLuong = tongSoLuong
                });
            }

            (bool isSuccess, string message) = await api.LuuToaThuocAsync(model);

            if (isSuccess)
            {
                MessageBox.Show("Lưu toa thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show($"Lưu thất bại!\nChi tiết: {message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void guna2DataGridViewCT_Thuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // tránh lỗi click tiêu đề

            DataGridViewRow row = guna2DataGridViewCT_Thuoc.Rows[e.RowIndex];

            guna2TxtMaToa.Text = row.Cells[0].Value?.ToString(); // MATT
            guna2TxtTenThuoc.Text = row.Cells[2].Value?.ToString(); // Tên thuốc
            guna2TxtSoNgayUong.Text = row.Cells[3].Value?.ToString(); // Số ngày uống
            guna2TxtTongThuoc.Text = row.Cells[7].Value?.ToString(); // Tổng số lượng

            // NumericUpDown cần convert về decimal
            numericUpDownSang.Value = Convert.ToDecimal(row.Cells[4].Value);
            numericUpDownTrua.Value = Convert.ToDecimal(row.Cells[5].Value);
            numericUpDownToi.Value = Convert.ToDecimal(row.Cells[6].Value);
        }

        private void guna2BtnCapNhat_Click(object sender, EventArgs e)
        {


            // Kiểm tra có dòng nào đang được chọn không
            if (guna2DataGridViewCT_Thuoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy dòng đang chọn
            DataGridViewRow row = guna2DataGridViewCT_Thuoc.CurrentRow;

            // Cập nhật giá trị vào row
            row.Cells[0].Value = guna2TxtMaToa.Text.Trim();              // MATT
            row.Cells[2].Value = guna2TxtTenThuoc.Text.Trim();           // Tên thuốc
            row.Cells[3].Value = int.Parse(guna2TxtSoNgayUong.Text);     // Số ngày uống
            row.Cells[4].Value = (int)numericUpDownSang.Value;           // Sáng
            row.Cells[5].Value = (int)numericUpDownTrua.Value;           // Trưa
            row.Cells[6].Value = (int)numericUpDownToi.Value;            // Tối
            row.Cells[7].Value = int.Parse(guna2TxtTongThuoc.Text);      // Tổng số lượng

            MessageBox.Show("Cập nhật thông tin thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);



            // Reset lại input
            numericUpDownSang.Value = 0;
            numericUpDownTrua.Value = 0;
            numericUpDownToi.Value = 0;
            guna2TxtSoNgayUong.Text = "0";
            guna2TxtTongThuoc.Text = "0";
        }

        private void guna2BtnXoaThuoc_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào được chọn không
            if (guna2DataGridViewCT_Thuoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận xóa
            DialogResult confirm = MessageBox.Show("Bạn có chắc muốn xóa thuốc này khỏi toa không?",
                                                  "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
                return;

            // Xóa dòng đang chọn
            guna2DataGridViewCT_Thuoc.Rows.Remove(guna2DataGridViewCT_Thuoc.CurrentRow);


            guna2TxtSoNgayUong.Text = "0";
            guna2TxtTongThuoc.Text = "0";

            numericUpDownSang.Value = 0;
            numericUpDownTrua.Value = 0;
            numericUpDownToi.Value = 0;
        }

        private void guna2TxtSoNgayUong_TextChanged(object sender, EventArgs e)
        {
            TinhTongThuoc();
        }
    }
}
