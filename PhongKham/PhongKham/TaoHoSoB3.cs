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
    public partial class TaoHoSoB3 : Form
    {
        private bool _isFromLichHen;
        private string _maBN;
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();
        private string _maDK;
        private TaoHoSoData _data;
        private string _maptn; // biến lưu mã phiếu khám
        public event EventHandler HoSoDaLuu;
        private Panel _panelStepChung;
        public TaoHoSoB3(string maBN, DangNhapResponse nguoiDung, TaoHoSoData data, Panel panelStepChung, string maDK = null, bool isFromLichHen = false)
        {
            InitializeComponent();
            _maBN = maBN;
            _nguoiDung = nguoiDung;
            _data = data;
            _panelStepChung = panelStepChung;
            _maDK = maDK;
            _isFromLichHen = isFromLichHen;
        }

        


        
        private  void LoadThongTinBenhNhan()
        {
            try
            {
                if (_data == null)
                {
                    MessageBox.Show("Không có dữ liệu từ các bước trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Hiển thị thông tin bệnh nhân từ bước 1
                txtTenBN.Text = _data.TenBN;
                txtGioiTinh.Text = _data.GioiTinh;
                txtNgaySinh.Text = _data.NgaySinh.ToString();
                txtDiaChi.Text = _data.DiaChi;
                txtSdt.Text = _data.SDT;
                txtCCCD.Text = _data.CCCD;
                txtEmail.Text = _data.Email;
                txtTheBHYT.Text = _data.TheBHYT;

                // ✅ Hiển thị thông tin từ bước 2
                txtTrieuChung.Text = _data.Trieuchung;
                txtSTT.Text = _data.Stt.ToString();
                txtPhongKham.Text = _data.Maphong;
                dtpNgayTiepNhan.Value = _data.Ngaytiepnhan ?? DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin hồ sơ: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private  void TaoHoSoB3_Load(object sender, EventArgs e)
        {
            LoadThongTinBenhNhan();

        }

        private async void btnLuuTT_Click(object sender, EventArgs e)
        {
            try
            {
                // ===================== KIỂM TRA DỮ LIỆU CẦN THIẾT =====================
                if (_data == null)
                {
                    MessageBox.Show("Dữ liệu bệnh nhân chưa được khởi tạo!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_nguoiDung == null || string.IsNullOrEmpty(_nguoiDung.MaNguoiDung))
                {
                    MessageBox.Show("Người dùng chưa được khởi tạo!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(_data.Maphong))
                {
                    MessageBox.Show("Chưa chọn phòng khám!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!_data.Stt.HasValue)
                {
                    MessageBox.Show("Chưa có số thứ tự (Stt)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ===================== TẠO DTO BỆNH NHÂN =====================
                var benhNhanDto = new BenhNhanDto
                {
                    MaBN = _data.MaBN,
                    TenBN = _data.TenBN,
                    DiaChi = _data.DiaChi,
                    SDT = _data.SDT,
                    Email = _data.Email,
                    CCCD = string.IsNullOrWhiteSpace(_data.CCCD) ? txtCCCD.Text.Trim() : _data.CCCD,
                    TheBHYT = _data.TheBHYT,
                    GioiTinh = _data.GioiTinh,
                    NgaySinh = _data.NgaySinh
                };

                bool bnResult = false;

                // ===================== KIỂM TRA & XỬ LÝ MA BỆNH NHÂN =====================
                if (string.IsNullOrEmpty(_data.MaBN))
                {
                    // Bệnh nhân hoàn toàn mới → tạo mới
                    var maMoi = await _apiBenhNhan.TaoMaBenhNhanMoiAsync();
                    if (string.IsNullOrEmpty(maMoi))
                    {
                        MessageBox.Show("Không thể tạo mã bệnh nhân mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _data.MaBN = maMoi;
                    benhNhanDto.MaBN = maMoi;

                    var responseThem = await _apiBenhNhan.ThemBenhNhanAsync(benhNhanDto);
                    bnResult = responseThem.Success;

                    if (!bnResult)
                    {
                        MessageBox.Show($"❌ Thêm bệnh nhân thất bại: {responseThem.ErrorMessage}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    // Bệnh nhân đã có MaBN → cập nhật thông tin
                    var responseCapNhat = await _apiBenhNhan.CapNhatBenhNhanAsync(benhNhanDto);
                    bnResult = responseCapNhat.Success;

                    if (!bnResult)
                    {
                        MessageBox.Show($"⚠ Cập nhật bệnh nhân thất bại: {responseCapNhat.ErrorMessage}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                // ===================== TẠO CHI TIẾT LỊCH KHÁM =====================
                var chitiet = new ChitietLichkhamDto
                {
                    Mabn = _data.MaBN,
                    Stt = _data.Stt,
                    Maphong = _data.Maphong,
                    Manv = _nguoiDung.MaNguoiDung,
                    Trieuchung = _data.Trieuchung ?? "",
                    Ngaytiepnhan = _data.Ngaytiepnhan ?? DateTime.Now,
                    Maptn = ""
                };

                var apiChiTiet = new ApiChiTietLichKham();
                var resultJson = await apiChiTiet.CreateChiTietLichKhamAsync(chitiet);

                if (string.IsNullOrEmpty(resultJson))
                {
                    MessageBox.Show("❌ Thêm phiếu khám thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ===================== LẤY MÃ PHIẾU KHÁM =====================
                using (var jsonDoc = System.Text.Json.JsonDocument.Parse(resultJson))
                {
                    var root = jsonDoc.RootElement;
                    _maptn = root.TryGetProperty("maptn", out var maptnProp) ? maptnProp.GetString() : null;
                }

                if (string.IsNullOrEmpty(_maptn))
                {
                    MessageBox.Show("❌ Không nhận được mã phiếu khám từ API!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ===================== CẬP NHẬT TRẠNG THÁI PHIẾU HẸN (NẾU CÓ) =====================
                if (_data.IsFromLichHen)
                {
                    var apiNhanVien = new ApiNhanVienTiepNhan();
                    bool capNhatThanhCong = await apiNhanVien.CapNhatTrangThaiPhieuHenTheoMaBNAsync(_data.MaBN);

                    if (capNhatThanhCong)
                        MessageBox.Show("✅ Đã cập nhật trạng thái phiếu hẹn thành 'Đã tiếp nhận'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("⚠ Không thể cập nhật trạng thái phiếu hẹn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // ===================== THÔNG BÁO LƯU THÀNH CÔNG =====================
                MessageBox.Show($"✅ Lưu hồ sơ thành công!\nMã BN: {_data.MaBN}\nMã PTN: {_maptn}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                HoSoDaLuu?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu hồ sơ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maptn))
            {
                MessageBox.Show("❌ Chưa có phiếu khám để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           

            //Form_InPhieuLK frm = new Form_InPhieuLK();
            //frm_InDV frm = new frm_InDV();
            //frm.MaPTN =_maptn;
            //frm.ShowDialog();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (_panelStepChung == null) return;

            // Xóa B3
            _panelStepChung.Controls.Clear();

            // Tạo lại B2
            TaoHoSoB2 step2 = new TaoHoSoB2(
                maBN: _maBN,
                nguoiDung: _nguoiDung,
                data: _data,
                panelStepChung: _panelStepChung,
                maDK: _data.MaDK,
                isFromLichHen: _data.IsFromLichHen
            );

            step2.TopLevel = false;
            step2.FormBorderStyle = FormBorderStyle.None;
            step2.Dock = DockStyle.Fill;

            _panelStepChung.Controls.Add(step2);
            step2.Show();

            // Cập nhật tiến trình
            if (_panelStepChung.FindForm() is TaoHoSoB1 parentForm)
            {
                parentForm.lblStep2.ForeColor = Color.Blue;
                parentForm.lblStep3.ForeColor = Color.Gray;
                parentForm.panelProgress.Width = (parentForm.panelSteps.Width / 3) * 2;
            }


            //// Cập nhật tiến trình
            //parentForm.lblStep2.ForeColor = Color.Blue;
            //    parentForm.lblStep3.ForeColor = Color.Gray;
            //    parentForm.panelProgress.Width = (parentForm.panelSteps.Width / 3) * 2;

        }
    }
}
