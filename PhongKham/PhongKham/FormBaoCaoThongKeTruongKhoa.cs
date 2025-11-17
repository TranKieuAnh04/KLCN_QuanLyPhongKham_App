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
    public partial class FormBaoCaoThongKeTruongKhoa : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        public FormBaoCaoThongKeTruongKhoa(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        // 🧩 Nạp danh sách loại thống kê
        private void NapLoaiThongKe()
        {
            cboLoaiThongKe.Items.Clear();
            cboLoaiThongKe.Items.Add("Thống kê bác sĩ của đơn vị");
            cboLoaiThongKe.Items.Add("Thống kê tổng phiếu khám");
            cboLoaiThongKe.Items.Add("Thống kê hóa đơn của đơn vị");
            cboLoaiThongKe.SelectedIndex = 0;

            
        }
        // 🧩 Hàm hiển thị form con vào panel
        private void HienThiFormCon(Form formCon)
        {
            // Xóa form con cũ nếu có
            pnlThongKeChung.Controls.Clear();

            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            pnlThongKeChung.Controls.Add(formCon);
            pnlThongKeChung.Tag = formCon;
            formCon.Show();
        }
        private void FormBaoCaoThongKeTruongKhoa_Load(object sender, EventArgs e)
        {
            NapLoaiThongKe();
            // Mặc định hiển thị thống kê đầu tiên
            HienThiFormCon(new FormThongKeBacSiTheoKhoa(_nguoiDung));
        }

        private void cboLoaiThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            string loaiThongKe = cboLoaiThongKe.SelectedItem.ToString();

            switch (loaiThongKe)
            {
                case "Thống kê bác sĩ của đơn vị":
                    HienThiFormCon(new FormThongKeBacSiTheoKhoa(_nguoiDung));
                    break;

                case "Thống kê tổng phiếu khám":
                    HienThiFormCon(new FormThongKeTongPhieuKham(_nguoiDung));
                    break;

                case "Thống kê hóa đơn của đơn vị":
                    HienThiFormCon(new FormThongKeHoaDonTheoDonVi(_nguoiDung));
                    break;
            }
        }
    }
}
