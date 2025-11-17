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
    public partial class FormQuannTriVien : Form
    {
        private bool sidebarVisible = true;
        private Form currentFormChild;
        private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        public FormQuannTriVien()
        {
            InitializeComponent();
        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (pnlSidebar.Width == sidebarCollapsedWidth)
            {
                // Mở sidebar
                pnlSidebar.Width = sidebarExpandedWidth;
            }
            else
            {
                // Ẩn sidebar
                pnlSidebar.Width = sidebarCollapsedWidth;
            }
        }
        private void OpenChildForm(Form childForm)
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
        private void FormQuannTriVien_Load(object sender, EventArgs e)
        {
            // Ẩn sidebar khi load
            pnlSidebar.Width = sidebarCollapsedWidth;
            lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
            // Mở form mặc định
            OpenChildForm(new FormQuanLyTaiKhoan());
        }

        private void tbl_Paint(object sender, PaintEventArgs e)
        {

        }

  
        private void btnCapQuyen_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FormCapQuyen());
            lblTieuDe.Text = "CẤP QUYỀN NGƯỜI DÙNG";
            HideSidebar();
        }

        private void btnQuanLyTK_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FormQuanLyTaiKhoan());
            lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
            HideSidebar();
        }

        private void btnSaoLuuPH_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FormSaoLuuPhucHoi());
            lblTieuDe.Text = "SAO LƯU VÀ PHỤC HỒI DỮ LIỆU";
            HideSidebar();
        }
    }
}
