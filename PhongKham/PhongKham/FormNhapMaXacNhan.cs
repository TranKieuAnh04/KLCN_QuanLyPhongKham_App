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
    public partial class FormNhapMaXacNhan : Form
    {
        private readonly ApiDangNhap _api = new ApiDangNhap();
        private readonly string _email;

        public FormNhapMaXacNhan(string email)
        {
            InitializeComponent();
            _email = email;
        }

        private async void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaXacNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập mã xác nhận!");
                return;
            }

            var result = await _api.VerifyResetCodeAsync(_email, txtMaXacNhan.Text);
            MessageBox.Show(result.Message);

            if (result.Success)
            {
                // Mở form tạo mật khẩu mới
                FormTaoMatKhauMoi frm = new FormTaoMatKhauMoi(_email);
                frm.Show();
                this.Hide();
            }
        }
    }
}
