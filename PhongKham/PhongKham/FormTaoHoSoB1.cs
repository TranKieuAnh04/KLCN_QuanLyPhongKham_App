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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class FormTaoHoSoB1 : Form
    {
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();
        private readonly DangNhapResponse _nguoiDung;
        private string _maBN;
        private string _maDK;
        private bool _isFromLichHen;
        private TaoHoSoData _data;
        private readonly IFormCha _formCha;

        public FormTaoHoSoB1(
            DangNhapResponse nguoiDung = null,
            bool isFromLichHen = false,
            string maBN = null,
            string maDK = null,
            IFormCha formCha = null,   // ✅ đổi kiểu
            TaoHoSoData data = null)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _isFromLichHen = isFromLichHen;
            _maBN = maBN;
            _maDK = maDK;
            _data = data;
            _formCha = formCha;         // ✅ gán interface
        }

        private string LayGioiTinh()
        {
            if (rdoNam.Checked) return "Nam";
            if (rdoNu.Checked) return "Nữ";
            return "Khác";
        }

        private async void FormTaoHoSoB1_Load(object sender, EventArgs e)
        {
            // 🔹 Hiển thị thông tin nhân viên đăng nhập
            if (_nguoiDung != null && _formCha != null)
            {
                _formCha.labelTenNV.Text = $"{_nguoiDung.HoTen}";
            }
            // ============================
            // 1️⃣ Nếu mở từ BỆNH NHÂN CŨ
            // ============================
            if (!_isFromLichHen && !string.IsNullOrEmpty(_maBN))
            {
                await LoadThongTinBenhNhan(_maBN);
                txtTimKiem.Visible = false;
                btnTimKiem.Visible = false;
                return;
            }

            // ============================
            // 2️⃣ Nếu mở từ LỊCH HẸN
            // ============================
            if (_isFromLichHen && !string.IsNullOrEmpty(_maBN))
            {
                await LoadThongTinBenhNhan(_maBN);
                txtTimKiem.Visible = false;
                btnTimKiem.Visible = false;
                return;
            }

            // ============================
            // 3️⃣ Nếu tạo mới hoàn toàn
            // ============================
            await KhoiTaoTaoMoi();
        }
        private async Task LoadThongTinBenhNhan(string maBN)
        {
            var bn = await _apiBenhNhan.LayBenhNhanTheoMaAsync(maBN);
            if (bn == null)
            {
                MessageBox.Show("Không tải được thông tin bệnh nhân!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
        }

        private async Task KhoiTaoTaoMoi()
        {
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
            //        await LoadThongTinBenhNhan(benhNhan.MaBN);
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

        private void btnTiepTheo_Click(object sender, EventArgs e)
        {
            //            if (_data == null)
            //                _data = new TaoHoSoData();

            //            _data.TenBN = txtTenBN.Text;
            //            _data.GioiTinh = LayGioiTinh();
            //            _data.NgaySinh = dtpNgaySinh.Value;
            //            _data.DiaChi = txtDiaChi.Text;
            //            _data.SDT = txtSDT.Text;
            //            _data.Email = txtEmail.Text;
            //            _data.TheBHYT = txtTheBHYT.Text;
            //            _data.CCCD = txtCCCD.Text;

            //            // 👉 Mở bước 2
            //            TaoHoSoB2 form2 = new TaoHoSoB2(
            //    maBN: _maBN,
            //    nguoiDung: _nguoiDung,
            //    data: _data,
            //    panelStepChung: panelStepChung,   // ✅ thêm panelStepChung
            //    maDK: _maDK,
            //    isFromLichHen: _isFromLichHen
            //);


            //            form2.TopLevel = false;
            //            form2.FormBorderStyle = FormBorderStyle.None;
            //            form2.Dock = DockStyle.Fill;

            //            panelStepChung.Controls.Clear();
            //            panelStepChung.Controls.Add(form2);
            //            form2.Show();

            //            // ✅ Cập nhật bước
            //            lblStep1.ForeColor = Color.Gray;
            //            lblStep2.ForeColor = Color.Blue;
            //            lblStep3.ForeColor = Color.Gray;
            //            panelProgress.Width = (panelSteps.Width / 3) * 2;
            if (_data == null)
                _data = new TaoHoSoData();

            _data.TenBN = txtTenBN.Text;
            _data.GioiTinh = LayGioiTinh();
            _data.NgaySinh = dtpNgaySinh.Value;
            _data.DiaChi = txtDiaChi.Text;
            _data.SDT = txtSDT.Text;
            _data.Email = txtEmail.Text;
            _data.TheBHYT = txtTheBHYT.Text;
            _data.CCCD = txtCCCD.Text;

            // ✅ Gán MaBN vào _data
            _data.MaBN = _maBN;

            // 👉 Mở bước 2
            TaoHoSoB2 form2 = new TaoHoSoB2(
                maBN: _maBN,
                nguoiDung: _nguoiDung,
                data: _data,
                panelStepChung: panelStepChung,
                maDK: _maDK,
                isFromLichHen: _isFromLichHen
            );

            form2.TopLevel = false;
            form2.FormBorderStyle = FormBorderStyle.None;
            form2.Dock = DockStyle.Fill;

            panelStepChung.Controls.Clear();
            panelStepChung.Controls.Add(form2);
            form2.Show();

            // ✅ Cập nhật bước
            lblStep1.ForeColor = Color.Gray;
            lblStep2.ForeColor = Color.Blue;
            lblStep3.ForeColor = Color.Gray;
            panelProgress.Width = (panelSteps.Width / 3) * 2;
        }
    }
}
