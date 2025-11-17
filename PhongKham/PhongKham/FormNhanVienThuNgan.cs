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
    public partial class FormNhanVienThuNgan : Form
    {
        private bool sidebarVisible = true;
        private Form currentFormChild;
        private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        public FormNhanVienThuNgan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        public void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(childForm);
            pnlMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void HideSidebar()
        {
            pnlSidebar.Width = sidebarCollapsedWidth;
        }

        private void FormNhanVienThuNgan_Load(object sender, EventArgs e)
        {
            // Ẩn sidebar khi load
            pnlSidebar.Width = sidebarCollapsedWidth;
            lblTieuDe.Text = "THANH TOÁN HÓA ĐƠN";
            // Mở form mặc định
            OpenChildForm(new TrangChuNhanVienThuNgan(_nguoiDung, this));

            try
            {

                using (var db = new DA_QL_PHONGKHAM_FULLEntities1())
                {
                    // ============================
                    // 🔹 HIỂN THỊ TÊN NGƯỜI ĐĂNG NHẬP
                    // ============================
                    if (_nguoiDung != null)
                    {
                        lblTenNV.Text = $"{_nguoiDung.HoTen}";
                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (sidebarVisible)
            {
                pnlSidebar.Width = sidebarCollapsedWidth;
                sidebarVisible = false;
            }
            else
            {
                pnlSidebar.Width = sidebarExpandedWidth;
                sidebarVisible = true;
            }
        }

        private void btnThongTinCN_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongTinCaNnhan(_nguoiDung));
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
            HideSidebar();
        }

        private void btnThanhToanHD_Click(object sender, EventArgs e)
        {
            OpenChildForm(new TrangChuNhanVienThuNgan(_nguoiDung, this));
            lblTieuDe.Text = "THANH TOÁN HÓA ĐƠN";
            HideSidebar();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            // 1️⃣ Tạo instance form DangNhap
            DangNhap frmDangNhap = new DangNhap();

            // 2️⃣ Hiển thị form đăng nhập
            frmDangNhap.Show();

            // 3️⃣ Đóng form hiện tại
            this.Close();
        }
    }
}
