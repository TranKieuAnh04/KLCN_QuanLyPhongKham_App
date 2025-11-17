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
    public partial class ucLichLamViec : UserControl
    {
        public ucLichLamViec()
        {
            InitializeComponent();
        }
        public void SetData(string maPhong, string caLam, string gioBD, string gioKT, DateTime? ngayLamViec = null)
        {
            lblMaPhong.Text = $"{maPhong}";
            lblCaLam.Text = $"{caLam}";
            lblGioBatDau.Text = !string.IsNullOrEmpty(gioBD) ? $"{gioBD}" : "";
            lblGioKetThuc.Text = !string.IsNullOrEmpty(gioKT) ? $"{gioKT}" : "";

            // ✅ Hiển thị ngày làm việc nếu có
            if (ngayLamViec != null)
                lblNgayLamViec.Text = $"{ngayLamViec.Value:dd/MM/yyyy}";
            else
                lblNgayLamViec.Text = "";
        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
