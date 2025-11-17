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

namespace PhongKham
{

    public partial class QuanLyDanhMucBenhNhan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiBenhNhan _apiBenhNhan;
        public QuanLyDanhMucBenhNhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _apiBenhNhan = new ApiBenhNhan();
        }
        private async Task LoadTatCaBenhNhanAsync()

        {
            dgvBenhNhan.ReadOnly = true;
            var danhSach = await _apiBenhNhan.LayTatCaBenhNhanAsync();

            if (danhSach != null)
            {
                dgvBenhNhan.DataSource = danhSach;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 👉 Tạo menu chuột phải
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Xem lịch sử khám", null, lịchSửKhámBệnhToolStripMenuItem_Click);


            // 👉 Gán vào DataGridView
            dgvBenhNhan.ContextMenuStrip = menu;
        }




        private void LoadTrangThaiCbo()
        {
            guna2CboTrangThai.Items.Clear(); // Xóa dữ liệu cũ nếu có

            guna2CboTrangThai.Items.AddRange(new string[]
            {
        "Tất cả bệnh nhân",
        "Chưa thanh toán",
        "Đã thanh toán",
        "Đã khám"
            });

            guna2CboTrangThai.SelectedIndex = 0; // ✅ Mặc định chọn mục đầu tiên
        }

        private async void QuanLyDanhMucBenhNhan_Load(object sender, EventArgs e)
        {
            dgvBenhNhan.Rows.Clear();
            LoadTrangThaiCbo();
            await LoadTatCaBenhNhanAsync();
            var api = new ApiBenhNhan();
            var danhSach = await api.LayTatCaBenhNhanAsync();

            if (danhSach != null)
            {
                dgvBenhNhan.DataSource = danhSach;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lịchSửKhámBệnhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (dgvBenhNhan.CurrentRow != null)
            {
                // Lấy giá trị MaBN từ dòng đang chọn
                string maBN = dgvBenhNhan.CurrentRow.Cells["MaBN"].Value.ToString();

                // Mở form Lịch sử khám và truyền MaBN
                FormLichSuKham form = new FormLichSuKham(maBN);
                form.ShowDialog(); // Hoặc form.Show() nếu không muốn chặn
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một bệnh nhân trước khi xem lịch sử khám.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2CboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {

            LocDuLieuBenhNhan();
        }
        private async void LocDuLieuBenhNhan()
        {

            string trangThai = guna2CboTrangThai.SelectedItem?.ToString() ?? "Tất cả bệnh nhân";
            DateTime ngay = DateTimeTGTiepNhan.Value;

            var ds = await _apiBenhNhan.LocBenhNhanTheoNgayVaTrangThaiAsync(ngay, trangThai);

            dgvBenhNhan.DataSource = ds;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Đặt tên cột
            dgvBenhNhan.Columns["MaPTN"].HeaderText = "Mã Phiếu TN";
            dgvBenhNhan.Columns["MaBN"].HeaderText = "Mã Bệnh Nhân";
            dgvBenhNhan.Columns["TenBN"].HeaderText = "Họ Tên";
            dgvBenhNhan.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            dgvBenhNhan.Columns["GioiTinh"].HeaderText = "Giới Tính";
            dgvBenhNhan.Columns["CCCD"].HeaderText = "CCCD";
            dgvBenhNhan.Columns["DiaChi"].HeaderText = "Địa Chỉ";
            dgvBenhNhan.Columns["SDT"].HeaderText = "Số Điện Thoại";
            dgvBenhNhan.Columns["Email"].HeaderText = "Email";
            dgvBenhNhan.Columns["BHYT"].HeaderText = "Số BHYT";
        }

        private void DateTimeTGTiepNhan_ValueChanged(object sender, EventArgs e)
        {
            LocDuLieuBenhNhan();
        }

        private async void guna2TxtTimBN_TextChanged(object sender, EventArgs e)
        {
            string keyword = guna2TxtTimBN.Text.Trim();
            var api = new ApiBenhNhan();

            List<BenhNhanDto> list;

            if (string.IsNullOrEmpty(keyword))
            {
                // ✅ Nếu textbox trống, lấy tất cả bệnh nhân
                list = await api.LayTatCaBenhNhanAsync();
            }
            else
            {
                // Nếu có từ khóa, tìm theo MaBN, TenBN, CCCD
                list = await api.LayDanhSachTimKiem_QLAsync(keyword);
            }

            dgvBenhNhan.DataSource = list;

        }

        private async void guna2BtnHuy_Click(object sender, EventArgs e)
        {
            //dgvBenhNhan.Rows.Clear();
            LoadTrangThaiCbo();
            await LoadTatCaBenhNhanAsync();
            var api = new ApiBenhNhan();
            var danhSach = await api.LayTatCaBenhNhanAsync();

            if (danhSach != null)
            {
                dgvBenhNhan.DataSource = danhSach;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
