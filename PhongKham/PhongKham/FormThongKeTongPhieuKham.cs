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
using System.Windows.Forms.DataVisualization.Charting;

namespace PhongKham
{
    public partial class FormThongKeTongPhieuKham : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBacSi _apiBacSi = new ApiBacSi();
        public FormThongKeTongPhieuKham(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }

        private async void cboLoaiThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            string loai = cboLoaiHoaDon.SelectedItem.ToString();

            dtpChonNgayThang.Visible = true;        // ✅ Đảm bảo hiển thị khi chọn
            labelChonNgay.Visible = true;

            if (loai == "Thống kê theo ngày")
            {
                labelChonNgay.Text = "Chọn ngày:";
                dtpChonNgayThang.CustomFormat = "dd/MM/yyyy";
                dtpChonNgayThang.ShowUpDown = false;
            }
            else if (loai == "Thống kê theo tháng")
            {
                labelChonNgay.Text = "Chọn tháng:";
                dtpChonNgayThang.CustomFormat = "MM/yyyy";
                dtpChonNgayThang.ShowUpDown = true;
            }
            else if (loai == "Thống kê theo năm")
            {
                labelChonNgay.Text = "Chọn năm:";
                dtpChonNgayThang.CustomFormat = "yyyy";
                dtpChonNgayThang.ShowUpDown = true;
            }

            //_ = LoadBieuDoThongKeAsync();
        }
        private async Task LoadTongPhieuKhamDonViAsync()
        {
            try
            {
                var thongKe = await _apiBacSi.LayThongKePhieuKhamAsync(
                    _nguoiDung.MaDonVi,
                    ngay: null,
                    thang: null,
                    nam: null);

                if (thongKe != null)
                {
                    // API đã trả về "TongPhieuKhamDonVi"
                    txtTongPhieuKhamDV.Text = thongKe.TongPhieuKhamDonVi.ToString();
                }
                else
                {
                    txtTongPhieuKhamDV.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải tổng phiếu khám đơn vị: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTongPhieuKhamDV.Text = "0";
            }
        }

        private async void FormThongKeTongPhieuKham_Load(object sender, EventArgs e)
        {
            cboLoaiHoaDon.Items.AddRange(new string[]
    {
        "Thống kê theo ngày",
        "Thống kê theo tháng",
        "Thống kê theo năm"
    });
            cboLoaiHoaDon.SelectedIndex = 0;

            labelChonNgay.Text = "Chọn ngày:";
            dtpChonNgayThang.Format = DateTimePickerFormat.Custom;
            dtpChonNgayThang.CustomFormat = "dd/MM/yyyy";

            // ✅ Gọi hàm load tổng phiếu khám đơn vị
            await LoadTongPhieuKhamDonViAsync();

            // ✅ Gọi luôn biểu đồ lần đầu
            await LoadBieuDoThongKeAsync();
           
        }
        //private async Task LoadChartTheoNgay(DateTime ngay)
        //{
        //    chartPhieuKham.Series.Clear();

        //    var thongKe = await _apiBacSi.LayThongKePhieuKhamAsync(_nguoiDung.MaDonVi, ngay);

        //    if (thongKe == null)
        //    {
        //        MessageBox.Show("Không lấy được dữ liệu thống kê.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    var series = new Series("Phiếu khám theo ngày")
        //    {
        //        ChartType = SeriesChartType.Column,
        //        IsValueShownAsLabel = true
        //    };

        //    // Hiển thị duy nhất 1 cột
        //    series.Points.AddXY(thongKe.Ngay ?? ngay.ToString("dd/MM/yyyy"), thongKe.TongPhieuKham);

        //    chartPhieuKham.Series.Add(series);
        //    chartPhieuKham.Titles.Clear();
        //    chartPhieuKham.Titles.Add($"Thống kê phiếu khám ngày {ngay:dd/MM/yyyy}");
        //}

        //// ==========================
        //// HIỂN THỊ THỐNG KÊ THEO THÁNG
        //// ==========================
        //private async Task LoadChartTheoThang(string thangNam)
        //{
        //    chartPhieuKham.Series.Clear();

        //    var thongKe = await _apiBacSi.LayThongKePhieuKhamAsync(_nguoiDung.MaDonVi, null, thangNam);

        //    if (thongKe == null)
        //    {
        //        MessageBox.Show("Không lấy được dữ liệu thống kê.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    var series = new Series("Phiếu khám theo tháng")
        //    {
        //        ChartType = SeriesChartType.Column,
        //        IsValueShownAsLabel = true
        //    };

        //    series.Points.AddXY(thangNam, thongKe.TongPhieuKham);

        //    chartPhieuKham.Series.Add(series);
        //    chartPhieuKham.Titles.Clear();
        //    chartPhieuKham.Titles.Add($"Thống kê phiếu khám tháng {thangNam}");
        //}
        // ✅ HÀM CHÍNH: TẢI DỮ LIỆU BIỂU ĐỒ
        private async Task LoadBieuDoThongKeAsync()
        {
            if (string.IsNullOrEmpty(cboLoaiHoaDon.Text))
                return;

            chartPhieuKham.Series.Clear();
            chartPhieuKham.ChartAreas.Clear();
            string loai = cboLoaiHoaDon.SelectedItem.ToString();

            // Tạo ChartArea với thiết lập chuyên nghiệp
            ChartArea area = new ChartArea("MainArea");
            area.BackColor = Color.Transparent;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 10);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 10);
            area.AxisX.LineColor = Color.FromArgb(200, 200, 200);
            area.AxisY.LineColor = Color.FromArgb(200, 200, 200);
            chartPhieuKham.ChartAreas.Add(area);

            try
            {
                if (loai == "Thống kê theo ngày")
                {
                    DateTime ngayChon = dtpChonNgayThang.Value.Date;

                    var thongKe = await _apiBacSi.LayThongKePhieuKhamAsync(
                        _nguoiDung.MaDonVi,
                        ngayChon.ToString("yyyy-MM-dd"),
                        null,
                        null);

                    if (thongKe == null)
                    {
                        MessageBox.Show("Không lấy được dữ liệu thống kê.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var series = new Series("Phiếu khám")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        Color = Color.FromArgb(33, 150, 243),
                        BorderWidth = 0
                    };

                    var point = series.Points.AddXY(ngayChon.ToString("dd/MM/yyyy"), thongKe.TongPhieuKhamNgay);
                    series.Points[point].Color = Color.FromArgb(33, 150, 243);
                    chartPhieuKham.Series.Add(series);
                    chartPhieuKham.Titles.Clear();
                    Title title = new Title($"Thống kê phiếu khám ngày {ngayChon:dd/MM/yyyy}");
                    title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(33, 37, 41);
                    chartPhieuKham.Titles.Add(title);
                }
                else if (loai == "Thống kê theo tháng")
                {
                    DateTime dt = dtpChonNgayThang.Value;
                    int thang = dt.Month;
                    int nam = dt.Year;

                    var thongKe = await _apiBacSi.LayThongKePhieuKhamAsync(
                        _nguoiDung.MaDonVi,
                        ngay: null,
                        thang: thang,
                        nam: nam);

                    if (thongKe == null)
                    {
                        MessageBox.Show("Không lấy được dữ liệu thống kê.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var series = new Series("Phiếu khám")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        Color = Color.FromArgb(0, 150, 136),
                        BorderWidth = 0
                    };

                    var point = series.Points.AddXY($"{thang:00}/{nam}", thongKe.TongPhieuKhamThang);
                    series.Points[point].Color = Color.FromArgb(0, 150, 136);
                    chartPhieuKham.Series.Add(series);
                    chartPhieuKham.Titles.Clear();
                    Title title = new Title($"Thống kê phiếu khám tháng {thang:00}/{nam}");
                    title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(33, 37, 41);
                    chartPhieuKham.Titles.Add(title);
                }
                else if (loai == "Thống kê theo năm")
                {
                    int nam = dtpChonNgayThang.Value.Year;

                    var thongKe = await _apiBacSi.LayThongKePhieuKhamAsync(
                        _nguoiDung.MaDonVi,
                        ngay: null,
                        thang: null,
                        nam: nam);

                    if (thongKe == null)
                    {
                        MessageBox.Show("Không lấy được dữ liệu thống kê.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var series = new Series("Phiếu khám")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        Color = Color.FromArgb(103, 58, 183),
                        BorderWidth = 0
                    };

                    // Hiển thị chi tiết 12 tháng với màu gradient
                    Color[] colors = {
                        Color.FromArgb(103, 58, 183),
                        Color.FromArgb(94, 53, 177),
                        Color.FromArgb(121, 85, 202),
                        Color.FromArgb(149, 117, 205),
                        Color.FromArgb(171, 148, 223),
                        Color.FromArgb(179, 157, 219)
                    };

                    int index = 0;
                    foreach (var chiTiet in thongKe.ChiTietThang)
                    {
                        var point = series.Points.AddXY($"T{chiTiet.Thang}", chiTiet.TongPhieuKham);
                        series.Points[point].Color = colors[index % colors.Length];
                        index++;
                    }

                    chartPhieuKham.Series.Add(series);
                    chartPhieuKham.Titles.Clear();
                    Title title = new Title($"Thống kê phiếu khám năm {nam}");
                    title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    title.ForeColor = Color.FromArgb(33, 37, 41);
                    chartPhieuKham.Titles.Add(title);
                }

                // Thiết lập chung cho chart
                chartPhieuKham.BackColor = Color.Transparent;
                chartPhieuKham.AntiAliasing = AntiAliasingStyles.All;
                chartPhieuKham.Legends.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải biểu đồ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dtpChonNgayThang_ValueChanged(object sender, EventArgs e)
        {
            await LoadBieuDoThongKeAsync();
        }
    }
}