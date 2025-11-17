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
using PhongKham.Models;
using PhongKham.ApiServices;

namespace PhongKham
{
    public partial class FormBaoCaoThongKeGiamDoc : Form
    {
        private readonly DangNhapResponse _nguoiDung;

        public FormBaoCaoThongKeGiamDoc(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }

        private async void FormBaoCaoThongKeGiamDoc_Load(object sender, EventArgs e)
        {
            try
            {
                // Load dữ liệu ban đầu
                await LoadTongQuanDataAsync();

                // Load biểu đồ mặc định
                LoadBieuDoDoanhThu();
                LoadBieuDoPhieuKham();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== LOAD DỮ LIỆU TỔNG QUAN ==========
        private async Task LoadTongQuanDataAsync()
        {
            DateTime tuNgay = dtpTuNgay.Value;
            DateTime denNgay = dtpDenNgay.Value;

            // TODO: Gọi API lấy dữ liệu tổng quan
            // Hiện tại dùng dữ liệu mẫu
            lblDoanhThu.Text = "1.916.500 đ";
            lblPhieuKham.Text = "14";
            lblBenhNhan.Text = "120";
            lblCanBoYTe.Text = "45";
        }

        // ========== XỬ LÝ SỰ KIỆN NÚT LỌC ==========
        private async void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadTongQuanDataAsync();
                LoadBieuDoDoanhThu();
                LoadBieuDoPhieuKham();
                MessageBox.Show("Đã lọc dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== XỬ LÝ XUẤT EXCEL ==========
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Chức năng xuất Excel đang được phát triển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // TODO: Implement Excel export
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== VẼ BIỂU ĐỒ DOANH THU ==========
        private void LoadBieuDoDoanhThu()
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas.Clear();
            chartDoanhThu.Titles.Clear();

            // Tạo ChartArea
            ChartArea area = new ChartArea("MainArea");
            area.BackColor = Color.Transparent;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 10);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 10);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(73, 80, 87);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(73, 80, 87);
            chartDoanhThu.ChartAreas.Add(area);

            // Tạo Series
            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Column;
            series.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            series.Color = Color.FromArgb(33, 150, 243);
            series.BorderWidth = 0;

            // Dữ liệu mẫu theo tháng
            string[] months = { "T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12" };
            double[] revenue = { 850000, 920000, 1050000, 980000, 1100000, 1200000, 1150000, 1300000, 1250000, 1400000, 1350000, 1500000 };

            for (int i = 0; i < months.Length; i++)
            {
                int pointIndex = series.Points.AddXY(months[i], revenue[i]);
                series.Points[pointIndex].Label = $"{revenue[i] / 1000}K";
                series.Points[pointIndex].LabelForeColor = Color.FromArgb(73, 80, 87);
                series.Points[pointIndex].Font = new Font("Segoe UI", 9);
            }

            chartDoanhThu.Series.Add(series);

            // Tiêu đề
            Title title = new Title("Biểu đồ doanh thu theo tháng");
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(33, 37, 41);
            chartDoanhThu.Titles.Add(title);

            chartDoanhThu.BackColor = Color.White;
            chartDoanhThu.Legends.Clear();
            chartDoanhThu.AntiAliasing = AntiAliasingStyles.All;
        }

        // ========== VẼ BIỂU ĐỒ PHIẾU KHÁM ==========
        private void LoadBieuDoPhieuKham()
        {
            chartPhieuKham.Series.Clear();
            chartPhieuKham.ChartAreas.Clear();
            chartPhieuKham.Titles.Clear();

            // Tạo ChartArea
            ChartArea area = new ChartArea("MainArea");
            area.BackColor = Color.Transparent;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 10);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 10);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(73, 80, 87);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(73, 80, 87);
            chartPhieuKham.ChartAreas.Add(area);

            // Tạo Series dạng Line
            Series series = new Series("Phiếu khám");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.Color = Color.FromArgb(33, 150, 243);
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.MarkerColor = Color.FromArgb(33, 150, 243);
            series.MarkerBorderColor = Color.White;
            series.MarkerBorderWidth = 2;

            // Dữ liệu mẫu
            string[] days = { "04/11", "05/11", "06/11", "09/11", "10/11", "11/11", "12/11", "13/11" };
            int[] examCount = { 5, 8, 15, 12, 18, 10, 14, 20 };

            for (int i = 0; i < days.Length; i++)
            {
                int pointIndex = series.Points.AddXY(days[i], examCount[i]);
                series.Points[pointIndex].Label = examCount[i].ToString();
                series.Points[pointIndex].LabelForeColor = Color.FromArgb(73, 80, 87);
                series.Points[pointIndex].Font = new Font("Segoe UI", 9);
            }

            chartPhieuKham.Series.Add(series);

            // Tiêu đề
            Title title = new Title("Biểu đồ số phiếu khám theo ngày");
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(33, 37, 41);
            chartPhieuKham.Titles.Add(title);

            chartPhieuKham.BackColor = Color.White;
            chartPhieuKham.Legends.Clear();
            chartPhieuKham.AntiAliasing = AntiAliasingStyles.All;
        }

        // ========== XỬ LÝ THAY ĐỔI LOẠI THỐNG KÊ DOANH THU ==========
        private void cboLoaiThongKeDoanhThu_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadBieuDoDoanhThu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== XỬ LÝ THAY ĐỔI LOẠI THỐNG KÊ PHIẾU KHÁM ==========
        private void cboLoaiThongKePhieuKham_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadBieuDoPhieuKham();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
