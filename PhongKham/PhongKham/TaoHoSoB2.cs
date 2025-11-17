using Guna.UI2.WinForms;
using PhongKham.ApiServices;
using PhongKham.Models;
using PhongKhamAPI.Dtos;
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
    public partial class TaoHoSoB2 : Form
    {
        private readonly ApiPhongKham _apiPhongKham = new ApiPhongKham();
        private bool _isLoadingDonVi = false; // flag kiểm soát load dữ liệu
        private readonly ApiPhieuKham _apiPhieuKham = new ApiPhieuKham();
        private readonly ApiNhanVienTiepNhan _apiNhanVienTiepNhan = new ApiNhanVienTiepNhan();
        private string _maBN;
        private readonly DangNhapResponse _nguoiDung;
        private TaoHoSoData _data;
        private string _maDK;
        private bool _isFromLichHen;
        private Panel _panelStepChung;

        public TaoHoSoB2(
            string maBN,
            DangNhapResponse nguoiDung,
            TaoHoSoData data,
            Panel panelStepChung,
            string maDK = null,
            bool isFromLichHen = false)
        {
            InitializeComponent();
            _maBN = maBN;
            _nguoiDung = nguoiDung;
            _data = data;
            _panelStepChung = panelStepChung;
            _maDK = maDK;
            _isFromLichHen = isFromLichHen;
        }
        private async Task LoadTrieuChungTheoMaDKAsync(string maDK)
        {
            try
            {
                if (string.IsNullOrEmpty(maDK))
                    return;

                var phieuHen = await _apiNhanVienTiepNhan.LayPhieuHenTheoMaAsync(maDK);
                MessageBox.Show(
    $"Mã ĐK: {phieuHen.Madk}\n" +
    $"Triệu chứng: {phieuHen.TrieuChung}\n" +
    $"Bác sĩ: {phieuHen.Mabs}\n" +
    $"Đơn vị: {phieuHen.Madonvi}\n" +
    $"Phòng: {phieuHen.Maphong}",
    "Kiểm tra dữ liệu phiếu hẹn"
);

                if (phieuHen == null)
                {                  
                    MessageBox.Show("Không tìm thấy phiếu hẹn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1️⃣ Triệu chứng và bác sĩ
                txtTrieuChung.Text = phieuHen.TrieuChung ?? "";
                txtMaBS.Text = phieuHen.Mabs ?? "";
                txtTenBS.Text = phieuHen.Tenbs ?? "";

                // 2️⃣ Load danh sách đơn vị
                await LoadDonViAsync();
                await Task.Delay(200); // chờ binding xong

                if (!string.IsNullOrEmpty(phieuHen.Madonvi))
                {
                    cboDonVi.SelectedValue = phieuHen.Madonvi;
                    await LoadPhongTheoDonViAsync(phieuHen.Madonvi);
                    await Task.Delay(200);

                    if (!string.IsNullOrEmpty(phieuHen.Maphong))
                        cboMaPhong.SelectedValue = phieuHen.Maphong;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin phiếu hẹn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadDonViAsync()
        {
            try
            {
                _isLoadingDonVi = true;
                var donvis = await _apiPhongKham.LayTatCaDonViAsync();

                if (donvis == null || donvis.Count == 0)
                {
                    MessageBox.Show("Không có đơn vị nào!", "Thông báo");
                    return;
                }

                cboDonVi.DataSource = donvis;
                cboDonVi.DisplayMember = "Tendonvi";
                cboDonVi.ValueMember = "Madonvi";

                _isLoadingDonVi = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải đơn vị: {ex.Message}");
            }
        }

        private async Task LoadPhongKhamLenComboBoxAsync()
        {
            try
            {
                var api = new ApiPhongKham();
                var phongkhams = await api.LayTatCaPhongKhamAsync();

                if (phongkhams.Count == 0)
                {
                    MessageBox.Show("Không có phòng khám nào để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                cboMaPhong.DataSource = phongkhams;
                cboMaPhong.DisplayMember = "Maphong";   // hiển thị tên phòng
                cboMaPhong.ValueMember = "Maphong";      // giá trị là MAPHONG
                cboMaPhong.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải phòng khám: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPhongTheoDonViAsync(string maDonVi)
        {
            try
            {
                var phongTheoDonVi = await _apiPhongKham.LayPhongTheoDonViAsync(maDonVi);

                cboMaPhong.DataSource = phongTheoDonVi ?? new List<PhongTheoDonViDto>();
                cboMaPhong.DisplayMember = "Maphong";
                cboMaPhong.ValueMember = "Maphong";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải phòng theo đơn vị: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task LoadBacSiTheoPhongAsync(string maPhong)
        {
            try
            {
                var bacSiList = await _apiNhanVienTiepNhan.LayBacSiTheoPhongAsync(maPhong);

                if (bacSiList == null || bacSiList.Count == 0)
                {
                    txtMaBS.Text = "";
                    txtTenBS.Text = "";
                    return;
                }

                // Chọn bác sĩ đầu tiên làm mặc định
                var bs = bacSiList.First();
                txtMaBS.Text = bs.Mabs;
                txtTenBS.Text = bs.Tenbs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải bác sĩ theo phòng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void TaoHoSoB2_Load(object sender, EventArgs e)
        {
            await LoadDonViAsync();
            await LoadPhongKhamLenComboBoxAsync();
            if (!string.IsNullOrEmpty(_maDK))
            {
                await LoadTrieuChungTheoMaDKAsync(_maDK);
            }

            if (!string.IsNullOrEmpty(_maBN))
            {
                await LoadLichSuKhamAsync(_maBN);
            }
        }


    
       
        private async Task UpdateSTTTheoPhongAsync()
        {
            try
            {
                // 🟢 Nếu là phiếu hẹn thì không cần cập nhật STT
                if (_isFromLichHen)
                {
                    txtSTT.Text = ""; // hoặc giữ nguyên giá trị
                    return;
                }

                // 🔹 Lấy phòng đang chọn (sau khi người dùng chọn hoặc load)
                if (cboMaPhong.SelectedItem is PhongTheoDonViDto selectedPhong)
                {
                    int sttMoi = await _apiPhongKham.LaySTTTheoPhongAsync(selectedPhong.Maphong);
                    txtSTT.Text = sttMoi.ToString();
                }
                else
                {
                    txtSTT.Text = "1"; // mặc định
                }
            }
            catch
            {
                txtSTT.Text = "1"; // fallback nếu lỗi
            }
        }


        // 🔹 Hiển thị lịch sử khám của bệnh nhân
        public async Task LoadLichSuKhamAsync(string maBN)
        {
            try
            {
                var phieuKhams = await _apiPhieuKham.LayPhieuKhamTheoBNAsync(maBN);

                if (phieuKhams.Count == 0)
                {
                    dtvLichSuKham.DataSource = null;
                    MessageBox.Show("Bệnh nhân chưa có phiếu khám nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dtvLichSuKham.AutoGenerateColumns = false; // dùng cột thủ công
                dtvLichSuKham.DataSource = phieuKhams;      // gán dữ liệu
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải lịch sử khám: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnTiepTheo_Click(object sender, EventArgs e)
        {
           
            try
            {
                // Đồng bộ mã BN từ B2 sang B3
                if (!string.IsNullOrEmpty(_maBN))
                {
                    _data.MaBN = _maBN;
                }

                btnTiepTheo.Enabled = false; // Disable nút để tránh nhấn nhiều lần

                // 🔹 Lấy đơn vị đang chọn
                if (!(cboDonVi.SelectedItem is DonViDto selectedDonVi))
                {
                    MessageBox.Show("Vui lòng chọn đơn vị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnTiepTheo.Enabled = true;
                    return;
                }

                // 🔹 Lấy phòng đang chọn
                if (!(cboMaPhong.SelectedItem is PhongTheoDonViDto selectedPhong))
                {
                    MessageBox.Show("Vui lòng chọn phòng khám!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnTiepTheo.Enabled = true;
                    return;
                }

                // 🔹 Cập nhật dữ liệu
                int stt = 1;
                int.TryParse(txtSTT.Text, out stt);

                _data.Trieuchung = txtTrieuChung.Text.Trim();
                _data.Maphong = selectedPhong.Maphong;
                _data.Stt = stt;
                _data.Ngaytiepnhan = DateTime.Now;

                // 🔹 Clear panel hiện tại và thêm bước 3
                _panelStepChung.Controls.Clear();

                TaoHoSoB3 step3 = new TaoHoSoB3(
    maBN: _maBN,
    nguoiDung: _nguoiDung,
    data: _data,
    panelStepChung: _panelStepChung, // <-- thêm dòng này
    maDK: _maDK,
    isFromLichHen: _isFromLichHen
);


                step3.TopLevel = false;
                step3.FormBorderStyle = FormBorderStyle.None;
                step3.Dock = DockStyle.Fill;

                _panelStepChung.Controls.Add(step3);
                step3.Show();

                // 🔹 Cập nhật màu tiến trình và thanh progress (nếu có)
                if (_panelStepChung.Parent is TaoHoSoB1 parentForm)
                {
                    parentForm.lblStep2.ForeColor = Color.Gray;
                    parentForm.lblStep3.ForeColor = Color.Blue;
                    parentForm.panelProgress.Width = (parentForm.panelSteps.Width / 3) * 3;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chuyển bước: " + ex.Message);
            }
            finally
            {
                btnTiepTheo.Enabled = true; // Mở lại nút
            }
        }
       
        private async void cboDonVi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDonVi) return;

            // Lấy Madonvi đang chọn
            if (cboDonVi.SelectedItem is DonViDto selectedDonVi)
            {
                await LoadPhongTheoDonViAsync(selectedDonVi.Madonvi);
            }

            await UpdateSTTTheoPhongAsync();
        }

        private async void cboMaPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDonVi) return;

            await UpdateSTTTheoPhongAsync();

            // 🔹 Lấy phòng đang chọn
            if (cboMaPhong.SelectedItem is PhongTheoDonViDto selectedPhong)
            {
                await LoadBacSiTheoPhongAsync(selectedPhong.Maphong);
            }
            else
            {
                txtMaBS.Text = "";
                txtTenBS.Text = "";
            }
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            // Lấy form cha
            FormTaoHoSoB1 parentForm = this.ParentForm as FormTaoHoSoB1;
            if (parentForm != null)
            {
                // Xóa nội dung hiện tại trong panelStepChung
                parentForm.panelStepChung.Controls.Clear();

                // Thêm lại panelStep1 và hiển thị
                parentForm.panelStepChung.Controls.Add(parentForm.panelStep1);
                parentForm.panelStep1.Dock = DockStyle.Fill;
                parentForm.panelStep1.Visible = true;

                // Cập nhật màu tiến trình
                parentForm.lblStep1.ForeColor = Color.Blue;
                parentForm.lblStep2.ForeColor = Color.Gray;

                // Cập nhật lại thanh tiến trình (nếu có)
                parentForm.panelProgress.Width = parentForm.panelSteps.Width / 3;
            }
        }
    }
}
