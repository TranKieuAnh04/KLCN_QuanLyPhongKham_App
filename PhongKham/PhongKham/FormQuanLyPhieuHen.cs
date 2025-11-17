using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhongKham.ApiServices;
using PhongKham.Interfaces;
using PhongKham.Models;
using PhongKham.Interfaces;
namespace PhongKham
{
    public partial class FormQuanLyPhieuHen : Form
    {
        
        private readonly ApiNhanVienTiepNhan _apiNhanVien = new ApiNhanVienTiepNhan();
        private readonly DangNhapResponse _nguoiDung;

        private readonly IFormCha _formCha;


        public FormQuanLyPhieuHen(DangNhapResponse nguoiDung, IFormCha formCha)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formCha = formCha;
        }

        private async void LoadPhieuHenTheoNgayVaGio(DateTime ngayChon, string gioChon)
        {
            var danhSach = await _apiNhanVien.LayTatCaPhieuHenAsync();
            if (danhSach == null || danhSach.Count == 0)
                return;

            dgvPhieuHen.AutoGenerateColumns = false;

            // ✅ Lấy trạng thái được chọn
            string trangThaiChon = cboTrangThai.SelectedItem?.ToString();

            // ✅ Bắt đầu lọc
            var dsLoc = danhSach
                .Where(p => p.NgayGioKham.HasValue && p.NgayGioKham.Value.Date == ngayChon.Date)
                .ToList();

            // ✅ Lọc theo giờ (nếu có chọn)
            if (!string.IsNullOrEmpty(gioChon) && gioChon != "Chọn giờ hẹn khám" && TimeSpan.TryParse(gioChon, out TimeSpan gioBatDau))
            {
                TimeSpan gioKetThuc = gioBatDau.Add(TimeSpan.FromMinutes(29));
                dsLoc = dsLoc
                    .Where(p => p.NgayGioKham.Value.TimeOfDay >= gioBatDau && p.NgayGioKham.Value.TimeOfDay <= gioKetThuc)
                    .ToList();
            }

            // ✅ Lọc theo trạng thái (nếu có chọn)
            if (!string.IsNullOrEmpty(trangThaiChon) && trangThaiChon != "Chọn trạng thái")
            {
                dsLoc = dsLoc
                    .Where(p => p.TrangThai?.Equals(trangThaiChon, StringComparison.OrdinalIgnoreCase) == true)
                    .ToList();
            }

            // ✅ Gán lại dữ liệu
            dgvPhieuHen.DataSource = dsLoc;
        }




        private void FormQuanLyPhieuHen_Load(object sender, EventArgs e)
        {
            dtpNgayhen.Value = DateTime.Now;
            TaiKhungGioHen();
            TaiKhungTrangThai();
            LoadPhieuHenTheoNgayVaGio(dtpNgayhen.Value, cboGioHen.SelectedItem?.ToString());
            dgvPhieuHen.ContextMenuStrip = contextMenuPhieuHen;
        }

        private void dtpNgayhen_ValueChanged(object sender, EventArgs e)
        {
            LoadPhieuHenTheoNgayVaGio(dtpNgayhen.Value, cboGioHen.SelectedItem?.ToString());
        }
        private void TaiKhungGioHen()
        {
            cboGioHen.Items.Clear();

            // ✅ Thêm item mặc định
            cboGioHen.Items.Add("Chọn giờ hẹn khám");

            // ✅ Thêm các khung giờ thật
            cboGioHen.Items.AddRange(new object[]
            {
        "08:00", "08:30", "09:00", "09:30",
        "10:00", "10:30", "11:00",
        "13:30", "14:00", "14:30",
        "15:00", "15:30", "16:00"
            });

            // ✅ Đặt mặc định hiển thị là "Chọn giờ hẹn khám"
            cboGioHen.SelectedIndex = 0;
        }

        private void TaiKhungTrangThai()
        {
            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add("Chọn trạng thái");
            cboTrangThai.Items.AddRange(new object[]
            {
        "Chưa tiếp nhận",
        "Đã tiếp nhận",
        "Đã hủy"
            });

            cboTrangThai.SelectedIndex = 0;
        }

        private void cboGioHen_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPhieuHenTheoNgayVaGio(dtpNgayhen.Value, cboGioHen.SelectedItem?.ToString());
        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPhieuHenTheoNgayVaGio(dtpNgayhen.Value, cboGioHen.SelectedItem?.ToString());
        }

        private void dgvPhieuHen_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvPhieuHen.ClearSelection();
                dgvPhieuHen.Rows[e.RowIndex].Selected = true;
                dgvPhieuHen.CurrentCell = dgvPhieuHen.Rows[e.RowIndex].Cells[0];
            }
        }

        private void btnTHSM1_Click(object sender, EventArgs e)
        {
            //if (dgvPhieuHen.SelectedRows.Count > 0)
            //{
            //    var phieu = dgvPhieuHen.SelectedRows[0].DataBoundItem as PhieuHenChiTietDto;
            //    if (phieu != null)
            //    {
            //        // 👉 Mở form Tạo hồ sơ trong pnlMain của form cha
            //        FormTaoHoSoB1 formHoSo = new FormTaoHoSoB1();
            //        _formCha.OpenChildForm(formHoSo);

            //        // 👉 Cập nhật tiêu đề hiển thị (nếu muốn)
            //        _formCha.lblTieuDe.Text = "TẠO HỒ SƠ MỚI";
            //    }
            //}
            if (dgvPhieuHen.SelectedRows.Count > 0)
            {
                var phieu = dgvPhieuHen.SelectedRows[0].DataBoundItem as PhieuHenChiTietDto;
                if (phieu != null)
                {
                    FormTaoHoSoB1 formHoSo = new FormTaoHoSoB1(
     nguoiDung: _nguoiDung,
     isFromLichHen: true,
     maBN: phieu.Mabn,
     maDK: phieu.Madk,
     formCha: _formCha, // ✅ kiểu IFormCha
     data: null
 );


                    _formCha.OpenChildForm(formHoSo);
                    _formCha.LabelTieuDe.Text = "TẠO HỒ SƠ MỚI";
                }
            }



        }

        private void btnHuyLH_Click(object sender, EventArgs e)
        {
            if (dgvPhieuHen.SelectedRows.Count > 0)
            {
                var phieu = dgvPhieuHen.SelectedRows[0].DataBoundItem as PhieuHenChiTietDto;
                if (phieu != null)
                {
                    var confirm = MessageBox.Show($"Bạn có chắc muốn hủy phiếu hẹn của {phieu.Tenbn} không?",
                                                  "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        // 👉 Gọi API hủy hoặc cập nhật trạng thái ở đây
                        MessageBox.Show("Đã hủy phiếu hẹn thành công!");
                    }
                }
            }
        }

        private void btnTHSM2_Click(object sender, EventArgs e)
        {
            FormTaoHoSoB1 formHoSo = new FormTaoHoSoB1(
       nguoiDung: _nguoiDung,
       isFromLichHen: false,  // tạo hồ sơ mới hoàn toàn
       maBN: null,
       maDK: null,
       formCha: _formCha,
       data: null
   );
            _formCha.OpenChildForm(formHoSo);
            _formCha.LabelTieuDe.Text = "TẠO HỒ SƠ MỚI";
        }

        private void btnClearTimKiem_Click(object sender, EventArgs e)
        {

        }
    }
}
