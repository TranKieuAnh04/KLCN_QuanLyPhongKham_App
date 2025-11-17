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
using PhongKham.Interfaces;
namespace PhongKham
{
    public partial class FormNhanVienTiepNhan : Form, IFormCha

    {
        public Label LabelTieuDe => lblTieuDe;
        public Label labelTenNV => lblTenNV;

        private bool sidebarVisible = true;
        private Form currentFormChild;
        private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
   

        public FormNhanVienTiepNhan(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;

        }

        //private void btnQuanLyTK_Click(object sender, EventArgs e)
        //{
        //    OpenChildForm(new FormQuanLyTaiKhoan());
        //    lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
        //    HideSidebar();
        //}

        //private void btnThongTinCN_Click(object sender, EventArgs e)
        //{
        //    OpenChildForm(new ThongTinCaNhan(_nguoiDung));
        //    lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
        //    HideSidebar();
        //}

        //private void btnMenu_Click(object sender, EventArgs e)
        //{
        //    if (pnlSidebar.Width == sidebarCollapsedWidth)
        //    {
        //        // Mở sidebar
        //        pnlSidebar.Width = sidebarExpandedWidth;
        //    }
        //    else
        //    {
        //        // Ẩn sidebar
        //        pnlSidebar.Width = sidebarCollapsedWidth;
        //    }
        //}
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

        //private void btnQuanLyTK_Click_1(object sender, EventArgs e)
        //{
        //    OpenChildForm(new FormQuanLyTaiKhoan());
        //    lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
        //    HideSidebar();
        //}

        private void FormNhanVienTiepNhan_Load(object sender, EventArgs e)
        {
            // Ẩn sidebar khi load
            pnlSidebar.Width = sidebarCollapsedWidth;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU HẸN";
            // Mở form mặc định
            OpenChildForm(new FormQuanLyPhieuHen(_nguoiDung, this));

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

        private void btnQLBenhNhan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQuanLyBenhNhan(_nguoiDung, this));
            lblTieuDe.Text = "QUẢN LÝ BỆNH NHÂN";
            HideSidebar();
        }

        private void btnQLPhieuHen_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQuanLyPhieuHen(_nguoiDung, this));

            lblTieuDe.Text = "QUẢN LÝ PHIẾU HẸN";
            HideSidebar();
        }

        private void btnQLPhieuTiepNhan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQuanLyPhieuTiepNhan(_nguoiDung));
            lblTieuDe.Text = "QUẢN LÝ PHIẾU TIẾP NHẬN";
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

        //private void btnSaoLuuPH_Click(object sender, EventArgs e)
        //{
        //    OpenChildForm(new FormQuanLyTaiKhoan());
        //    lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
        //    HideSidebar();
        //}

        //private void btnCapQuyen_Click(object sender, EventArgs e)
        //{

        //         OpenChildForm(new FormQuanLyBenhNhan());
        //    lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
        //    HideSidebar();
        //}

        ////private void FormNhanVienTiepNhan_Load(object sender, EventArgs e)
        ////{
        ////    // Ẩn sidebar khi load
        ////    pnlSidebar.Width = sidebarCollapsedWidth;
        ////    lblTieuDe.Text = "QUẢN LÝ PHIẾU HẸN";
        ////    // Mở form mặc định
        ////    OpenChildForm(new FormQuanLyPhieuHen());
        ////}

        ////private void btnQLPhieuHen_Click(object sender, EventArgs e)
        ////{
        ////    OpenChildForm(new FormQuanLyPhieuHen());
        ////    lblTieuDe.Text = "QUẢN LÝ PHIẾU HẸN";
        ////    HideSidebar();
        ////}

        ////private void btnQLBenhNhan_Click(object sender, EventArgs e)
        ////{
        ////    OpenChildForm(new QuanLyBenhNhan(_nguoiDung));
        ////    lblTieuDe.Text = "QUẢN LÝ BỆNH NHÂN";
        ////    HideSidebar();
        ////}

        ////private void btnQuanLyPhieuTN_Click(object sender, EventArgs e)
        ////{
        ////    OpenChildForm(new QuanLyPhieuTiepNhan(_nguoiDung));
        ////    lblTieuDe.Text = "QUẢN LÝ PHIẾU TIẾP NHẬN";
        ////    HideSidebar();
        ////}


    }
}
