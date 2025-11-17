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
   
    public partial class TrangChuTruongKhoa : Form
    {
        private bool sidebarVisible = true;
        private Form currentFormChild;
        private int sidebarExpandedWidth = 250; // chiều rộng khi mở
        private int sidebarCollapsedWidth = 1;  // chiều rộng khi ẩn
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private string _maBacSi;
        public TrangChuTruongKhoa(DangNhapResponse nguoiDung)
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

        private void TrangChuTruongKhoa_Load(object sender, EventArgs e)
        {
            // Ẩn sidebar khi load
            pnlSidebar.Width = sidebarCollapsedWidth;
            lblTieuDe.Text = "QUẢN LÝ KHÁM BỆNH";
            // Mở form mặc định
            OpenChildForm(new FormQuanLyKhamBenh(_nguoiDung, this));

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

        private void btnQuanLyKhamBenh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQuanLyKhamBenh(_nguoiDung, this));
            lblTieuDe.Text = "QUẢN LÝ KHÁM BỆNH";
            HideSidebar();
        }

        private void btnLichlamViec_Click(object sender, EventArgs e)
        {
            string maBS = _nguoiDung?.MaNguoiDung; // hoặc _nguoiDung.MaBS nếu có cột đó
            if (string.IsNullOrEmpty(maBS))
            {
                MessageBox.Show("Không xác định được mã bác sĩ của người dùng hiện tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            OpenChildForm(new FormChiTietCaLamViec(maBS,"BS", _nguoiDung));
            lblTieuDe.Text = "LỊCH LÀM VIỆC";
            HideSidebar();
        }

        private void btnXepLichLamViec_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormXepLichLamViecBacSi(_nguoiDung, this, _maBacSi));
            lblTieuDe.Text = "XẾP LỊCH LÀM VIỆC";
            HideSidebar();
        }

        private void btnBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormBaoCaoThongKeTruongKhoa(_nguoiDung));
            lblTieuDe.Text = "BÁO CÁO THỐNG KÊ";
            HideSidebar();
        }

        private void btnThongTinCN_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongTinCaNnhan(_nguoiDung));
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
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
    }
}
