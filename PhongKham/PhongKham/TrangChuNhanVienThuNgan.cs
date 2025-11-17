using Newtonsoft.Json;
using PhongKham.ApiServices;
using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PhongKham
{
    public partial class TrangChuNhanVienThuNgan : Form
    {
        private readonly DangNhapResponse _nguoiDung;
        private readonly ApiPhieuChiDinh _api = new ApiPhieuChiDinh();
        private readonly ApiToaThuoc _apiToaThuoc = new ApiToaThuoc();
        private readonly ApiBenhNhan _apiBenhNhan = new ApiBenhNhan();
        private string _mapcdHienTai;   // Lưu MAPCD khi click dgvPhieuCDCLS
        private string _mattHienTai;
        private string _maptnHienTai;
        private DataTable _dsHoaDonGoc;

        private readonly ApiChiTietLichKham _apiChiTietLichKham = new ApiChiTietLichKham();

        private readonly FormNhanVienThuNgan _formCha;
        public TrangChuNhanVienThuNgan(DangNhapResponse nguoiDung, FormNhanVienThuNgan formCha)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
            _formCha = formCha;
        }

        
        private async void LoadDanhSachHoaDon()
        {
            var api = new ApiHoaDon();
            var dsHoaDon = await api.LayDanhSachHoaDonAsync();

            if (dsHoaDon != null)
            {
                var dt = new DataTable();
                dt.Columns.Add("LoaiPhieu");
                dt.Columns.Add("MaPhieu");
                dt.Columns.Add("Mapk");
                dt.Columns.Add("Mabn");
                dt.Columns.Add("Tenbn");
                dt.Columns.Add("Thanhtien");
                dt.Columns.Add("Trangthai");

                foreach (var item in dsHoaDon)
                {
                    dt.Rows.Add(
                        item["loaiPhieu"]?.ToString(),
                        item["maPhieu"]?.ToString(),
                        item["mapk"]?.ToString(),
                        item["mabn"]?.ToString(),
                        item["tenbn"]?.ToString(),
                        item["tongTien"]?.ToString(),
                        item["trangThai"]?.ToString()
                    );
                }

                _dsHoaDonGoc = dt; // ✅ lưu lại danh sách gốc
                dgvHoaDon.AutoGenerateColumns = false;
                dgvHoaDon.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách hóa đơn.", "Thông báo");
            }
        }



        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadLoaiHoaDon()
        {
            cboLoaiHD.Items.Clear();
            cboLoaiHD.Items.Add("Tất cả");
            cboLoaiHD.Items.Add("Phiếu tiếp nhận");
            cboLoaiHD.Items.Add("Phiếu chỉ định");
            cboLoaiHD.Items.Add("Toa thuốc");
            cboLoaiHD.SelectedIndex = 0;
        }
        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add("Chưa thanh toán");
            cboTrangThai.Items.Add("Đã thanh toán");
            cboTrangThai.SelectedIndex = 0;
        }
        private void LocDuLieu()
        {
            if (_dsHoaDonGoc == null || _dsHoaDonGoc.Rows.Count == 0)
                return;

            string loaiChon = cboLoaiHD.SelectedItem?.ToString() ?? "Tất cả";
            string trangThaiChon = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả";

            // Tạo filter động
            List<string> filters = new List<string>();

            if (loaiChon != "Tất cả")
                filters.Add($"LoaiPhieu = '{loaiChon}'");

            if (trangThaiChon != "Tất cả")
                filters.Add($"Trangthai = '{trangThaiChon}'");

            // Gộp điều kiện filter
            string filterExpression = string.Join(" AND ", filters);

            DataView view = new DataView(_dsHoaDonGoc);
            view.RowFilter = filterExpression;

            dgvHoaDon.DataSource = view;
        }

        private void TrangChuNhanVienThuNgan_Load(object sender, EventArgs e)
        {
            // Khởi tạo combobox
            LoadLoaiHoaDon();
            LoadTrangThai();

            // Sau khi có combobox -> load dữ liệu
            LoadDanhSachHoaDon();
        }

        private void cboLoaiHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDuLieu();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDuLieu();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnClearTimKiem.Visible = !string.IsNullOrEmpty(txtTimKiem.Text);
        }

        private void btnClearTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            btnClearTimKiem.Visible = false;
            LoadDanhSachHoaDon();
        }

        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            var api = new ApiHoaDon();
            var ketQua = await api.TimKiemHoaDonAsync(tuKhoa);

            if (ketQua != null && ketQua.Count > 0)
            {
                var dt = new DataTable();
                dt.Columns.Add("LoaiPhieu");
                dt.Columns.Add("MaPhieu");
                dt.Columns.Add("Mapk");   // ✅ thay vì CCCD
                dt.Columns.Add("Mabn");
                dt.Columns.Add("Tenbn");
                dt.Columns.Add("Thanhtien");
                dt.Columns.Add("Trangthai");

                foreach (var item in ketQua)
                {
                    dt.Rows.Add(
                        item["loaiPhieu"]?.ToString(),
                        item["maPhieu"]?.ToString(),
                        item["mapk"]?.ToString(),   // ✅ thay vì CCCD
                        item["mabn"]?.ToString(),
                        item["tenbn"]?.ToString(),
                        item["tongTien"]?.ToString(),
                        item["trangThai"]?.ToString()
                    );
                }

                dgvHoaDon.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp.", "Thông báo");
            }
        }

        private void dgvHoaDon_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvHoaDon.ClearSelection();
                dgvHoaDon.Rows[e.RowIndex].Selected = true;
                dgvHoaDon.CurrentCell = dgvHoaDon.Rows[e.RowIndex].Cells[0];
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvHoaDon.SelectedRows[0];
            string loaiPhieu = row.Cells["LoaiPhieu"].Value?.ToString();
            string maPhieu = row.Cells["MaPhieu"].Value?.ToString();
            string maBn = row.Cells["Mabn"].Value?.ToString();
            string mapk = row.Cells["Mapk"].Value?.ToString();

            // 🔹 Truyền dữ liệu sang FormThanhToan
            FormThanhToan formTT = new FormThanhToan(_nguoiDung,loaiPhieu, mapk, maPhieu, maBn);
            formTT.ShowDialog();
        }
    }
}
