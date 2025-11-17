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
    public partial class TaoHoSoB1 : Form
    {
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private string _maBN;          // Mã bệnh nhân nếu tạo từ lịch hẹn
        private bool _isFromLichHen;
        private readonly DangNhapResponse _nguoiDung;
        public string _maDK;
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();
        private TaoHoSoData _data;
      
        // ✅ Constructor chính duy nhất
        public TaoHoSoB1(
         DangNhapResponse nguoiDung,
         bool isFromLichHen = false,
         string maBN = null,
         string maDK = null,
         TaoHoSoData data = null)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _isFromLichHen = isFromLichHen;
            _maBN = maBN;
            _maDK = maDK;
            _data = data;
        }

        // ✅ Hàm lấy giới tính (nếu bạn cần dùng để lưu)
        private string LayGioiTinh()
        {
            if (rdoNam.Checked)
                return "Nam";
            if (rdoNu.Checked)
                return "Nữ";
            return "Khác";
        }
        private async  void TaoHoSoB1_Load(object sender, EventArgs e)
        {
            //// ============================
            //// 🔹 HIỂN THỊ TÊN NGƯỜI ĐĂNG NHẬP
            //// ============================
            //if (_nguoiDung != null)
            //{
            //    lblTenNV.Text = $"{_nguoiDung.MaNguoiDung} - {_nguoiDung.HoTen}";
            //}

            //// ======================================================
            //// Nếu mở từ lịch hẹn
            //// ======================================================
            //if (_isFromLichHen && !string.IsNullOrEmpty(_maBN))
            //{

            //    var bn = await _apiBenhNhan.LayBenhNhanTheoMaAsync(_maBN); // Gọi API

            //    if (bn != null)
            //    {
            //        Console.WriteLine($"BHYT từ API: '{bn.TheBHYT}'");
            //        txtMaBN.Text = bn.MaBN;
            //        txtTenBN.Text = bn.TenBN;
            //        txtDiaChi.Text = bn.DiaChi;
            //        txtSDT.Text = bn.SDT;
            //        txtEmail.Text = bn.Email;
            //        txtCCCD.Text = bn.CCCD;
            //        txtTheBHYT.Text = bn.TheBHYT ?? ""; // hoặc tùy cách deserialize


            //        // ✅ Giới tính
            //        if (!string.IsNullOrEmpty(bn.GioiTinh))
            //        {
            //            if (bn.GioiTinh.Trim().ToLower() == "nam")
            //                rdoNam.Checked = true;
            //            else if (bn.GioiTinh.Trim().ToLower() == "nữ")
            //                rdoNu.Checked = true;
            //            else
            //            {
            //                rdoNam.Checked = false;
            //                rdoNu.Checked = false;
            //            }
            //        }

            //        // ✅ Ngày sinh
            //        if (bn.NgaySinh.HasValue)
            //            dtpNgaySinh.Value = bn.NgaySinh.Value;
            //        else
            //            dtpNgaySinh.Value = DateTime.Now;

            //        // 🔹 Ẩn thanh tìm kiếm và nút tìm kiếm
            //        txtTimKiem.Visible = false;
            //        btnTimKiem.Visible = false;
            //    }
            //}
            //else
            //{
            //    // ======================================================
            //    // Tạo mới hồ sơ khám trực tiếp
            //    // ======================================================
            //    dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            //    dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            //    dtpNgaySinh.Value = DateTime.Now.AddYears(-20);
            //    rdoNam.Checked = true;

            //    txtTimKiem.Visible = true;
            //    btnTimKiem.Visible = true;

            //    // ✅ Gọi API sinh mã BN tự động
            //    string maMoi = await _apiBenhNhan.TaoMaBenhNhanMoiAsync();
            //    if (!string.IsNullOrEmpty(maMoi))
            //    {
            //        txtMaBN.Text = maMoi;
            //        txtMaBN.ReadOnly = true; // Không cho nhập tay
            //    }
            //    else
            //    {
            //        MessageBox.Show("Không thể lấy mã bệnh nhân mới. Vui lòng thử lại sau!",
            //            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}

            // 🔹 Hiển thị tên người đăng nhập
            if (_nguoiDung != null)
            {
                lblTenNV.Text = $"{_nguoiDung.MaNguoiDung} - {_nguoiDung.HoTen}";
            }

            // ======================================================
            // 🔹 1️⃣ Nếu mở từ bệnh nhân cũ (đăng ký khám mới)
            // ======================================================
            if (!_isFromLichHen && !string.IsNullOrEmpty(_maBN))
            {
                var bn = await _apiBenhNhan.LayBenhNhanTheoMaAsync(_maBN);
                if (bn != null)
                {
                    txtMaBN.Text = bn.MaBN;
                    txtTenBN.Text = bn.TenBN;
                    txtDiaChi.Text = bn.DiaChi;
                    txtSDT.Text = bn.SDT;
                    txtEmail.Text = bn.Email;
                    txtCCCD.Text = bn.CCCD;
                    txtTheBHYT.Text = bn.TheBHYT ?? "";

                    if (!string.IsNullOrEmpty(bn.GioiTinh))
                    {
                        string gt = bn.GioiTinh.Trim().ToLower();
                        rdoNam.Checked = gt == "nam";
                        rdoNu.Checked = gt == "nữ";
                    }

                    if (bn.NgaySinh.HasValue)
                        dtpNgaySinh.Value = bn.NgaySinh.Value;
                    else
                        dtpNgaySinh.Value = DateTime.Now;

                    // Ẩn phần tìm kiếm (vì là bệnh nhân đã có)
                    txtTimKiem.Visible = false;
                    btnTimKiem.Visible = false;
                }
                else
                {
                    MessageBox.Show("Không tải được thông tin bệnh nhân!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // ======================================================
            // 🔹 2️⃣ Nếu mở từ lịch hẹn
            // ======================================================
            if (_isFromLichHen && !string.IsNullOrEmpty(_maBN))
            {
                var bn = await _apiBenhNhan.LayBenhNhanTheoMaAsync(_maBN);
                if (bn != null)
                {
                    txtMaBN.Text = bn.MaBN;
                    txtTenBN.Text = bn.TenBN;
                    txtDiaChi.Text = bn.DiaChi;
                    txtSDT.Text = bn.SDT;
                    txtEmail.Text = bn.Email;
                    txtCCCD.Text = bn.CCCD;
                    txtTheBHYT.Text = bn.TheBHYT ?? "";

                    if (!string.IsNullOrEmpty(bn.GioiTinh))
                    {
                        string gt = bn.GioiTinh.Trim().ToLower();
                        rdoNam.Checked = gt == "nam";
                        rdoNu.Checked = gt == "nữ";
                    }

                    if (bn.NgaySinh.HasValue)
                        dtpNgaySinh.Value = bn.NgaySinh.Value;
                    else
                        dtpNgaySinh.Value = DateTime.Now;

                    txtTimKiem.Visible = false;
                    btnTimKiem.Visible = false;
                }
                return;
            }

            // ======================================================
            // 🔹 3️⃣ Trường hợp tạo mới hoàn toàn
            // ======================================================
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Value = DateTime.Now.AddYears(-20);
            rdoNam.Checked = true;

            txtTimKiem.Visible = true;
            btnTimKiem.Visible = true;

            string maMoi = await _apiBenhNhan.TaoMaBenhNhanMoiAsync();
            if (!string.IsNullOrEmpty(maMoi))
            {
                txtMaBN.Text = maMoi;
                txtMaBN.ReadOnly = true;
            }
            else
            {
                MessageBox.Show("Không thể lấy mã bệnh nhân mới. Vui lòng thử lại sau!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



       
        private void btnTiepTheo_Click(object sender, EventArgs e)
        {
            if (_data == null)
                _data = new TaoHoSoData();

            // Gán dữ liệu nhập từ form vào _data
            _data.TenBN = txtTenBN.Text;
            _data.GioiTinh = LayGioiTinh();
            _data.NgaySinh = dtpNgaySinh.Value;
            _data.DiaChi = txtDiaChi.Text;
            _data.SDT = txtSDT.Text;
            _data.Email = txtEmail.Text;
            _data.TheBHYT = txtTheBHYT.Text;
            _data.CCCD = txtCCCD.Text;

            // Tạo form bước 2
            TaoHoSoB2 form2 = new TaoHoSoB2(
    maBN: _maBN,
    nguoiDung: _nguoiDung,
    data: _data,
    panelStepChung: panelStepChung,   // ✅ thêm panelStepChung
    maDK: _maDK,
    isFromLichHen: _isFromLichHen
);


            form2.TopLevel = false;
            form2.FormBorderStyle = FormBorderStyle.None;
            form2.Dock = DockStyle.Fill;

            // Nhúng form2 vào panelStepChung
            panelStepChung.Controls.Clear();
            panelStepChung.Controls.Add(form2);
            form2.Show();

            // ✅ Cập nhật thanh tiến trình và màu chữ bước
            lblStep1.ForeColor = Color.Gray;
            lblStep2.ForeColor = Color.Blue;
            lblStep3.ForeColor = Color.Gray;

            // Thanh tiến trình lên 2/3
            panelProgress.Width = (panelSteps.Width / 3) * 2;


        }



        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            //string keyword = txtTimKiem.Text.Trim();

            //if (string.IsNullOrEmpty(keyword))
            //{
            //    MessageBox.Show("Vui lòng nhập CCCD, BHYT, SĐT hoặc Email để tìm kiếm!",
            //        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //try
            //{
            //    var benhNhan = await _apiBenhNhan.TimKiemBenhNhanTheoTuKhoaAsync(keyword);

            //    if (benhNhan != null)
            //    {
            //        // ✅ Đổ dữ liệu vào form
            //        txtMaBN.Text = benhNhan.MaBN;
            //        txtTenBN.Text = benhNhan.TenBN;
            //        txtDiaChi.Text = benhNhan.DiaChi;
            //        txtSDT.Text = benhNhan.SDT;
            //        txtEmail.Text = benhNhan.Email;
            //        txtCCCD.Text = benhNhan.CCCD;
            //        txtTheBHYT.Text = benhNhan.TheBHYT;

            //        // ✅ Giới tính
            //        if (!string.IsNullOrEmpty(benhNhan.GioiTinh))
            //        {
            //            string gt = benhNhan.GioiTinh.Trim().ToLower();
            //            rdoNam.Checked = gt == "nam";
            //            rdoNu.Checked = gt == "nữ";
            //        }

            //        // ✅ Ngày sinh
            //        if (benhNhan.NgaySinh.HasValue)
            //            dtpNgaySinh.Value = benhNhan.NgaySinh.Value;

            //        // ✅ Cập nhật mã BN vào biến tạm
            //        _maBN = benhNhan.MaBN;
            //        _isFromLichHen = true;

            //        MessageBox.Show("Đã tải thông tin bệnh nhân!", "Thành công",
            //            MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Không tìm thấy bệnh nhân phù hợp!", "Thông báo",
            //            MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi",
            //        MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void guna2ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
