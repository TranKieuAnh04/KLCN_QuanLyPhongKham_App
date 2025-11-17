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
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PhongKham
{
    public partial class FormThongKeHoaDonTheoDonVi : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBacSi _apiBacSi = new ApiBacSi();
        private ThongKeHoaDonDto _thongKe; // lưu dữ liệu sau khi gọi API
        public FormThongKeHoaDonTheoDonVi(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }


private void VeBieuDoHoaDon()
    {
        if (_thongKe == null) return;

        // Xóa series cũ
        chartHoaDon.Series.Clear();
        chartHoaDon.ChartAreas.Clear();
        chartHoaDon.Titles.Clear();

        // Tạo ChartArea với thiết lập chuyên nghiệp
        ChartArea area = new ChartArea("MainArea");
        area.BackColor = Color.Transparent;
        chartHoaDon.ChartAreas.Add(area);

        // Tạo series mới kiểu Doughnut (đẹp hơn Pie)
        var series = new Series("Hóa đơn")
        {
            ChartType = SeriesChartType.Doughnut,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        series["PieLabelStyle"] = "Outside";
        series["DoughnutRadius"] = "60";
        series.Label = "#PERCENT{P1}";

        // Lấy dữ liệu từ _thongKe với màu Material Design
        var pointTiepNhan = series.Points.AddXY("Tiếp nhận", _thongKe.ChiTietLichKham.SoLuong);
        var pointChiDinh = series.Points.AddXY("Chỉ định", _thongKe.PhieuChiDinh.SoLuong);
        var pointToaThuoc = series.Points.AddXY("Toa thuốc", _thongKe.ToaThuoc.SoLuong);

        // Màu xanh dương gradient chuyên nghiệp
        series.Points[pointTiepNhan].Color = Color.FromArgb(33, 150, 243);    // Blue
        series.Points[pointChiDinh].Color = Color.FromArgb(0, 150, 136);      // Teal
        series.Points[pointToaThuoc].Color = Color.FromArgb(103, 58, 183);    // Deep Purple

        // Thêm viền trắng
        series.Points[pointTiepNhan].BorderColor = Color.White;
        series.Points[pointChiDinh].BorderColor = Color.White;
        series.Points[pointToaThuoc].BorderColor = Color.White;
        series.Points[pointTiepNhan].BorderWidth = 3;
        series.Points[pointChiDinh].BorderWidth = 3;
        series.Points[pointToaThuoc].BorderWidth = 3;

        chartHoaDon.Series.Add(series);

        // Thêm tiêu đề hiện đại
        Title title = new Title("Phân bố hóa đơn theo loại");
        title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(33, 37, 41);
        chartHoaDon.Titles.Add(title);

        // Thiết lập nền và legend
        chartHoaDon.BackColor = Color.Transparent;
        chartHoaDon.Legends[0].BackColor = Color.Transparent;
        chartHoaDon.Legends[0].Font = new Font("Segoe UI", 11);
        chartHoaDon.Legends[0].Docking = Docking.Bottom;
        chartHoaDon.AntiAliasing = AntiAliasingStyles.All;
    }
    private async void FormThongKeHoaDonTheoDonVi_Load(object sender, EventArgs e)
        {
            // 🔹 Thêm các loại hóa đơn vào ComboBox
            cboLoaiHoaDon.Items.AddRange(new string[]
            {
        "Tất cả",
        "Hóa đơn phiếu tiếp nhận",
        "Hóa đơn phiếu chỉ định",
        "Hóa đơn toa thuốc"
            });
            cboLoaiHoaDon.SelectedIndex = 0; // mặc định chọn Tất cả

            // 🔹 Gọi API lấy thống kê luôn
            try
            {
                _thongKe = await _apiBacSi.LayThongKeHoaDonAsync(_nguoiDung.MaDonVi);

                // ✅ Chỉ hiển thị sau khi _thongKe có dữ liệu
                HienThiThongKe("Tất cả");
                VeBieuDoHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        // 🔹 Hiển thị thống kê dựa vào loại
        private void HienThiThongKe(string loaiHoaDon)
        {
            decimal tongTien = 0;
            int soLuong = 0;

            switch (loaiHoaDon)
            {
                case "Tất cả":
                    tongTien = _thongKe.TongTatCa;
                    soLuong = _thongKe.TongSoLuongTatCa;
                    break;
                case "Hóa đơn phiếu tiếp nhận":
                    tongTien = _thongKe.ChiTietLichKham.TongTien;
                    soLuong = _thongKe.ChiTietLichKham.SoLuong;
                    break;
                case "Hóa đơn phiếu chỉ định":
                    tongTien = _thongKe.PhieuChiDinh.TongTien;
                    soLuong = _thongKe.PhieuChiDinh.SoLuong;
                    break;
                case "Hóa đơn toa thuốc":
                    tongTien = _thongKe.ToaThuoc.TongTien;
                    soLuong = _thongKe.ToaThuoc.SoLuong;
                    break;
            }

            txtTongTien.Text = tongTien.ToString("N0");
            txtSoLuongHD.Text = soLuong.ToString();
        }
        private void cboLoaiHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_thongKe == null) return;

            string loai = cboLoaiHoaDon.SelectedItem?.ToString() ?? "Tất cả";
            HienThiThongKe(loai);
        }

        private void chartHoaDon_Click(object sender, EventArgs e)
        {

        }
    }
}
