using PhongKham.ApiServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhongKham.Models;
namespace PhongKham
{
    
    public partial class ThanhToanPCD : Form
    {
        private readonly string _mabn;
        private readonly string _mapcd;

        private readonly ApiPhieuChiDinh _apiPhieuChiDinh = new ApiPhieuChiDinh();
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();

        private decimal tongTienTinhXong = 0;

        public decimal TongTienTinhXong => tongTienTinhXong;

        public event Action<decimal> TongTienTinhXongEvent;
        public ThanhToanPCD(string mabn, string mapcd)
        {
            InitializeComponent();
            _mabn = mabn;
            _mapcd = mapcd;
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

        private async void ThanhToanPCD_Load(object sender, EventArgs e)
        {
            await LoadThongTinBenhNhanAsync();
            await LoadChiTietDichVuAsync();
        }
       



        private async Task LoadChiTietDichVuAsync()
        {
            if (string.IsNullOrEmpty(_mapcd))
                return;

            try
            {
                var chiTiet = await _apiPhieuChiDinh.GetChiTietPhieuChiDinhTheoMaAsync(_mapcd)
                                 as ChiTietPhieuChiDinhResponse;

                if (chiTiet != null && chiTiet.ChiTietDichVu != null && chiTiet.ChiTietDichVu.Any())
                {
                    var chiTietDgv = chiTiet.ChiTietDichVu
                        .Select(x => new
                        {
                            MAPCD = chiTiet.PhieuChiDinh.MAPCD,
                            THANHTIENCD = chiTiet.PhieuChiDinh.THANHTIENCD,
                            x.MADV,
                            x.TENDV,
                            x.MOTA,
                            x.DONGIADV
                        }).ToList();

                    dgvChiTiet.DataSource = chiTietDgv;

                    // 🔹 Tính tổng tiền
                    tongTienTinhXong = 0;
                    foreach (DataGridViewRow row in dgvChiTiet.Rows)
                    {
                        if (row.Cells["THANHTIENCD"].Value != null)
                        {
                            if (decimal.TryParse(row.Cells["THANHTIENCD"].Value.ToString(), out decimal value))
                            {
                                tongTienTinhXong += value;
                            }
                        }
                    }

                    // 🔹 Gửi tổng tiền ra form cha (nếu cần)
                    TongTienTinhXongEvent?.Invoke(tongTienTinhXong);

                    // 🔹 Tùy chỉnh header
                    dgvChiTiet.Columns["MAPCD"].HeaderText = "Mã Phiếu CD";
                    dgvChiTiet.Columns["THANHTIENCD"].HeaderText = "Thành Tiền CD";
                    dgvChiTiet.Columns["MADV"].HeaderText = "Mã Dịch Vụ";
                    dgvChiTiet.Columns["TENDV"].HeaderText = "Tên Dịch Vụ";
                    dgvChiTiet.Columns["MOTA"].HeaderText = "Mô Tả";
                    dgvChiTiet.Columns["DONGIADV"].HeaderText = "Đơn Giá";
                }
                else
                {
                    dgvChiTiet.DataSource = null;
                    MessageBox.Show("Phiếu chỉ định này chưa có dịch vụ nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Hàm public để form cha có thể lấy tổng tiền trực tiếp
        public decimal LayTongTien()
        {
            return tongTienTinhXong;
        }
    }
}
