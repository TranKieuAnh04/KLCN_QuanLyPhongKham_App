using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using PhongKham.Models;

namespace PhongKham
{
    public partial class ucPhieuHen : UserControl
    {
        public ucPhieuHen()
        {
            InitializeComponent();
        }
        public DangNhapResponse NguoiDung { get; set; }

        // ===== Các thuộc tính public để truyền dữ liệu từ ngoài vào =====
        public string TenBN
        {
            get => guna2HtmlLabel1TenBN.Text;
            set => guna2HtmlLabel1TenBN.Text = value;
        }

        public string MaBN
        {
            get => guna2HtmlLabel5MaBenhNhan.Text;
            set => guna2HtmlLabel5MaBenhNhan.Text = value;
        }

        public string NgayKham
        {
            get => guna2HtmlLabel1NgayKham.Text;
            set => guna2HtmlLabel1NgayKham.Text = value;
        }

        public string ThoiGian
        {
            get => guna2HtmlLabel2ThoiGian.Text;
            set => guna2HtmlLabel2ThoiGian.Text = value;
        }

        public string TrieuChung
        {
            get => guna2HtmlLabel2TrieuChung.Text;
            set => guna2HtmlLabel2TrieuChung.Text = value;
        }
        public string MaDK { get; set; }
        // ===== Sự kiện khi bấm nút "Tạo Hồ Sơ" =====
        private void btnTaoHoSo_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Tạo hồ sơ cho bệnh nhân: {TenBN} ({MaBN})", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Button1TaoHoSo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(MaBN))
                {
                    MessageBox.Show("Không xác định được mã bệnh nhân!",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 🔹 Truyền luôn MaDK
                TaoHoSoB1 form = new TaoHoSoB1(NguoiDung, true, MaBN, MaDK);
                form.StartPosition = FormStartPosition.CenterScreen;
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form tạo hồ sơ: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
