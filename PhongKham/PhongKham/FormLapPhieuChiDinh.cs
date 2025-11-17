using PhongKham.ApiServices;
using PhongKham.Models;
using PhongKhamAPI.Dtos;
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
    public partial class FormLapPhieuChiDinh : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly string _maBN; // ✅ mã bệnh nhân được truyền vào
        private readonly string _maPK; // ✅ mã bệnh nhân được truyền vào
        private readonly ApiPhieuChiDinh _apiPhieuChiDinh = new ApiPhieuChiDinh();
        private string currentImageFileName = "no_image.png";
        public FormLapPhieuChiDinh(string maBN, string maPK, DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _maBN = maBN;
            _maPK = maPK;
        }

            private async void FormLapPhieuChiDinh_Load(object sender, EventArgs e)
        {
            // ✅ 2. Gọi API
            var api = new ApiPhieuChiDinh();
            // 👉 Lấy mã phiếu chỉ định mới
            string maCD = await api.TaoMaCDMoiAsync();
            guna2TextBtnMaPCD.Text = maCD;
            guna2TxtMaPK.Text = _maPK;

            // 👉 Hiển thị ngày hiện tại
            guna2TextNgayLap.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // 👉 Lấy DS dịch vụ
            var dsDichVu = await api.LayDanhMucDichVuAsync();

            guna2CboTenDV.DataSource = dsDichVu;
            guna2CboTenDV.DisplayMember = "Tendv";
            guna2CboTenDV.ValueMember = "Madv";

            // 🔹 Load danh sách dịch vụ của bệnh nhân
            LoadDichVuByMaBN(_maBN, _maPK);
        }
        private async void LoadDichVuByMaBN(string maBN, string maPK)
        {
            try
            {
                var api = new ApiPhieuChiDinh();
                var dsDV = await api.LayDichVuTheoMaBN_MaPK_NgayHTAsync(maBN, maPK);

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

                Console.WriteLine($"🧾 Đã load {dsDV.Count} dịch vụ cho bệnh nhân {maBN}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách dịch vụ: " + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            }
        }
        private void HienThiDSChon(List<DVCT_DaChon> ds)
        {
            foreach (var item in ds)
            {
                guna2DataGridViewDS_DVCT.Rows.Add(item.MADV, item.MACTDV, item.TEN_CTDV, item.TENPHONG);

            }
        }

        private void guna2CirclebtnThemDV_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra có chọn dịch vụ không
            if (guna2CboTenDV.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ!", "Thông báo");
                return;
            }

            // 2. Lấy mã và tên dịch vụ từ ComboBox
            string maDV = guna2CboTenDV.SelectedValue.ToString();
            string tenDV = guna2CboTenDV.Text;

            // 3. Mở form ChiTietDV để chọn chi tiết dịch vụ
            using (var frm = new ChiTietDV(maDV, tenDV))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // 4. Hiển thị danh sách chi tiết dịch vụ đã chọn
                    HienThiDSChon(frm.dsChon);

                    string mapcd = guna2TextBtnMaPCD.Text.Trim();

                    // ✅ Không thêm dòng nếu MAPCD đã tồn tại trong DataGridView
                    bool daTonTai = false;
                    foreach (DataGridViewRow row in guna2DataGridViewDS_DV.Rows)
                    {
                        if (row.Cells["MAPCD"].Value != null && row.Cells["MAPCD"].Value.ToString() == mapcd)
                        {
                            daTonTai = true;
                            break;
                        }
                    }
                    if (!daTonTai)
                    {
                        guna2DataGridViewDS_DV.Rows.Add(
                            mapcd,                                 // MAPCD
                            guna2TxtMaPK.Text,                     // MAPK hiện tại
                            DateTime.Now.ToString("dd/MM/yyyy HH:mm"), // Ngày lập
                            "Chưa thanh toán"                      // Trạng thái
                        );
                    }
                }
            }

        }

        private async void guna2ButtonLuuPhieu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maBN))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }
            if (guna2DataGridViewDS_DV.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dịch vụ nào để lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🆕 Lấy MAPCD nếu có (ví dụ textbox ẩn hoặc biến lưu tạm)
            string mapcdHienTai = guna2TextBtnMaPCD.Text?.Trim(); // thêm TextBox MAPCD vào form nếu chưa có

            var request = new ToaChiDinhRequest
            {
                MAPCD = mapcdHienTai,  // ✅ truyền MAPCD lên API
                MAPK = guna2TxtMaPK.Text,
                MABN = _maBN,
                MABS = _nguoiDung.MaNguoiDung,
                TRANGTHAI = "Chưa thanh toán",
                MOTA = guna2TextMoTa.Text,
                NGAYLAP = DateTime.Now, // thêm ngày lập hiện tại
                DanhSachDV = new List<ChiTietCDRequest>()
            };

            foreach (DataGridViewRow row in guna2DataGridViewDS_DVCT.Rows)
            {
                if (row.IsNewRow) continue;

                string maDV = row.Cells["MADV"].Value?.ToString();
                string maCTDV = row.Cells["MACTDV"].Value?.ToString();

                if (!string.IsNullOrEmpty(maDV) && !string.IsNullOrEmpty(maCTDV))
                {
                    request.DanhSachDV.Add(new ChiTietCDRequest
                    {
                        MADV = maDV,
                        MACTDV = maCTDV
                    });
                }
            }


            try
            {
                var api = new ApiPhieuChiDinh();
                string result = await api.LuuPhieuChiDinhAsync(request);

                MessageBox.Show(" Lưu phiếu chỉ định thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dynamic res = Newtonsoft.Json.JsonConvert.DeserializeObject(result);

                if (res != null && res.mapcd != null)
                {
                    guna2TextBtnMaPCD.Text = res.mapcd.ToString(); // lưu lại MAPCD đúng
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(" Lỗi khi lưu phiếu chỉ định: " + ex.Message,
                 "Lỗi",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Error);

            }

            // 🔹 Load danh sách dịch vụ của bệnh nhân
            LoadDichVuByMaBN(_maBN, _maPK);
        }

        private async void guna2DataGridViewDS_DV_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private async void guna2DataGridViewDS_DVCT_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

                //guna2TextBtnMaPCD.Text = data.MAPCD;
                //guna2TxtMaPK.Text = data.MAPK;
                //guna2CboTenDV.Text = data.TENDV;
                //guna2TextNgayLap.Text = DateTime.Parse(data.NGAYLAP.ToString()).ToString("dd/MM/yyyy");
                //guna2TextMoTa.Text = data.MOTA;
                //guna2TextKetQua.Text = data.KETQUA;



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
