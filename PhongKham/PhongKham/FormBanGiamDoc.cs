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
    public partial class FormBanGiamDoc : Form
    {
        //private bool sidebarVisible = true;
        //private Form currentFormChild;
        //private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        //private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        //private readonly DangNhapResponse _nguoiDung;
        ////private readonly FormBanGiamDoc _formCha;
        private bool sidebarVisible = true;
        private Form currentFormChild;
        private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        private readonly DangNhapResponse _nguoiDung;

        public FormBanGiamDoc(DangNhapResponse nguoiDung)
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


        private void FormBanGiamDoc_Load(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra người dùng
                if (_nguoiDung == null)
                {
                    MessageBox.Show("Không lấy được thông tin người dùng. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Ẩn sidebar khi load
                pnlSidebar.Width = sidebarCollapsedWidth;
                lblTieuDe.Text = "QUẢN LÝ PHÒNG KHÁM BỆNH";

                // Hiển thị tên người đăng nhập
                lblTenNV.Text = $"{_nguoiDung.HoTen}";

                // Mở form mặc định
                OpenChildForm(new FormThongTinCaNnhan(_nguoiDung));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQLBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormBaoCaoThongKeGiamDoc(_nguoiDung));
            lblTieuDe.Text = "BÁO CÁO THỐNG KÊ";
            HideSidebar();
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

        private void btnQLDieuChinh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormDMDichVu(_nguoiDung));
            lblTieuDe.Text = "ĐIỀU CHỈNH ĐƠN GIÁ HỆ THỐNG";
            HideSidebar();
        }

        private void guna2BtnBenhNhan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLyDanhMucBenhNhan(_nguoiDung));
            lblTieuDe.Text = "QUẢN LÝ DANH MỤC BỆNH NHÂN";
            HideSidebar();
        }

        private void guna2btnBacSi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLyDanhMucBacSi(_nguoiDung));
            lblTieuDe.Text = "QUẢN LÝ DANH MỤC BÁC SĨ";
            HideSidebar();
        }

        private void guna2BtnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLyDanhMucNhanVien(_nguoiDung));
            lblTieuDe.Text = "QUẢN LÝ DANH MỤC NHÂN VIÊN";
            HideSidebar();
        }

        private void btnThongTinCN_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongTinCaNnhan(_nguoiDung));
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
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

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}
