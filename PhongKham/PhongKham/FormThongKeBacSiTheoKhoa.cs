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
    public partial class FormThongKeBacSiTheoKhoa : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBacSi _apiBacSi = new ApiBacSi();
        public FormThongKeBacSiTheoKhoa(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        private async Task LoadThongKeTheoDonViAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(_nguoiDung.MaDonVi))
                {
                    MessageBox.Show("Không xác định được mã đơn vị của người dùng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var thongKe = await _apiBacSi.LayThongKeTheoDonViAsync(_nguoiDung.MaDonVi);

                if (thongKe == null)
                {
                    MessageBox.Show("Không thể tải dữ liệu thống kê.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ✅ Gán dữ liệu vào textbox
                txtTongSoBS.Text = thongKe.TongBacSi.ToString();
                txtBSNam.Text = thongKe.TongNam.ToString();
                txtBSNu.Text = thongKe.TongNu.ToString();

                VeBieuDoTron();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void FormThongKeBacSiTheoKhoa_Load(object sender, EventArgs e)
        {
            await LoadThongKeTheoDonViAsync();
        }
        private void VeBieuDoTron()
        {
            // Xóa dữ liệu cũ
            chartGioiTinh.Series.Clear();
            chartGioiTinh.ChartAreas.Clear();

            // Tạo ChartArea với thiết lập chuyên nghiệp
            ChartArea area = new ChartArea("MainArea");
            area.BackColor = Color.Transparent;
            chartGioiTinh.ChartAreas.Add(area);

            // Tạo Series dạng Pie với 3D effect
            Series series = new Series("Giới tính bác sĩ");
            series.ChartType = SeriesChartType.Doughnut;  // Doughnut đẹp hơn Pie
            series.IsValueShownAsLabel = true;
            series.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Hiển thị phần trăm với format đẹp
            series.Label = "#PERCENT{P1}";
            series["PieLabelStyle"] = "Outside";
            series["DoughnutRadius"] = "60";

            // Lấy dữ liệu từ textbox
            if (int.TryParse(txtBSNam.Text, out int soNam) &&
                int.TryParse(txtBSNu.Text, out int soNu))
            {
                var pointNam = series.Points.AddXY("Nam", soNam);
                var pointNu = series.Points.AddXY("Nữ", soNu);

                // Màu xanh dương gradient chuyên nghiệp
                series.Points[pointNam].Color = Color.FromArgb(33, 150, 243);  // Material Blue
                series.Points[pointNu].Color = Color.FromArgb(244, 67, 54);    // Material Red

                // Thêm hiệu ứng bóng
                series.Points[pointNam].BorderColor = Color.White;
                series.Points[pointNu].BorderColor = Color.White;
                series.Points[pointNam].BorderWidth = 3;
                series.Points[pointNu].BorderWidth = 3;
            }

            chartGioiTinh.Series.Add(series);

            // Thiết lập tiêu đề hiện đại
            chartGioiTinh.Titles.Clear();
            Title title = new Title("Phân bố giới tính bác sĩ");
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(33, 37, 41);
            chartGioiTinh.Titles.Add(title);

            // Thiết lập nền và legend
            chartGioiTinh.BackColor = Color.Transparent;
            chartGioiTinh.Legends[0].BackColor = Color.Transparent;
            chartGioiTinh.Legends[0].Font = new Font("Segoe UI", 11);
            chartGioiTinh.Legends[0].Docking = Docking.Bottom;
            chartGioiTinh.AntiAliasing = AntiAliasingStyles.All;
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }
    }
}
