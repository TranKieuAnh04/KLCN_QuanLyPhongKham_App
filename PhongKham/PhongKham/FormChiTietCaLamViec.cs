using PhongKham.ApiServices;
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
    public partial class FormChiTietCaLamViec : Form
    {
        private string _maNguoi;
        private string _loaiNguoi; // "BS" hoặc "NV"
        private ApiBacSi _apiBS = new ApiBacSi();
        private ApiNhanVienTiepNhan _apiNV = new ApiNhanVienTiepNhan();
        private DangNhapResponse _nguoiDung;

        public FormChiTietCaLamViec(string maNguoi, string loaiNguoi, DangNhapResponse nguoiDung)
        {
            InitializeComponent();
            _maNguoi = maNguoi;
            _loaiNguoi = loaiNguoi;
            _nguoiDung = nguoiDung;
        }

        private async void FormChiTietCaLamViec_Load(object sender, EventArgs e)
        {


            // Hiển thị tuần hiện tại
            HienThiNgayTrongTuan(dtpChonNgay.Value);

            // ✅ Gọi hàm tải lịch làm việc bác sĩ
            await TaiLichLamViecTheoNguoi();
        }

        private async void dtpChonNgay_ValueChanged(object sender, EventArgs e)
        {
            HienThiNgayTrongTuan(dtpChonNgay.Value);
            await TaiLichLamViecTheoNguoi();
        }
        private void HienThiNgayTrongTuan(DateTime ngayChon)
        {
            // Tìm ngày Thứ 2 của tuần chứa ngày được chọn
            DateTime thuHai = ngayChon.AddDays(-(int)ngayChon.DayOfWeek + (int)DayOfWeek.Monday);

            // Nếu chọn Chủ nhật, ta phải lùi lại 6 ngày để lấy đúng tuần
            if (ngayChon.DayOfWeek == DayOfWeek.Sunday)
                thuHai = ngayChon.AddDays(-6);

            // Tính các ngày còn lại trong tuần
            lblNgayCuaThu2.Text = thuHai.ToString("dd/MM/yyyy");
            lblNgayThu3.Text = thuHai.AddDays(1).ToString("dd/MM/yyyy");
            lblNgayThu4.Text = thuHai.AddDays(2).ToString("dd/MM/yyyy");
            lblNgayThu5.Text = thuHai.AddDays(3).ToString("dd/MM/yyyy");
            lblNgayThu6.Text = thuHai.AddDays(4).ToString("dd/MM/yyyy");
            lblNgayThu7.Text = thuHai.AddDays(5).ToString("dd/MM/yyyy");
            lblNgayChuNhat.Text = thuHai.AddDays(6).ToString("dd/MM/yyyy");
        }
        //private async Task TaiLichLamViecTheoBacSi()
        //{

        //        try
        //        {
        //            // ✅ Lấy danh sách lịch dựa theo loại
        //            var danhSach = _loaiNguoi == "BS"
        //                ? await _apiBS.LayLichLamViecTheoBacSiAsync(_maNguoi)
        //                : await _apiNV.LayLichLamViecTheoNhanVienAsync(_maNguoi);

        //            foreach (var ctrl in tblLichLamViec.Controls.OfType<FlowLayoutPanel>())
        //                ctrl.Controls.Clear();

        //            if (danhSach == null || danhSach.Count == 0)
        //            {
        //                MessageBox.Show($"Không có lịch làm việc cho {_loaiNguoi}.", "Thông báo");
        //                return;
        //            }

        //            DateTime thuHai = dtpChonNgay.Value.AddDays(-(int)dtpChonNgay.Value.DayOfWeek + (int)DayOfWeek.Monday);
        //            if (dtpChonNgay.Value.DayOfWeek == DayOfWeek.Sunday)
        //                thuHai = dtpChonNgay.Value.AddDays(-6);
        //            DateTime chuNhat = thuHai.AddDays(6);

        //            var lichTrongTuan = danhSach
        //                .Where(l => l.NgayLamViec.Date >= thuHai.Date && l.NgayLamViec.Date <= chuNhat.Date)
        //                .ToList();

        //            foreach (var lich in lichTrongTuan)
        //            {
        //                var uc = new ucLichLamViec();
        //                string gioBatDau = lich.GioBatDau ?? "";
        //                string gioKetThuc = lich.GioKetThuc ?? "";
        //                string maPhong = _loaiNguoi == "BS" ? lich.MaBS : lich.MaNV;

        //                uc.SetData(maPhong, lich.CaLam, gioBatDau, gioKetThuc, lich.NgayLamViec);

        //                DayOfWeek thu = lich.NgayLamViec.DayOfWeek;
        //                bool laCaSang = lich.CaLam != null && lich.CaLam.ToLower().Contains("sáng");

        //                FlowLayoutPanel panel = null;
        //                switch (thu)
        //                {
        //                    case DayOfWeek.Monday: panel = laCaSang ? flowThu2_Sang : flowThu2_Chieu; break;
        //                    case DayOfWeek.Tuesday: panel = laCaSang ? flowThu3_Sang : flowThu3_Chieu; break;
        //                    case DayOfWeek.Wednesday: panel = laCaSang ? flowThu4_Sang : flowThu4_Chieu; break;
        //                    case DayOfWeek.Thursday: panel = laCaSang ? flowThu5_Sang : flowThu5_Chieu; break;
        //                    case DayOfWeek.Friday: panel = laCaSang ? flowThu6_Sang : flowThu6_Chieu; break;
        //                    case DayOfWeek.Saturday: panel = laCaSang ? flowThu7_Sang : flowThu7_Chieu; break;
        //                    case DayOfWeek.Sunday: panel = laCaSang ? flowChuNhat_Sang : flowChuNhat_Chieu; break;
        //                }

        //                panel?.Controls.Add(uc);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"❌ Lỗi khi tải lịch làm việc:\n{ex.Message}", "Lỗi",
        //                MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }


        //    //try
        //    //{
        //    //    var danhSach = await _api.LayLichLamViecTheoBacSiAsync(_maBacSi);

        //    //    // Xóa toàn bộ control cũ
        //    //    foreach (var ctrl in tblLichLamViec.Controls.OfType<FlowLayoutPanel>())
        //    //    {
        //    //        ctrl.Controls.Clear();
        //    //    }

        //    //    if (danhSach == null || danhSach.Count == 0)
        //    //    {
        //    //        MessageBox.Show("Không có lịch làm việc cho bác sĩ này.", "Thông báo");
        //    //        return;
        //    //    }

        //    //    // ✅ Xác định khoảng ngày của tuần đang chọn
        //    //    DateTime thuHai = dtpChonNgay.Value.AddDays(-(int)dtpChonNgay.Value.DayOfWeek + (int)DayOfWeek.Monday);
        //    //    if (dtpChonNgay.Value.DayOfWeek == DayOfWeek.Sunday)
        //    //        thuHai = dtpChonNgay.Value.AddDays(-6);
        //    //    DateTime chuNhat = thuHai.AddDays(6);

        //    //    // ✅ Lọc lịch theo tuần đang hiển thị
        //    //    var lichTrongTuan = danhSach
        //    //        .Where(l => l.NgayLamViec.Date >= thuHai.Date && l.NgayLamViec.Date <= chuNhat.Date)
        //    //        .ToList();

        //    //    if (lichTrongTuan.Count == 0)
        //    //    {
        //    //        MessageBox.Show("Không có lịch làm việc trong tuần này.", "Thông báo");
        //    //        return;
        //    //    }

        //    //    // ✅ Hiển thị lịch đã lọc
        //    //    foreach (var lich in lichTrongTuan)
        //    //    {
        //    //        Console.WriteLine($"⏰ Ngày: {lich.NgayLamViec} | {lich.CaLam} | {lich.GioBatDau} - {lich.GioKetThuc}");
        //    //        var uc = new ucLichLamViec();
        //    //        string gioBatDau = lich.GioBatDau ?? "";
        //    //        string gioKetThuc = lich.GioKetThuc ?? "";
        //    //        uc.SetData(lich.MaPhong, lich.CaLam, gioBatDau, gioKetThuc, lich.NgayLamViec);



        //    //        // Xác định thứ & ca làm
        //    //        DayOfWeek thu = lich.NgayLamViec.DayOfWeek;
        //    //        bool laCaSang = lich.CaLam != null && lich.CaLam.ToLower().Contains("sáng");

        //    //        FlowLayoutPanel panel = null;
        //    //        switch (thu)
        //    //        {
        //    //            case DayOfWeek.Monday: panel = laCaSang ? flowThu2_Sang : flowThu2_Chieu; break;
        //    //            case DayOfWeek.Tuesday: panel = laCaSang ? flowThu3_Sang : flowThu3_Chieu; break;
        //    //            case DayOfWeek.Wednesday: panel = laCaSang ? flowThu4_Sang : flowThu4_Chieu; break;
        //    //            case DayOfWeek.Thursday: panel = laCaSang ? flowThu5_Sang : flowThu5_Chieu; break;
        //    //            case DayOfWeek.Friday: panel = laCaSang ? flowThu6_Sang : flowThu6_Chieu; break;
        //    //            case DayOfWeek.Saturday: panel = laCaSang ? flowThu7_Sang : flowThu7_Chieu; break;
        //    //            case DayOfWeek.Sunday: panel = laCaSang ? flowChuNhat_Sang : flowChuNhat_Chieu; break;
        //    //        }

        //    //        panel?.Controls.Add(uc);
        //    //    }


        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    MessageBox.Show($"❌ Lỗi khi tải lịch làm việc:\n{ex.Message}", "Lỗi",
        //    //        MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //}
        //}
        private async Task TaiLichLamViecTheoNguoi()
        {
            try
            {
                // Lấy danh sách lịch
                var danhSach = _loaiNguoi == "BS"
                    ? await _apiBS.LayLichLamViecTheoBacSiAsync(_maNguoi)
                    : await _apiNV.LayLichLamViecTheoNhanVienAsync(_maNguoi);

                // Xóa control cũ
                foreach (var ctrl in tblLichLamViec.Controls.OfType<FlowLayoutPanel>())
                    ctrl.Controls.Clear();

                if (danhSach == null || danhSach.Count == 0)
                {
                    MessageBox.Show($"Không có lịch làm việc cho {_loaiNguoi}.", "Thông báo");
                    return;
                }

                // Xác định tuần hiện tại
                DateTime thuHai = dtpChonNgay.Value.AddDays(-(int)dtpChonNgay.Value.DayOfWeek + (int)DayOfWeek.Monday);
                if (dtpChonNgay.Value.DayOfWeek == DayOfWeek.Sunday)
                    thuHai = dtpChonNgay.Value.AddDays(-6);
                DateTime chuNhat = thuHai.AddDays(6);

                // Lọc lịch trong tuần
                var lichTrongTuan = danhSach
                    .Where(l => l.NgayLamViec.ToLocalTime().Date >= thuHai.Date &&
                                l.NgayLamViec.ToLocalTime().Date <= chuNhat.Date)
                    .ToList();

                if (lichTrongTuan.Count == 0)
                {
                    MessageBox.Show($"Không có lịch làm việc trong tuần này cho {_loaiNguoi}.", "Thông báo");
                    return;
                }

                // Hiển thị lịch
                foreach (var lich in lichTrongTuan)
                {
                    var uc = new ucLichLamViec();
                    string gioBatDau = lich.GioBatDau ?? "";
                    string gioKetThuc = lich.GioKetThuc ?? "";

                    // Mã phòng làm việc, nếu nhân viên không có thì để rỗng
                    string maPhong = !string.IsNullOrEmpty(lich.MaPhong) ? lich.MaPhong :
                                     _loaiNguoi == "BS" ? lich.MaBS : lich.MaNV;

                    uc.SetData(maPhong, lich.CaLam, gioBatDau, gioKetThuc, lich.NgayLamViec.ToLocalTime());

                    DayOfWeek thu = lich.NgayLamViec.ToLocalTime().DayOfWeek;
                    bool laCaSang = lich.CaLam?.ToLower().Contains("sáng") ?? false;
                    // Xác định panel theo thứ và ca sáng/chieu
                    FlowLayoutPanel panel = null;
                    switch (thu)
                    {
                        case DayOfWeek.Monday:
                            panel = laCaSang ? flowThu2_Sang : flowThu2_Chieu;
                            break;
                        case DayOfWeek.Tuesday:
                            panel = laCaSang ? flowThu3_Sang : flowThu3_Chieu;
                            break;
                        case DayOfWeek.Wednesday:
                            panel = laCaSang ? flowThu4_Sang : flowThu4_Chieu;
                            break;
                        case DayOfWeek.Thursday:
                            panel = laCaSang ? flowThu5_Sang : flowThu5_Chieu;
                            break;
                        case DayOfWeek.Friday:
                            panel = laCaSang ? flowThu6_Sang : flowThu6_Chieu;
                            break;
                        case DayOfWeek.Saturday:
                            panel = laCaSang ? flowThu7_Sang : flowThu7_Chieu;
                            break;
                        case DayOfWeek.Sunday:
                            panel = laCaSang ? flowChuNhat_Sang : flowChuNhat_Chieu;
                            break;
                        default:
                            panel = null;
                            break;
                    }

                    panel?.Controls.Add(uc);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi tải lịch làm việc:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void dtpChonNgay_ValueChanged_1(object sender, EventArgs e)
        {

            HienThiNgayTrongTuan(dtpChonNgay.Value);
            await TaiLichLamViecTheoNguoi();
        }
    }
}
