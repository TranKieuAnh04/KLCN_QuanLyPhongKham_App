using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PhongKham.ChiTietDV;
using System.IO;
using System.Drawing;
using System.Text.RegularExpressions;

namespace PhongKham
{
    public partial class ChiTietLichSuKham : Form
    {
        private string _maBN;
        private readonly DangNhapResponse _nguoiDung;

        private readonly string _maPK; // ✅ mã bệnh nhân được truyền vào
        private readonly ApiPhieuChiDinh _apiPhieuChiDinh = new ApiPhieuChiDinh();
        private readonly ApiToaThuoc _apiToaThuoc = new ApiToaThuoc();
        private string currentImageFileName = "no_image.png";

        public ChiTietLichSuKham(string maBN, string maPK)
        {
            InitializeComponent();
            _maBN = maBN;
            _maPK = maPK;
        }


        private void HienThiDSChon(List<DVCT_DaChon> ds)
        {
            foreach (var item in ds)
            {
                guna2DataGridViewDS_DVCT.Rows.Add(item.MADV, item.MACTDV, item.TEN_CTDV, item.TENPHONG);
            }
        }
        private async void ChiTietLichSuKham_Load(object sender, EventArgs e)
        {
            this.Width = Screen.PrimaryScreen.WorkingArea.Width - 200;
            this.Height = Screen.PrimaryScreen.WorkingArea.Height - 100;

            this.Left = (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2;
            this.Top = (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2;


            var dsDichVu = await _apiPhieuChiDinh.LayDanhMucDichVuAsync();
            guna2CboTenDV.DataSource = dsDichVu;
            guna2CboTenDV.DisplayMember = "Tendv";
            guna2CboTenDV.ValueMember = "Madv";

            //DỊCH VỤ
            var api = new ApiPhieuChiDinh();
            var dsDV = await api.LayDichVuTheoMaBN_MaPKAsync(_maBN, _maPK);
            guna2DataGridViewDS_DV.Rows.Clear();
            foreach (var item in dsDV)
            {
                guna2DataGridViewDS_DV.Rows.Add(
                    item.Mapcd,
                    item.Mapk,
                   item.NGAYLAP.ToString("dd/MM/yyyy"),
                   item.Trangthai


                );

            }

            //TOA THUỐC 


            // 👉 Gọi danh sách thuốc đã kê
            var dsThuocDaKe = await _apiToaThuoc.LayDanhSachThuocTheoBN_MaPKAsync(_maBN, _maPK);

            guna2DataGridViewCT_Thuoc.Rows.Clear();

            if (dsThuocDaKe.Count > 0)
            {
                foreach (var item in dsThuocDaKe)
                {
                    guna2DataGridViewCT_Thuoc.Rows.Add(
                        item.MATT,
                        item.MATHUOC,
                        item.TENTHUOC,
                        item.SONGAYUONG,
                        item.SANG,
                        item.TRUA,
                        item.TOI,
                        item.TONGSOLUONG

                    );
                }
            }

        }

        private async void guna2DataGridViewDS_DV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string mapcd = guna2DataGridViewDS_DV.Rows[e.RowIndex].Cells["MAPCD"].Value?.ToString();
                if (string.IsNullOrEmpty(mapcd)) return;

                var api = new ApiPhieuChiDinh();
                var data = await api.GetChiTietByMaPCDAsync(mapcd);

                // Xóa dữ liệu cũ trong bảng chi tiết
                guna2DataGridViewDS_DVCT.Rows.Clear();

                // Đổ dữ liệu thủ công
                foreach (var item in data)
                {
                    guna2DataGridViewDS_DVCT.Rows.Add(
                        item.MADV,
                        item.MACTDV,
                        item.TENCTDV,
                        item.TENPHONG,
                        item.MAPCD
                    );
                }
            }


        }
        private void LoadImageToPictureBox(string fileName)
        {
            try
            {
                // Đường dẫn ảnh trong thư mục dự án
                string imagePath = Path.Combine(Application.StartupPath, "hinhanh", "dichvu", fileName);

                // Nếu không tồn tại thì dùng ảnh mặc định
                if (!File.Exists(imagePath))
                    imagePath = Path.Combine(Application.StartupPath, "hinhanh", "dichvu", "no_image.png");

                // Giải phóng ảnh cũ trước khi load mới
                if (guna2PictureBox1.Image != null)
                {
                    guna2PictureBox1.Image.Dispose();
                    guna2PictureBox1.Image = null;
                }

                guna2PictureBox1.Image = Image.FromFile(imagePath);
                guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom; // Cho đẹp
            }
            catch
            {
                // Nếu có lỗi vẫn load ảnh no_image
                guna2PictureBox1.Image = Image.FromFile(Path.Combine(Application.StartupPath, "hinhanh", "dichvu", "no_image.png"));
                guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private async void guna2DataGridViewDS_DVCT_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maDV = guna2DataGridViewDS_DVCT.Rows[e.RowIndex].Cells["MaDV"].Value?.ToString();
            string maCTDV = guna2DataGridViewDS_DVCT.Rows[e.RowIndex].Cells["MaCTDV"].Value?.ToString();

            string MAPCD = guna2DataGridViewDS_DVCT.Rows[e.RowIndex].Cells["MAPCD_DVCT"].Value?.ToString();
            // ✅ LẤY ĐÚNG


            if (string.IsNullOrEmpty(maDV) || string.IsNullOrEmpty(MAPCD))
                return;

            var api = new ApiPhieuChiDinh();
            dynamic data = await api.GetChiTietPCD_By_DV(maDV, maCTDV, MAPCD);

            if (data != null)
            {
                guna2TextBtnMaPCD.Text = data.mapcd;
                guna2TxtMaPK.Text = data.mapk;
                guna2CboTenDV.Text = data.tendv;
                guna2TextNgayLap.Text = DateTime.Parse(data.ngaylap.ToString()).ToString("dd/MM/yyyy");
                guna2TextMoTa.Text = data.mota;
                guna2TextKetQua.Text = data.ketqua;


                // Lấy tên file ảnh từ API
                currentImageFileName = string.IsNullOrWhiteSpace((string)data.hinhanh)
                    ? "no_image.png"
                    : (string)data.hinhanh;

                string projectPath = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
                string imageFolder = Path.Combine(projectPath, "PhongKham", "hinhanh", "dichvu");
                string fullImagePath = Path.Combine(imageFolder, currentImageFileName);

                guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

                if (File.Exists(fullImagePath))
                    guna2PictureBox1.Image = Image.FromFile(fullImagePath);
                else
                    guna2PictureBox1.Image = Image.FromFile(Path.Combine(imageFolder, "no_image.png"));

            }
        }

        private void guna2BtnXemAnh_Click(object sender, EventArgs e)
        {
            string projectPath = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
            string imageFolder = Path.Combine(projectPath, "PhongKham", "hinhanh", "dichvu");
            string fullImagePath = Path.Combine(imageFolder, currentImageFileName);

            XemAnhDV frm = new XemAnhDV(fullImagePath);
            frm.ShowDialog();
        }
    }
}
