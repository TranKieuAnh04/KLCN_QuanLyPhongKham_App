using System;
using System.Net.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq; // cần import gói Newtonsoft.Json
using PhongKham.Models;
namespace PhongKham.ApiServices
{
    public class ApiHoaDon : ApiBase
    {
        // 🔹 Gọi API tính tiền cho 1 bệnh nhân
        // 🔹 Gọi API tính tiền theo mã bệnh nhân và (nếu có) mã phiếu
        public async Task<(decimal tongGoc, decimal bhytTra, decimal benhNhanTra)>
            TinhTienTheoMaBenhNhanAsync(string maBN, string maPhieu = null)
        {
            try
            {
                string url = string.IsNullOrEmpty(maPhieu)
                    ? $"Hoadons/TinhTienHoaDon/{maBN}"
                    : $"Hoadons/TinhTienHoaDon/{maBN}/{maPhieu}";

                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var json = JObject.Parse(jsonString);

                    decimal tongPhieu = json["tongPhieuChiDinh"]?.Value<decimal>() ?? 0;
                    decimal tongToa = json["tongToaThuoc"]?.Value<decimal>() ?? 0;
                    decimal tongTiepNhan = json["tongTiepNhan"]?.Value<decimal>() ?? 0;
                    decimal tongGoc = tongPhieu + tongToa + tongTiepNhan;

                    decimal tyLeBHYT = json["tyLeBHYT"]?.Value<decimal>() ?? 0;
                    bool coBHYT = json["coBHYT"]?.Value<bool>() ?? false;
                    decimal tongThanhToan = json["tongTienThanhToan"]?.Value<decimal>() ?? 0;

                    decimal bhytTra = coBHYT ? tongGoc * (tyLeBHYT / 100) : 0;
                    decimal benhNhanTra = tongThanhToan;

                    return (tongGoc, bhytTra, benhNhanTra);
                }
                else
                {
                    Console.WriteLine($"❌ Lỗi API: {response.StatusCode}");
                    return (0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi tính tiền: {ex.Message}");
                return (0, 0, 0);
            }
        }

        // 🔹 Gọi API tạo thủ tục
        public async Task<string> TaoThuTucTinhTienAsync()
        {
            var response = await _client.PostAsync("Hoadons/TaoThuTucTinhTien", null);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return $"❌ Lỗi tạo thủ tục: {error}";
            }
        }
        // Hàm lấy MAPK tự động, dùng _client thay vì tạo HttpClient mới
        public async Task<string> LayMaPKTuDongAsync(string maPCD, string maTT, string maPTN)
        {
            try
            {
                string url = null;

                if (!string.IsNullOrEmpty(maPCD))
                    url = $"PhieuChiDinh/GetMaPK/{maPCD}";
                else if (!string.IsNullOrEmpty(maTT))
                    url = $"ToaThuoc/GetMaPK/{maTT}";
                else if (!string.IsNullOrEmpty(maPTN))
                    return null; // phiếu tiếp nhận -> MAPK = null
                else
                    return null;

                var res = await _client.GetAsync(url);
                if (!res.IsSuccessStatusCode) return null;

                var json = await res.Content.ReadAsStringAsync();
                dynamic data = JsonConvert.DeserializeObject(json);
                return data?.mapk?.ToString();
            }
            catch
            {
                return null;
            }
        }


        // 🔹 Gọi API lưu hóa đơn
        public async Task<bool> LuuHoaDonAsync(HoaDonModel model)
        {
            try
            {
                // Serialize model và hiển thị JSON trước khi gửi
                var json = JsonConvert.SerializeObject(model, Formatting.Indented);
                Console.WriteLine("JSON gửi lên API:\n" + json);

                var jsonContent = new StringContent(
                    json,
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _client.PostAsync("Hoadons/create", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("✅ API lưu hóa đơn thành công: " + result);
                    return true;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"❌ API lưu hóa đơn thất bại ({response.StatusCode}): {error}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API lưu hóa đơn: {ex.Message}");
                return false;
            }
        }
        // 🔹 Gọi API lấy danh sách hóa đơn (gộp Phiếu tiếp nhận, Phiếu chỉ định, Toa thuốc)
        public async Task<JArray> LayDanhSachHoaDonAsync()
        {
            try
            {
                // Gọi API gộp bạn vừa tạo
                var response = await _client.GetAsync("Hoadons/DanhSachHoaDon");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Lỗi API: {response.StatusCode}");
                    return null;
                }

                // Đọc dữ liệu JSON trả về
                var jsonString = await response.Content.ReadAsStringAsync();

                // Dữ liệu trả về là một mảng JSON
                var dataArray = JArray.Parse(jsonString);

                Console.WriteLine($"✅ Đã load {dataArray.Count} phiếu từ API DanhSachHoaDon");
                return dataArray;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi load danh sách hóa đơn: {ex.Message}");
                return null;
            }
        }

        // 🔹 Gọi API tìm kiếm hóa đơn theo Mã BN, CCCD, Mã Phiếu (PTN, PCD, TT)
        public async Task<JArray> TimKiemHoaDonAsync(string tuKhoa)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tuKhoa))
                {
                    Console.WriteLine("⚠️ Từ khóa tìm kiếm trống.");
                    return null;
                }

                // Gọi API TimKiem với query string
                var response = await _client.GetAsync($"Hoadons/TimKiem?keyword={tuKhoa}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Lỗi API TimKiem: {response.StatusCode}");
                    return null;
                }

                // Đọc dữ liệu trả về
                var jsonString = await response.Content.ReadAsStringAsync();

                // Parse mảng JSON kết quả
                var dataArray = JArray.Parse(jsonString);

                Console.WriteLine($"🔎 Đã tìm thấy {dataArray.Count} kết quả với từ khóa '{tuKhoa}'");
                return dataArray;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API TimKiem: {ex.Message}");
                return null;
            }
        }

    }
}
