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
    public partial class FormQuanLyKhamBenh : Form
    {
        private Form currentChildForm;
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiPhieuKham _api = new ApiPhieuKham();
        private List<ChuaKhamDto> _dsChuaKham = new List<ChuaKhamDto>();
        private readonly FormBacSi _formCha;
        private readonly TrangChuTruongKhoa _formChaTK;
        public FormQuanLyKhamBenh(DangNhapResponse nguoiDung, FormBacSi formCha)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formCha = formCha;
            _formChaTK = null; // không dùng
        }

        // ✅ 2. Trưởng khoa gọi form này
        public FormQuanLyKhamBenh(DangNhapResponse nguoiDung, TrangChuTruongKhoa formChaTK)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formChaTK = formChaTK;
            _formCha = null; // không dùng
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            //OpenChildForm(new pnlLichSuKham());
        }
        // Hàm mở form con trong panel
        private void OpenChildForm(Form childForm)
        {
            // Nếu có form con đang mở thì đóng nó
            if (currentChildForm != null)
                currentChildForm.Close();

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlPhieuKhamChung.Controls.Clear(); // Xóa các control cũ
            pnlPhieuKhamChung.Controls.Add(childForm);
            pnlPhieuKhamChung.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HienThiDanhSachBenhNhan(List<ChuaKhamDto> danhSach)
        {
            guna2DataGridViewDS_BN.Rows.Clear();

            foreach (var item in danhSach)
            {
                guna2DataGridViewDS_BN.Rows.Add(
                    item.STT,
                    item.MaBN,
                    item.TenBN
                );
            }
        }
        private void btnKhamDV_Click(object sender, EventArgs e)
        {
            //OpenChildForm(new FormLapPhieuChiDinh());
        }

        private void btnKeToa_Click(object sender, EventArgs e)
        {
            //OpenChildForm(new FormKeToaThuoc());
        }

        private void btnLichSuKham_Click(object sender, EventArgs e)
        {
           // OpenChildForm(new FormLichSuKham());
        }

        private async void FormQuanLyKhamBenh_Load(object sender, EventArgs e)
        {
            // 🔹 Lấy mã BN hiện tại từ TextBox
            string maBN = guna2TxtMaBN.Text?.Trim();

            try
            {
                // Lấy mã bác sĩ từ tài khoản đang đăng nhập
                string maBacSi = _nguoiDung.MaNguoiDung; // ✅ Chính là MABS

                // Gọi API mới
                var dsChuaKham = await _api.LayDanhSachChuaKhamTheoBacSiAsync(maBacSi);
                _dsChuaKham = dsChuaKham;

                HienThiDanhSachBenhNhan(_dsChuaKham);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void guna2DataGridViewDS_BN_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                // 🔹 Lấy STT trong grid
                int stt = Convert.ToInt32(guna2DataGridViewDS_BN.Rows[e.RowIndex].Cells[0].Value);

                // 🔹 Tìm bệnh nhân tương ứng trong danh sách đã load
                var bn = _dsChuaKham.FirstOrDefault(x => x.STT == stt);
                if (bn == null) return;

                // 🧩 Đổ thông tin bệnh nhân ra các TextBox
                guna2TxtMaBN.Text = bn.MaBN;
                guna2TxtTenBN.Text = bn.TenBN;
                guna2TxtNgaySinh.Text = bn.NgaySinh?.ToString("dd/MM/yyyy") ?? "";
                guna2TxtGioiTinh.Text = bn.GioiTinh;
                guna2TxtDiaChi.Text = bn.DiaChi;
                guna2TxtCCCD.Text = bn.CCCD;
                guna2TxtTheBHYT.Text = bn.TheBHYT;


                // 🔹 Tạo instance API
                var api = new ApiPhieuKham();

                // 🧠 Kiểm tra phiếu khám chưa hoàn tất
                string maPK = await api.KiemTraPhieuChuaHoanTatAsync(bn.MaBN);

                if (!string.IsNullOrEmpty(maPK))
                {
                    // ✅ Có phiếu chưa hoàn tất → sử dụng mã đó
                    guna2TxtMaPK.Text = maPK;
                    MessageBox.Show($"Bệnh nhân {bn.MaBN} có phiếu khám chưa hoàn tất: {maPK}",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // 🆕 Không có phiếu chưa hoàn tất → tạo mã phiếu mới
                    string maMoi = await api.TaoMaPKMoiAsync();
                    guna2TxtMaPK.Text = maMoi;

                    //MessageBox.Show($"Bệnh nhân {bn.MaBN} chưa có phiếu khám chưa hoàn tất.\n→ Tạo phiếu mới: {maMoi}",
                    //"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xử lý click: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 🔹 Mở form con và truyền mã bệnh nhân
            OpenChildForm(new FormLichSuKham(guna2TxtMaBN.Text));
        }

        private void btnLichSuKham_Click_1(object sender, EventArgs e)
        {
            // 🔹 Lấy mã BN hiện tại từ TextBox
            string maBN = guna2TxtMaBN.Text?.Trim();

            if (string.IsNullOrEmpty(maBN))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân trước khi xem lịch sử khám.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 Mở form con và truyền mã bệnh nhân
            OpenChildForm(new FormLichSuKham(maBN));
        }

        private void btnKhamDV_Click_1(object sender, EventArgs e)
        {
            string maBN = guna2TxtMaBN.Text?.Trim();
            string maPK = guna2TxtMaPK.Text?.Trim();

            if (string.IsNullOrEmpty(maBN))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân trước khi xem lịch sử khám.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenChildForm(new FormLapPhieuChiDinh(maBN, maPK, _nguoiDung));
        }

        private void btnKeToa_Click_1(object sender, EventArgs e)
        {
            string maBS = _nguoiDung.MaNguoiDung;
            // 🔹 Lấy mã BN hiện tại từ TextBox
            string maBN = guna2TxtMaBN.Text?.Trim();
            string maPK = guna2TxtMaPK.Text?.Trim();
            if (string.IsNullOrEmpty(maBN))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân trước khi xem lịch sử khám.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenChildForm(new FormKeToaThuoc(maBN, maPK, _nguoiDung, maBS));
        }

        private async void guna2BtnLuu_Click(object sender, EventArgs e)
        {
            string chuanDoan = guna2TxtChuanDoan.Text?.Trim();
            string ketLuan = guna2TxtChuanDoan.Text?.Trim();

            if (string.IsNullOrEmpty(chuanDoan) || string.IsNullOrEmpty(ketLuan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ chuẩn đoán và kết luận.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maBN = guna2TxtMaBN.Text?.Trim();
            if (string.IsNullOrWhiteSpace(guna2TxtMaPK.Text) || string.IsNullOrWhiteSpace(guna2TxtMaBN.Text))
            {

                MessageBox.Show("Vui lòng nhập đầy đủ Mã PK và Mã BN!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var api = new ApiPhieuKham();
                string maBS = _nguoiDung.MaNguoiDung;

                PHIEUKHAMBENH pk = new PHIEUKHAMBENH
                {
                    MAPK = guna2TxtMaPK.Text.Trim(),
                    MABN = guna2TxtMaBN.Text.Trim(),
                    MABS = maBS,
                    CHANDOAN = guna2TxtChuanDoan.Text.Trim(),
                    KETLUAN = guna2TextBtnKetLuan.Text.Trim()
                };

                string result = await api.LuuPhieuKhamAsync(pk);

                if (result.Contains("✅"))
                {
                    MessageBox.Show("Lưu phiếu khám thành công và cập nhật trạng thái!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                    // 🧹 Xóa nội dung 2 textbox sau khi lưu
                    guna2TxtChuanDoan.Clear();
                    guna2TextBtnKetLuan.Clear();


                    var dsChuaKham = await _api.LayDanhSachChuaKhamTheoBacSiAsync(maBS);
                    //_dsChuaKham = dsChuaKham;    // ✅ Lưu lại để dùng khi click

                    HienThiDanhSachBenhNhan(dsChuaKham);
                }
                else
                {
                    MessageBox.Show(result, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu khám: " + ex.Message,
                  "Lỗi",
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Error);

            }
            guna2TxtMaBN.Clear();
            guna2TxtTenBN.Clear();
            guna2TxtMaPK.Clear();
            guna2TxtNgaySinh.Clear();
            guna2TxtGioiTinh.Clear();
            guna2TxtDiaChi.Clear();
            guna2TxtCCCD.Clear();
            guna2TxtTheBHYT.Clear();

            // Đóng form con nếu đang mở
            if (currentChildForm != null)
            {
                currentChildForm.Close();
                currentChildForm = null;
                pnlPhieuKhamChung.Controls.Clear();
            }

            //// Khóa các nút chức năng vì chưa chọn BN mới
            //btnKhamDV.Enabled = false;
            //btnKeToa.Enabled = false;
            //btnLichSuKham.Enabled = false;
        }

        private async void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string maBacSi = _nguoiDung.MaNguoiDung; // ✅ MABS từ đăng nhập

            // Nếu rỗng → load lại danh sách ban đầu theo bác sĩ
            if (string.IsNullOrEmpty(keyword))
            {
                var ds = await _api.LayDanhSachChuaKhamTheoBacSiAsync(maBacSi);
                _dsChuaKham = ds;
            }
            else
            {
                _dsChuaKham = await _api.TimKiemTheoBacSiAsync(maBacSi, keyword);
            }
            HienThiDanhSachBenhNhan(_dsChuaKham);
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            // Lấy mã bác sĩ từ tài khoản đang đăng nhập
            string maBacSi = _nguoiDung.MaNguoiDung; // ✅ Chính là MABS

            // Gọi API mới
            var dsChuaKham = await _api.LayDanhSachChuaKhamTheoBacSiAsync(maBacSi);
            _dsChuaKham = dsChuaKham;

            HienThiDanhSachBenhNhan(_dsChuaKham);

        }
    }
}
