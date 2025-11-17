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
using Guna.UI2.WinForms;
using System.Drawing;
using PhongKham.ApiServices;


namespace PhongKham
{
    public partial class TrangChuNhanVienTiepNhan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();

        public TrangChuNhanVienTiepNhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }

        public async Task LoadDanhSachPhieuHenAsync()
        {
            try
            {
                

                // 🔹 Lấy danh sách phiếu hẹn qua API
                var lichHens = await _apiNhanVien.LayDanhSachPhieuHenAsync();

                // 🔹 Xóa các control cũ
                flowLayoutPanelPhieuHen.Controls.Clear();

                // 🔹 Hiển thị danh sách phiếu hẹn
                foreach (var lh in lichHens)
                {
                    ucPhieuHen card = new ucPhieuHen
                    {
                        TenBN = lh.Tenbn,
                        MaBN = lh.Mabn,
                        NgayKham = lh.Ngaykham?.ToString("dd/MM/yyyy") ?? "",
                        ThoiGian = lh.Thoigian ?? "Chưa rõ",
                        TrieuChung = lh.TrieuChung,
                        Margin = new Padding(5),
                        NguoiDung = _nguoiDung // 🔹 Gán nhân viên đăng nhập
                    };

                    flowLayoutPanelPhieuHen.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách phiếu hẹn: " + ex.Message);
            }
        }


        public async void TrangChuNhanVienTiepNhan_Load(object sender, EventArgs e)
        {

            try
            {
                await LoadDanhSachPhieuHenAsync();
                using (var db = new DA_QL_PHONGKHAM_FULLEntities1())
                {
                    // ============================
                    // 🔹 HIỂN THỊ TÊN NGƯỜI ĐĂNG NHẬP
                    // ============================
                    if (_nguoiDung != null)
                    {
                        lblTenNV.Text = $"{_nguoiDung.MaNguoiDung} - {_nguoiDung.HoTen}";
                    }
                   

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnTaoHS_Click(object sender, EventArgs e)
        {
            TaoHoSoB1 form = new TaoHoSoB1(_nguoiDung); // truyền người dùng
            form.ShowDialog();

        }

        private void btnThongTinCaNhan_Click(object sender, EventArgs e)
        {
            this.Hide();
            ThongTinCaNhan form = new ThongTinCaNhan(_nguoiDung); // truyền người đăng nhập
            form.ShowDialog();
            this.Show();
        }
        // ==============================
        // 🔹 Hàm hiển thị danh sách phiếu hẹn ra FlowLayoutPanel
        // ==============================
        private void HienThiDanhSachPhieuHen(List<PhieuHenDto> danhSach)
        {
            flowLayoutPanelPhieuHen.Controls.Clear();

            if (danhSach == null || danhSach.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "Không có phiếu hẹn nào phù hợp.",
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 10, FontStyle.Italic),
                    Margin = new Padding(10)
                };
                flowLayoutPanelPhieuHen.Controls.Add(lblEmpty);
                return;
            }

            foreach (var lh in danhSach)
            {
                ucPhieuHen card = new ucPhieuHen
                {
                    TenBN = lh.Tenbn,
                    MaBN = lh.Mabn,
                    NgayKham = lh.Ngaykham?.ToString("dd/MM/yyyy") ?? "",
                    ThoiGian = lh.Thoigian ?? "Chưa rõ",
                    TrieuChung = lh.TrieuChung,
                    MaDK = lh.Madk,
                    Margin = new Padding(5),
                    NguoiDung = _nguoiDung
                };

                flowLayoutPanelPhieuHen.Controls.Add(card);
            }
        }

        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();

                // Nếu không nhập gì thì load lại toàn bộ danh sách
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    var allLichHen = await _apiNhanVien.LayDanhSachPhieuHenAsync();
                    HienThiDanhSachPhieuHen(allLichHen);
                    return;
                }

                // Gọi API tìm kiếm
                var ketQua = await _apiNhanVien.TimKiemPhieuHenAsync(keyword);

                HienThiDanhSachPhieuHen(ketQua);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnClearTimKiem.Visible = !string.IsNullOrEmpty(txtTimKiem.Text);
        }

        private async void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            btnClearTimKiem.Visible = false;

            // Gọi API để load lại danh sách phiếu hẹn đầy đủ
            var danhSach = await _apiNhanVien.LayDanhSachPhieuHenAsync();
            HienThiDanhSachPhieuHen(danhSach);
        }

        private void btnQLyPhieuTN_Click(object sender, EventArgs e)
        {
            try
            {
                // Ẩn form hiện tại
                this.Hide();

                // Tạo và mở form quản lý phiếu tiếp nhận, truyền người dùng nếu cần
                QuanLyPhieuTiepNhan formQL = new QuanLyPhieuTiepNhan(_nguoiDung);
                formQL.ShowDialog();

                // Khi đóng form QL phiếu, hiện lại form này
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở Quản Lý Phiếu Tiếp Nhận: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuanLyBenhNhan_Click(object sender, EventArgs e)
        {
            try
            {
                // Ẩn form hiện tại
                this.Hide();

                // Tạo và mở form quản lý phiếu tiếp nhận, truyền người dùng nếu cần
                QuanLyBenhNhan formQL = new QuanLyBenhNhan(_nguoiDung);
                formQL.ShowDialog();

                // Khi đóng form QL phiếu, hiện lại form này
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở Quản Lý Bệnh Nhân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnreload_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadDanhSachPhieuHenAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại danh sách phiếu hẹn: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            // Hiển thị thông báo xác nhận
            var result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?",
                                         "Đăng xuất",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Ẩn form hiện tại
                this.Hide();

                // Mở lại form đăng nhập
                DangNhap frmDangNhap = new DangNhap();
                frmDangNhap.ShowDialog();

                // Sau khi đóng form đăng nhập, đóng luôn form hiện tại
                this.Close();
            }
        }
    }
}