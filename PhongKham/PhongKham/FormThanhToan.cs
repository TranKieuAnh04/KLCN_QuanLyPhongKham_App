using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class FormThanhToan : Form
    {
        private string _loaiPhieu;
        private string _mapk;
        private string _maPhieu;
        private string _mabn;
        private string _mapcdHienTai;   // Lưu MAPCD khi click dgvPhieuCDCLS
        private string _mattHienTai;
        private string _maptnHienTai;
        private readonly DangNhapResponse _nguoiDung;
        public FormThanhToan(DangNhapResponse nguoiDung,string loaiPhieu, string mapk, string maPhieu, string mabn)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _loaiPhieu = loaiPhieu;
            _mapk = mapk;
            _maPhieu = maPhieu;
            _mabn = mabn;
        }
        private void LoadFormThanhToanTheoLoai()
        {
            Form formCon = null;

            switch (_loaiPhieu)
            {
                case "Phiếu chỉ định":
                    {
                        var formPCD = new ThanhToanPCD(_mabn, _maPhieu);
                        formPCD.TongTienTinhXongEvent += (tongTien) =>
                        {
                            // ✅ Hiển thị tổng tiền ở form thanh toán chính
                            lblTongTien.Text = $"{tongTien:N0} VNĐ";

                            // ✅ Tính phần bảo hiểm (nếu có)
                            decimal bhytTra = tongTien * 0.8m; // ví dụ mặc định 80%
                            decimal benhNhanTra = tongTien - bhytTra;

                            lblBHYTTra.Text = $"{bhytTra:N0} VNĐ";
                            lblBenhNhanTra.Text = $"{benhNhanTra:N0} VNĐ";
                        };
                        formCon = formPCD;
                        break;
                    }
                case "Phiếu tiếp nhận":
                    { 
                       var formToaThuoc = new ThanhToanPTN(_mabn, _maPhieu);
                        formToaThuoc.TongTienTinhXongEvent += (tongTien) =>
                        {
                            // ✅ Hiển thị tổng tiền ở form thanh toán chính
                            lblTongTien.Text = $"{tongTien:N0} VNĐ";

                            // ✅ Tính phần bảo hiểm (nếu có)
                            decimal bhytTra = tongTien * 0.8m; // ví dụ mặc định 80%
                            decimal benhNhanTra = tongTien - bhytTra;

                            lblBHYTTra.Text = $"{bhytTra:N0} VNĐ";
                            lblBenhNhanTra.Text = $"{benhNhanTra:N0} VNĐ";
                        };
                        formCon = formToaThuoc;
                        break;
                    }


                case "Toa thuốc":
                    {
                        var formToaThuoc = new ThanhToanToaThuoc(_mabn, _maPhieu);
                        formToaThuoc.TongTienTinhXongEvent += (tongTien) =>
                        {
                            // ✅ Hiển thị tổng tiền ở form thanh toán chính
                            lblTongTien.Text = $"{tongTien:N0} VNĐ";

                            // ✅ Tính phần bảo hiểm (nếu có)
                            decimal bhytTra = tongTien * 0.8m; // ví dụ mặc định 80%
                            decimal benhNhanTra = tongTien - bhytTra;

                            lblBHYTTra.Text = $"{bhytTra:N0} VNĐ";
                            lblBenhNhanTra.Text = $"{benhNhanTra:N0} VNĐ";
                        };
                        formCon = formToaThuoc;
                        break;
                    }


                default:
                    MessageBox.Show("Không xác định được loại phiếu thanh toán.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            if (formCon != null)
            {
                LoadFormVaoPanel(formCon);
            }
        }

        private void LoadFormVaoPanel(Form frm)
        {
            pnlLoadThanhToanHoaDon.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlLoadThanhToanHoaDon.Controls.Add(frm);
            frm.Show();
        }
        private void FormThanhToan_Load(object sender, EventArgs e)
        {
            LoadFormThanhToanTheoLoai();
        }

        private async void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                var apiHoaDon = new ApiHoaDon();
                var hoaDon = new HoaDonModel
                {
                    MABN = _mabn,
                    MANV = _nguoiDung?.MaNguoiDung ?? "NV001",
                    MAPCD = _loaiPhieu == "Phiếu chỉ định" ? _maPhieu : null,
                    MAPTN = _loaiPhieu == "Phiếu tiếp nhận" ? _maPhieu : null,
                    MATT = _loaiPhieu == "Toa thuốc" ? _maPhieu : null
                };

                // Lấy tổng tiền từ label
                if (!decimal.TryParse(lblBenhNhanTra.Text.Replace("VNĐ", "").Trim(), out decimal tongTien))
                {
                    MessageBox.Show("⚠️ Không xác định được tổng tiền!", "Lỗi");
                    return;
                }

                hoaDon.THANHTIENHD = tongTien;

                bool isSaved = await apiHoaDon.LuuHoaDonAsync(hoaDon);

                if (isSaved)
                {
                    MessageBox.Show("✅ Thanh toán & lưu hóa đơn thành công!", "Thông báo");

                    // Reset giao diện
                    pnlLoadThanhToanHoaDon.Controls.Clear();
                    lblTongTien.Text = "0 VNĐ";
                    lblBHYTTra.Text = "0 VNĐ";
                    lblBenhNhanTra.Text = "0 VNĐ";
                }
                else
                {
                    MessageBox.Show("❌ Lưu hóa đơn thất bại!", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Lỗi khi thanh toán: " + ex.Message, "Lỗi");
            }

        

        }
    }
}
 //    private readonly DangNhapResponse _nguoiDung;
        //    private readonly ApiPhieuChiDinh _api = new ApiPhieuChiDinh();
        //    private readonly ApiToaThuoc _apiToaThuoc = new ApiToaThuoc();
        //    private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();
        //    private string _mapcdHienTai;   // Lưu MAPCD khi click dgvPhieuCDCLS
        //    private string _mattHienTai; 
        //    private string _maptnHienTai;

        //    private readonly ApiChiTietLichKham _apiChiTietLichKham = new ApiChiTietLichKham();
        //    private readonly FormNhanVienThuNgan _formCha;
        //    public TrangChuNhanVienThuNgan(DangNhapResponse nguoiDung, FormNhanVienThuNgan formCha)
        //    {
        //        InitializeComponent();
        //        _nguoiDung = nguoiDung;
        //        _formCha = formCha;
        //    }

        //    private void panelSteps_Paint(object sender, PaintEventArgs e)
        //    {
        //                }

        //    private void label11_Click(object sender, EventArgs e)
        //    {

        //    }

        //    private void dgvPhieuCDCLS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //    {

        //    }
        //    // Hàm load dữ liệu từ API lên DataGridView
        //private async Task LoadPhieuChiDinhChuaThanhToanAsync()
        //{
        //    try
        //    {
        //        var data = await _api.GetPhieuChiDinhChuaThanhToanAsync();

        //        if (data != null && data.Count > 0)
        //        {
        //            dgvPhieuCDCLS.AutoGenerateColumns = false;
        //            dgvPhieuCDCLS.DataSource = data;

        //            // Tùy chỉnh hiển thị cột
        //            dgvPhieuCDCLS.Columns["MAPCD"].HeaderText = "Mã Phiếu Chỉ Định";
        //            dgvPhieuCDCLS.Columns["MABN"].HeaderText = "Mã Bệnh Nhân";
        //            dgvPhieuCDCLS.Columns["TENBN"].HeaderText = "Tên Bệnh Nhân";
        //        }
        //        else
        //        {
        //            MessageBox.Show("Không có phiếu chỉ định nào chưa thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            dgvPhieuCDCLS.DataSource = null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //    private async void TrangChuNhanVienThuNgan_Load(object sender, EventArgs e)
        //    {
        //        await LoadPhieuChiDinhChuaThanhToanAsync();
        //        await LoadToaThuocChuaThanhToan();
        //        await LoadPhieuTiepNhanChuaThanhToanAsync();
        //    }

        //    private void dgvToaThuoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //    {

        //    }
        //    private async Task LoadToaThuocChuaThanhToan()
        //    {
        //        try
        //        {
        //            var dsToaThuoc = await _apiToaThuoc.LayToaThuocChuaThanhToanAsync();

        //            if (dsToaThuoc != null && dsToaThuoc.Any())
        //            {
        //                dgvToaThuoc.DataSource = dsToaThuoc;
        //                dgvToaThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //            }
        //            else
        //            {
        //                MessageBox.Show("Không có toa thuốc nào chưa thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                dgvToaThuoc.DataSource = null;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }




        //    private void txtTimKiem_TextChanged(object sender, EventArgs e)
        //    {
        //        // Nếu có chữ → hiện nút Clear, ngược lại ẩn đi
        //        btnClear.Visible = !string.IsNullOrWhiteSpace(txtTimKiem.Text);
        //    }
        //    private void LoadFormVaoPanel(Form frm)
        //    {
        //        pnlLoadThanhToanHoaDon.Controls.Clear(); // Xóa nội dung cũ
        //        frm.TopLevel = false;                     // Không phải form độc lập
        //        frm.FormBorderStyle = FormBorderStyle.None;
        //        frm.Dock = DockStyle.Fill;                // Chiếm toàn panel
        //        pnlLoadThanhToanHoaDon.Controls.Add(frm); // Thêm form vào panel
        //        frm.Show();
        //    }


        //    private async void dgvPhieuCDCLS_CellClick_1(object sender, DataGridViewCellEventArgs e)
        //    {

        //        if (e.RowIndex >= 0)
        //        {
        //            _mapcdHienTai = dgvPhieuCDCLS.Rows[e.RowIndex].Cells["MAPCD"].Value.ToString();
        //            string maBN = dgvPhieuCDCLS.Rows[e.RowIndex].Cells["MABN"].Value.ToString();

        //            // 🧮 Gọi API tính tiền hóa đơn cho bệnh nhân + phiếu chỉ định
        //            var apiHoaDon = new ApiHoaDon();
        //            var (tongGoc, bhytTra, benhNhanTra) = await apiHoaDon.TinhTienTheoMaBenhNhanAsync(maBN, _mapcdHienTai);


        //            lblTongTien.Text = $"{tongGoc:N0} VNĐ";        // Tổng gốc
        //            lblBHYTTra.Text = $"{bhytTra:N0} VNĐ";         // BHYT chi trả
        //            lblBenhNhanTra.Text = $"{benhNhanTra:N0} VNĐ"; // Bệnh nhân phải trả

        //            var benhNhan = await _apiBenhNhan.LayThongTinBenhNhanAsync(maBN);
        //            if (benhNhan != null)
        //            {
        //                var formThanhToan = new ThanhToanPCD(benhNhan, _mapcdHienTai);
        //                formThanhToan.TongTienTinhXongEvent += (tongTienForm) =>
        //                {
        //                    lblTongTien.Text = tongTienForm.ToString("N0") + " VNĐ";
        //                };
        //                LoadFormVaoPanel(formThanhToan);
        //            }
        //            else
        //            {
        //                MessageBox.Show("Không tìm thấy thông tin bệnh nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            }
        //        }
        //    }

        //    private async void dgvToaThuoc_CellClick_1(object sender, DataGridViewCellEventArgs e)
        //    {

        //            if (e.RowIndex >= 0)
        //            {
        //                _mattHienTai = dgvToaThuoc.Rows[e.RowIndex].Cells["MATT"].Value.ToString();
        //                string maBN = dgvToaThuoc.Rows[e.RowIndex].Cells["MABENHNHANN"].Value.ToString();

        //            // 🧮 Gọi API tính tiền hóa đơn cho bệnh nhân
        //            // 🧮 Gọi API tính tiền hóa đơn cho bệnh nhân + toa thuốc
        //            var apiHoaDon = new ApiHoaDon();
        //            var (tongGoc, bhytTra, benhNhanTra) = await apiHoaDon.TinhTienTheoMaBenhNhanAsync(maBN, _mattHienTai);


        //            lblTongTien.Text = $"{tongGoc:N0} VNĐ";        // Tổng gốc
        //                lblBHYTTra.Text = $"{bhytTra:N0} VNĐ";         // BHYT chi trả
        //                lblBenhNhanTra.Text = $"{benhNhanTra:N0} VNĐ"; // Bệnh nhân phải trả

        //                // 🧍 Lấy thông tin bệnh nhân
        //                var benhNhan = await _apiBenhNhan.LayThongTinBenhNhanAsync(maBN);

        //                if (benhNhan != null)
        //                {
        //                    var formThanhToan = new ThanhToanToaThuoc(benhNhan, _mattHienTai);

        //                    // 🔹 Khi form tính xong tiền, cập nhật lại label tổng tiền
        //                    formThanhToan.TongTienTinhXongEvent += (tongTienForm) =>
        //                    {
        //                        lblTongTien.Text = $"{tongTienForm:N0} VNĐ";
        //                    };

        //                    LoadFormVaoPanel(formThanhToan);
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Không tìm thấy thông tin bệnh nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                }

        //        }



        //}

        //    private async void btnClear_Click_1(object sender, EventArgs e)
        //    {
        //        txtTimKiem.Text = string.Empty; // Xóa text trong ô tìm kiếm
        //        btnClear.Visible = false;       // Ẩn nút Clear

        //        // Gọi lại 2 hàm load dữ liệu ban đầu
        //        await LoadPhieuChiDinhChuaThanhToanAsync();
        //        await LoadToaThuocChuaThanhToan();
        //    }

        //    private async void btnTimKiem_Click_1(object sender, EventArgs e)
        //    {
        //        var keyword = txtTimKiem.Text.Trim();
        //        var api = new ApiPhieuChiDinh();

        //        var (loai, data) = await api.TimKiemChuaThanhToanAsync(keyword);

        //        if (loai == "PhieuChiDinh")
        //        {
        //            dgvPhieuCDCLS.DataSource = JsonConvert.DeserializeObject<List<PhieuChiDinhChuaThanhToanDto>>(data.ToString());
        //            dgvToaThuoc.DataSource = new List<ToaThuocChuaThanhToanDto>();
        //        }
        //        else if (loai == "ToaThuoc")
        //        {
        //            dgvToaThuoc.DataSource = JsonConvert.DeserializeObject<List<ToaThuocChuaThanhToanDto>>(data.ToString());
        //            dgvPhieuCDCLS.DataSource = new List<PhieuChiDinhChuaThanhToanDto>();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Không tìm thấy dữ liệu phù hợp.");

        //        }
        //    }
        //    private async Task LoadPhieuTiepNhanChuaThanhToanAsync()
        //    {
        //        try
        //        {
        //            var dsTiepNhan = await _apiChiTietLichKham.LayPhieuTiepNhanChuaThanhToanAsync();

        //            if (dsTiepNhan != null && dsTiepNhan.Any())
        //            {
        //                dgvPhieuTN.AutoGenerateColumns = false;
        //                dgvPhieuTN.DataSource = dsTiepNhan;
        //                dgvPhieuTN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        //                // Đặt lại tiêu đề cột
        //                dgvPhieuTN.Columns["Maptn"].HeaderText = "Mã Phiếu Tiếp Nhận";
        //                dgvPhieuTN.Columns["MABENHNHAN"].HeaderText = "Mã Bệnh Nhân";
        //                dgvPhieuTN.Columns["TENBENHNHAN"].HeaderText = "Tên Bệnh Nhân";
        //            }
        //            else
        //            {
        //                MessageBox.Show("Không có phiếu tiếp nhận nào chưa thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                dgvPhieuTN.DataSource = null;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("Lỗi khi tải dữ liệu phiếu tiếp nhận: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }

        //    private async void dgvPhieuTN_CellClick(object sender, DataGridViewCellEventArgs e)
        //    {
        //        if (e.RowIndex >= 0)
        //        {
        //            try
        //            {
        //                string maPTN = dgvPhieuTN.Rows[e.RowIndex].Cells["MAPTN"].Value.ToString();
        //                string maBN = dgvPhieuTN.Rows[e.RowIndex].Cells["MABENHNHAN"].Value.ToString();

        //                _maptnHienTai = maPTN;

        //                // 🧮 Gọi API tính tiền hóa đơn
        //                var apiHoaDon = new ApiHoaDon();
        //                var (tongGoc, bhytTra, benhNhanTra) = await apiHoaDon.TinhTienTheoMaBenhNhanAsync(maBN, maPTN);

        //                lblTongTien.Text = $"{tongGoc:N0} VNĐ";
        //                lblBHYTTra.Text = $"{bhytTra:N0} VNĐ";
        //                lblBenhNhanTra.Text = $"{benhNhanTra:N0} VNĐ";

        //                // 🧍 Lấy thông tin bệnh nhân
        //                var benhNhan = await _apiBenhNhan.LayThongTinBenhNhanAsync(maBN);

        //                if (benhNhan != null)
        //                {
        //                    var formThanhToan = new ThanhToanPTN(benhNhan, _maptnHienTai);
        //                    formThanhToan.TongTienTinhXongEvent += (tongTien) =>
        //                    {
        //                        lblTongTien.Text = $"{tongTien:N0} VNĐ";
        //                    };

        //                    LoadFormVaoPanel(formThanhToan);
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Không tìm thấy thông tin bệnh nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show($"Lỗi khi xử lý click phiếu tiếp nhận: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //    }
        //    private async Task LoadTatCaPhieuChuaThanhToanAsync()
        //    {
        //        await LoadPhieuChiDinhChuaThanhToanAsync();
        //        await LoadToaThuocChuaThanhToan();
        //        await LoadPhieuTiepNhanChuaThanhToanAsync();
        //    }

        //    private void dgvPhieuTN_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //    {

        //    }

            //private async void btnThanhToan_Click(object sender, EventArgs e)
            //{
            //    try
            //    {
            //        var apiHoaDon = new ApiHoaDon();
            //        var hoaDon = new HoaDonModel();

            //        // 👤 Lấy thông tin bệnh nhân dựa trên phiếu hiện tại
            //        string maBN = null;
            //        if (!string.IsNullOrEmpty(_mapcdHienTai))
            //            maBN = dgvPhieuCDCLS.CurrentRow?.Cells["MABN"].Value?.ToString();
            //        else if (!string.IsNullOrEmpty(_mattHienTai))
            //            maBN = dgvToaThuoc.CurrentRow?.Cells["MABENHNHANN"].Value?.ToString();
            //        else if (!string.IsNullOrEmpty(_maptnHienTai))
            //            maBN = dgvPhieuTN.CurrentRow?.Cells["MABENHNHAN"].Value?.ToString();

            //        if (string.IsNullOrEmpty(maBN))
            //        {
            //            MessageBox.Show("⚠️ Không xác định được bệnh nhân để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            return;
            //        }

            //        hoaDon.MABN = maBN;
            //        hoaDon.MANV = _nguoiDung.MaNguoiDung; // mã nhân viên

            //        // 🔍 Tự động lấy MAPK từ backend dựa vào MAPCD / MATT / MAPTN
            //        hoaDon.MAPK = await apiHoaDon.LayMaPKTuDongAsync(_mapcdHienTai, _mattHienTai, _maptnHienTai);


            //        // Gán các mã phiếu nếu có
            //        hoaDon.MAPCD = string.IsNullOrEmpty(_mapcdHienTai) ? null : _mapcdHienTai;
            //        hoaDon.MATT = string.IsNullOrEmpty(_mattHienTai) ? null : _mattHienTai;
            //        hoaDon.MAPTN = string.IsNullOrEmpty(_maptnHienTai) ? null : _maptnHienTai;

            //        // 🧮 Lấy tổng tiền từ label (bệnh nhân phải trả)
            //        if (!decimal.TryParse(lblBenhNhanTra.Text.Replace("VNĐ", "").Trim(), out decimal tongTien))
            //        {
            //            MessageBox.Show("⚠️ Không xác định được tổng tiền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            return;
            //        }
            //        hoaDon.THANHTIENHD = tongTien;

            //        // 🔹 Gọi API lưu hóa đơn
            //        bool isSaved = await apiHoaDon.LuuHoaDonAsync(hoaDon);

            //        if (isSaved)
            //        {
            //            MessageBox.Show("✅ Thanh toán & lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //            // 🔹 Load lại tất cả phiếu chưa thanh toán
            //            await LoadTatCaPhieuChuaThanhToanAsync();

            //            // 🔹 Reset các biến hiện tại
            //            _mapcdHienTai = null;
            //            _mattHienTai = null;
            //            _maptnHienTai = null;

            //            // 🔹 Xóa form thanh toán đang load
            //            pnlLoadThanhToanHoaDon.Controls.Clear();

            //            // 🔹 Reset label tổng tiền
            //            lblTongTien.Text = "0 VNĐ";
            //            lblBHYTTra.Text = "0 VNĐ";
            //            lblBenhNhanTra.Text = "0 VNĐ";
            //        }

            //        else
            //        {
            //            MessageBox.Show("❌ Lưu hóa đơn thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("⚠️ Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}