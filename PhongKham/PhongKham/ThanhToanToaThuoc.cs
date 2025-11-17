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

namespace PhongKham
{
    public partial class ThanhToanToaThuoc : Form
    {
        private readonly string _mabn;
        private readonly string _matt;

        private readonly ApiToaThuoc _apiToaThuoc = new ApiToaThuoc();
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();

        private decimal tongTienTinhXong = 0;

        // ✅ Public property cho form cha dùng
        public decimal TongTienTinhXong => tongTienTinhXong;

        // ✅ Sự kiện báo tổng tiền về form cha
        public event Action<decimal> TongTienTinhXongEvent;

        public ThanhToanToaThuoc(string mabn, string matt)
        {
            InitializeComponent();
            _mabn = mabn;
            _matt = matt;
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

        private async void ThanhToanToaThuoc_Load(object sender, EventArgs e)
        {
            await LoadThongTinBenhNhanAsync();
            await LoadChiTietToaThuocAsync();
        }
        private async Task LoadChiTietToaThuocAsync()
        {
            if (string.IsNullOrEmpty(_matt))
                return;

            try
            {
                var chiTiet = await _apiToaThuoc.GetChiTietToaThuocTheoMaAsync(_matt);

                if (chiTiet != null && chiTiet.ChiTietThuoc != null && chiTiet.ChiTietThuoc.Any())
                {
                    var chiTietDgv = chiTiet.ChiTietThuoc
                        .Select(x => new
                        {
                            MATT = chiTiet.ToaThuoc.MATT,
                            MATHUOC = x.MATHUOC,
                            TENTHUOC = x.TENTHUOC,
                            DVT = x.DVT,
                            SONGAYUONG = x.SONGAYUONG,
                            SANG = x.SANG,
                            TRUA = x.TRUA,
                            TOI = x.TOI,
                            TONGSOLUONG = x.TONGSOLUONG,
                            DONGIA = x.DONGIA,
                            THANHTIEN = x.THANHTIEN
                        }).ToList();

                    dgvChiTiet.AutoGenerateColumns = false;
                    dgvChiTiet.DataSource = chiTietDgv;

                    // 🔹 Tính tổng tiền
                    decimal tongTien = chiTietDgv.Sum(x => Convert.ToDecimal(x.THANHTIEN));

                    // 🔹 Gọi event để báo về form cha
                    TongTienTinhXongEvent?.Invoke(tongTien);
                }
                else
                {
                    dgvChiTiet.DataSource = null;
                    MessageBox.Show("Toa thuốc này chưa có thuốc nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết toa thuốc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void label20_Click(object sender, EventArgs e)
        {

        }
    }
}
