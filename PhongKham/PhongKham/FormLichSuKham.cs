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
    public partial class FormLichSuKham : Form
    {
        private readonly string _maBN; // ✅ mã bệnh nhân được truyền vào
        private readonly ApiPhieuKham _apiPhieuKham = new ApiPhieuKham();
        public FormLichSuKham(string maBN)
        {
            InitializeComponent();
            _maBN = maBN;
        }

        private async void FormLichSuKham_Load(object sender, EventArgs e)
        {

            try
            {
                // 🔹 Gọi API lấy danh sách phiếu khám theo mã bệnh nhân
                var danhSachPhieuKham = await _apiPhieuKham.GetThongTinKhamByMaBNAsync(_maBN);
                // 🔹 Xóa dữ liệu cũ trong bảng
                guna2DataGridViewLS.Rows.Clear();
                // 🔹 Nếu không có dữ liệu
                if (danhSachPhieuKham == null || !danhSachPhieuKham.Any())
                {
                    MessageBox.Show("Bệnh nhân này chưa có lịch sử khám.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // 🔹 Đổ dữ liệu vào DataGridView
                foreach (var phieu in danhSachPhieuKham)
                {
                    guna2DataGridViewLS.Rows.Add(
                        phieu.Mapk,
                        phieu.TrieuChung,
                        phieu.NgayTiepNhan.ToString("dd/MM/yyyy"),
                        phieu.Chandoan,
                        phieu.Ketluan,
                        phieu.NgayKham.ToString("dd/MM/yyyy")

                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử khám: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void xEMCHITIẾTDVToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuBN_Opening(object sender, CancelEventArgs e)
        {

        }

        private void menuXemLichSuChiTiet_Click(object sender, EventArgs e)
        {
            if (guna2DataGridViewLS.SelectedRows.Count > 0)
            {
                string maPK = guna2DataGridViewLS.SelectedRows[0].Cells["MaPK"].Value?.ToString();
                //string maBN = guna2DataGridViewLS.SelectedRows[0].Cells["MaBN"].Value?.ToString();

                if (!string.IsNullOrEmpty(_maBN))
                {
                    // Mở form chi tiết lịch sử khám
                    ChiTietLichSuKham f = new ChiTietLichSuKham(_maBN, maPK);
                    f.ShowDialog();
                }
            }
        }
    }
}
