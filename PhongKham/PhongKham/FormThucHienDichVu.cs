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

namespace PhongKham
{
    public partial class FormThucHienDichVu : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiPhieuChiDinh _apiPhieuChiDinh = new ApiPhieuChiDinh();
        private string currentImageFileName = "no_image.png";
        public FormThucHienDichVu(DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }
        private async Task LoadDanhSachDichVuHomNayAsync()
        {
            var danhSach = await _apiPhieuChiDinh.GetDichVuHomNayAsync();

            guna2DataGridViewDS_DV.Rows.Clear();

            foreach (var item in danhSach)
            {
                guna2DataGridViewDS_DV.Rows.Add(
                    item.MaPCD,
                    item.MaPK,
                    item.MaBN,
                    item.TenBN,
                    item.TrangThai
                );
            }
        }

        private async void FormThucHienDichVu_Load(object sender, EventArgs e)
        {
            await LoadDanhSachDichVuHomNayAsync();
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
                guna2TxtMaDV.Text = data.madv;
                guna2TxtMaCTDV.Text = data.mactdv;
                guna2TxtTenDV.Text = data.tendv;
                guna2TxtMaBN.Text = data.mabn;
                guna2TxtTenBN.Text = data.tenbn;

                guna2TxtMoTa.Text = data.mota;

       
     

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

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Title = "Chọn ảnh bác sĩ";
                    openFile.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        guna2PictureBox1.Image = Image.FromFile(openFile.FileName);
                        guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                        guna2PictureBox1.Tag = openFile.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //private void btnHuyBo_Click(object sender, EventArgs e)
        //{

        //}

        //private async void btnCapNhat_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string ketqua = guna2TxtKetQua.Text.Trim();
        //        string mapcd = guna2TextBtnMaPCD.Text.Trim();
        //        string madv = guna2TxtMaDV.Text.Trim();
        //        string mactdv = guna2TxtMaCTDV.Text.Trim();

        //        // 🖼️ 1. Lưu hình ảnh
        //        string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
        //        string imageFolder = Path.Combine(projectRoot, "PhongKham", "hinhanh", "dichvu");
        //        if (!Directory.Exists(imageFolder))
        //            Directory.CreateDirectory(imageFolder);

        //        string imageFileName = $"{mapcd}_{mactdv}_{madv}.jpg";
        //        string imagePath = Path.Combine(imageFolder, imageFileName);

        //        if (guna2PictureBox1.Tag != null && File.Exists(guna2PictureBox1.Tag.ToString()))
        //            File.Copy(guna2PictureBox1.Tag.ToString(), imagePath, true);
        //        else
        //        {
        //            string defaultImagePath = Path.Combine(imageFolder, "no_image.png");
        //            if (File.Exists(defaultImagePath))
        //                File.Copy(defaultImagePath, imagePath, true);
        //        }

        //        // 🧠 2. Gọi API cập nhật
        //        var api = new ApiPhieuChiDinh();
        //        bool result = await api.CapNhatChiTietCDAsync(mapcd, madv, mactdv, ketqua, imageFileName);

        //        if (result)
        //            MessageBox.Show("✅ Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        else
        //            MessageBox.Show("❌ Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"⚠️ Lỗi khi cập nhật: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //}
        private async void btnCapNhat_Click(object sender, EventArgs e)
        {
            bool result = false; // khai báo bên ngoài try
            try
            {
                string ketqua = guna2TxtKetQua.Text.Trim();
                string mapcd = guna2TextBtnMaPCD.Text.Trim();
                string madv = guna2TxtMaDV.Text.Trim();
                string mactdv = guna2TxtMaCTDV.Text.Trim();

                // 🖼️ Lưu hình ảnh
                string projectRoot = Directory.GetParent(Application.StartupPath).Parent.Parent.FullName;
                string imageFolder = Path.Combine(projectRoot, "PhongKham", "hinhanh", "dichvu");
                if (!Directory.Exists(imageFolder))
                    Directory.CreateDirectory(imageFolder);

                string imageFileName = $"{mapcd}_{mactdv}_{madv}.jpg";
                string imagePath = Path.Combine(imageFolder, imageFileName);

                if (guna2PictureBox1.Tag != null && File.Exists(guna2PictureBox1.Tag.ToString()))
                    File.Copy(guna2PictureBox1.Tag.ToString(), imagePath, true);
                else
                {
                    string defaultImagePath = Path.Combine(imageFolder, "no_image.png");
                    if (File.Exists(defaultImagePath))
                        File.Copy(defaultImagePath, imagePath, true);
                }

                // 🧠 Gọi API cập nhật
                var api = new ApiPhieuChiDinh();
                result = await api.CapNhatChiTietCDAsync(mapcd, madv, mactdv, ketqua, imageFileName);

                if (result)
                {
                    MessageBox.Show("✅ Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Làm trống dữ liệu nhập
                    guna2TxtTenDV.Text = "";
                    guna2TxtMaBN.Text = "";
                    guna2TxtTenBN.Text = "";
                    guna2TxtKetQua.Text = "";
                    guna2TxtMaCTDV.Text = "";
                    guna2TxtMaDV.Text = "";
                    //guna2TextBtnMaPCD.Text = "";
                    guna2TxtMoTa.Text = "";

                    guna2PictureBox1.Image = null;
                    guna2PictureBox1.Tag = null;

                    // Chuyển dòng vừa cập nhật thành màu xám và ReadOnly
                    foreach (DataGridViewRow row in guna2DataGridViewDS_DVCT.Rows)
                    {
                        if (row.Cells["MADV"].Value?.ToString() == madv &&
                            row.Cells["MACTDV"].Value?.ToString() == mactdv)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                            row.DefaultCellStyle.ForeColor = Color.DarkGray;
                            row.ReadOnly = true;
                            row.DefaultCellStyle.SelectionBackColor = Color.LightGray;
                            row.DefaultCellStyle.SelectionForeColor = Color.DarkGray;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("❌ Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"⚠️ Lỗi khi cập nhật: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnChonAnh_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Title = "Chọn ảnh bác sĩ";
                    openFile.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        guna2PictureBox1.Image = Image.FromFile(openFile.FileName);
                        guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                        guna2PictureBox1.Tag = openFile.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private async void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                // Giả sử bạn có textbox hoặc biến lưu MAPCD hiện tại
                string mapcd = guna2TextBtnMaPCD.Text.Trim();

                if (string.IsNullOrEmpty(mapcd))
                {
                    MessageBox.Show("Vui lòng chọn phiếu cần cập nhật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool result = await _apiPhieuChiDinh.CapNhatTrangThaiPhieuAsync(mapcd);

                if (result)
                {
                    MessageBox.Show("✅ Cập nhật trạng thái phiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Có thể load lại danh sách hoặc reset form
                    await LoadDanhSachDichVuHomNayAsync();
                }
                else
                {
                    MessageBox.Show("❌ Cập nhật thất bại. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"⚠️ Lỗi khi cập nhật: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            guna2DataGridViewDS_DVCT.Rows.Clear();
            // Làm trống dữ liệu nhập
            guna2TxtTenDV.Text = "";
            guna2TxtMaBN.Text = "";
            guna2TxtTenBN.Text = "";
            guna2TxtKetQua.Text = "";
            guna2TxtMaCTDV.Text = "";
            guna2TxtMaDV.Text = "";
            guna2TextBtnMaPCD.Text = "";
            guna2TxtMoTa.Text = "";

            guna2PictureBox1.Image = null;
            guna2PictureBox1.Tag = null;
            

        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            // Làm trống dữ liệu nhập
            guna2TxtTenDV.Text = "";
            guna2TxtMaBN.Text = "";
            guna2TxtTenBN.Text = "";
            guna2TxtKetQua.Text = "";
            guna2TxtMaCTDV.Text = "";
            guna2TxtMaDV.Text = "";
            guna2TextBtnMaPCD.Text = "";
            guna2TxtMoTa.Text = "";

            guna2PictureBox1.Image = null;
            guna2PictureBox1.Tag = null;
            guna2DataGridViewDS_DVCT.Rows.Clear();
        }
    }
}
