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
    public partial class FormQuanLyDanhMucDV : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly FormNhanVienDichVu _formCha;
        public FormQuanLyDanhMucDV(DangNhapResponse nguoiDung,FormNhanVienDichVu formCha)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formCha = formCha;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnClearTimKiem.Visible = !string.IsNullOrEmpty(txtTimKiem.Text);
        }

        private void btnClearTimKiem_Click(object sender, EventArgs e)
        {
           
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;
        }
    }
}
