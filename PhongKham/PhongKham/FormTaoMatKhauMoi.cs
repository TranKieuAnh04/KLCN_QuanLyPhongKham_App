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
    public partial class FormTaoMatKhauMoi : Form
    {
        private readonly ApiDangNhap _api = new ApiDangNhap();
        private readonly string _email;
        public FormTaoMatKhauMoi(string email)
        {
            InitializeComponent();
            _email = email;
        }

        private async void btnTaoMatKhau_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text) || string.IsNullOrWhiteSpace(txtXacNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (txtMatKhauMoi.Text != txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            var result = await _api.ResetPasswordAsync(_email, txtMatKhauMoi.Text);
            MessageBox.Show(result.Message);

            if (result.Success)
            {
                // Sau khi đổi mật khẩu xong → quay lại form đăng nhập
                DangNhap frm = new DangNhap();
                frm.Show();
                this.Hide();
            }
        }
    }
}
