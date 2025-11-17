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
    public partial class FormNhanVienCapPhatThuoc : Form
    {
        private bool sidebarVisible = true;
        private Form currentFormChild;
        private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        public FormNhanVienCapPhatThuoc(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }

        private void btnThongTinCN_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongTinCaNnhan(_nguoiDung));
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
            HideSidebar();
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
        private void FormNhanVienCapPhatThuoc_Load(object sender, EventArgs e)
        {
            // Ẩn sidebar khi load
            pnlSidebar.Width = sidebarCollapsedWidth;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU HẸN";
            // Mở form mặc định
            OpenChildForm(new FormCapThuoc(_nguoiDung));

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

        private void btnCapThuoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormCapThuoc(_nguoiDung));
            lblTieuDe.Text = "CẤP PHÁT THUỐC";
            HideSidebar();
        }

        private void btnQuanLyKhoThuoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormNhapThuoc(_nguoiDung));
            lblTieuDe.Text = "QUUẢN LÝ KHO THUỐC";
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
