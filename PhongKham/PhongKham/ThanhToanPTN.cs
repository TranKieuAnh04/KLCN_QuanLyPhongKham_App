using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham
{
    public partial class ThanhToanPTN : Form
    {
        private readonly string _mabn;
        private readonly string _maptn;

        private readonly ApiChiTietLichKham _apiChiTietLichKham = new ApiChiTietLichKham();
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();

        private decimal tongTienTinhXong = 0;

        public decimal TongTienTinhXong => tongTienTinhXong;
        public event Action<decimal> TongTienTinhXongEvent;
        public ThanhToanPTN(string mabn, string maptn)
        {
            InitializeComponent();
            _mabn = mabn;
            _maptn = maptn;
        }
        private async Task LoadThongTinBenhNhanAsync()
        {
            if (string.IsNullOrEmpty(_mabn))
                return;

            try
            {
                var bn = await _apiBenhNhan.LayBenhNhanTheoMaAsync(_mabn);
                if (bn != null)
                {
                    lblMaBN.Text = bn.MaBN;
                    lblTenBN.Text = bn.TenBN;
                    lblGioiTinh.Text = bn.GioiTinh;
                    lblDiaChi.Text = bn.DiaChi;
                    lblSDT.Text = bn.SDT;
                    lblCCCD.Text = bn.CCCD;
                    lblBHYT.Text = bn.TheBHYT;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin bệnh nhân.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin bệnh nhân: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ThanhToanPTN_Load(object sender, EventArgs e)
        {
            await LoadThongTinBenhNhanAsync();
            await LoadChiTietPhieuTiepNhan();
        }


        private async Task LoadChiTietPhieuTiepNhan()
        {
            try
            {
                // Gọi API lấy chi tiết lịch khám theo mã phiếu tiếp nhận
                var response = await _apiChiTietLichKham.LayChiTietPhieuTiepNhanTheoMaAsync(_maptn);

                if (response != null)
                {
                    dgvChiTiet.AutoGenerateColumns = false;
                    // Chuyển sang danh sách để gán vào DataGridView
                    var list = new List<ChitietLichkhamDto> { response };

                    dgvChiTiet.DataSource = null;
                    dgvChiTiet.DataSource = list;

                    // Cập nhật tổng tiền (nếu có trường thành tiền)
                    tongTienTinhXong = response.Thanhtientn ?? 0;

                    // Gọi event gửi tổng tiền về form cha
                    TongTienTinhXongEvent?.Invoke(tongTienTinhXong);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin chi tiết phiếu tiếp nhận.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải chi tiết phiếu tiếp nhận:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public decimal LayTongTien() => tongTienTinhXong;
    }

}
