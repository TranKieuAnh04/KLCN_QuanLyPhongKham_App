using PhongKham.ApiServices;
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
    public partial class FormQuenMatKhau : Form
    {
        private readonly ApiDangNhap _api = new ApiDangNhap();
        private bool isCodeSent = false;
        public FormQuenMatKhau()
        {
            InitializeComponent();
        }

        private void guna2HtmlLblDangNhap_Click(object sender, EventArgs e)
        {

        }

        private async void btnGuiMa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email!");
                return;
            }

            var result = await _api.SendResetCodeAsync(txtEmail.Text);
            MessageBox.Show(result.Message);

            if (result.Success)
                isCodeSent = true; // Ghi nhận đã gửi mã
        }

        private void btnNhapMa_Click(object sender, EventArgs e)
        {
            if (!isCodeSent)
            {
                MessageBox.Show("Vui lòng gửi mã xác nhận trước!");
                return;
            }

            FormNhapMaXacNhan frm = new FormNhapMaXacNhan(txtEmail.Text);
            frm.Show();
            this.Hide();
        }
    }
}
