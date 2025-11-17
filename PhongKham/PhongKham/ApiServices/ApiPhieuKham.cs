using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PhongKham.Models;
namespace PhongKham.ApiServices
{
    public class ApiPhieuKham : ApiBase
    {
        // 🔹 Lấy danh sách phiếu khám theo mã bệnh nhân
        public async Task<List<PhieuKhamDto>> LayPhieuKhamTheoBNAsync(string maBN)
        {
            try
            {
                if (string.IsNullOrEmpty(maBN))
                    return new List<PhieuKhamDto>();

                var response = await _client.GetAsync($"Phieukhambenhs/theo-bn/{maBN}");

                if (!response.IsSuccessStatusCode)
                    return new List<PhieuKhamDto>();

                string json = await response.Content.ReadAsStringAsync();

                // Deserialize JSON thành danh sách DTO
                return JsonSerializer.Deserialize<List<PhieuKhamDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<PhieuKhamDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayPhieuKhamTheoBNAsync: {ex.Message}");
                return new List<PhieuKhamDto>();
            }
        }
        public async Task<ChitietLichkhamDto> ThemChitietLichkhamAsync(ChitietLichkhamDto chitiet)
        {
            try
            {
                if (chitiet == null)
                    return null;

                string jsonData = JsonSerializer.Serialize(chitiet);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync("ChitietLichkhams/them", content);

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ChitietLichkhamDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] ThemChitietLichkhamAsync: {ex.Message}");
                return null;
            }
        }


        public async Task<List<ChuaKhamDto>> LayDanhSachChuaKhamTheoBacSiAsync(string mabs)
        {
            try
            {
                var response = await _client.GetAsync($"Phieukhambenhs/ChuaKhamTheoBacSi?mabs={mabs}");

                if (!response.IsSuccessStatusCode)
                    return new List<ChuaKhamDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<ChuaKhamDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<ChuaKhamDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhSachChuaKhamTheoBacSiAsync: {ex.Message}");
                return new List<ChuaKhamDto>();
            }
        }

        public async Task<List<ChuaKhamDto>> TimKiemTheoBacSiAsync(string mabs, string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"Phieukhambenhs/TimKiemTheoBacSi?mabs={mabs}&keyword={keyword}");

                if (!response.IsSuccessStatusCode)
                    return new List<ChuaKhamDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<ChuaKhamDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<ChuaKhamDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemTheoBacSiAsync: {ex.Message}");
                return new List<ChuaKhamDto>();
            }
        }

        public async Task<string> TaoMaPKMoiAsync()
        {
            try
            {
                var response = await _client.GetAsync("Phieukhambenhs/TaoMaMoi");

                if (!response.IsSuccessStatusCode)
                    return string.Empty;

                string newID = await response.Content.ReadAsStringAsync();
                return newID.Replace("\"", ""); // loại bỏ dấu "
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TaoMaPKMoiAsync: {ex.Message}");
                return string.Empty;
            }
        }

        //public async Task<List<PhieuKhamDto>> GetThongTinKhamByMaBNAsync(string maBN)
        //{
        //    try
        //    {
        //        HttpResponseMessage response = await _client.GetAsync($"Phieukhambenhs/GetThongTinKhamByMaBN/{maBN}");
        //        response.EnsureSuccessStatusCode();

        //        string json = await response.Content.ReadAsStringAsync();

        //        var options = new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        };

        //        var result = System.Text.Json.JsonSerializer.Deserialize<List<PhieuKhamDto>>(json, options);
        //        return result ?? new List<PhieuKhamDto>();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ Lỗi khi gọi API GetThongTinKhamByMaBN: {ex.Message}");
        //        return new List<PhieuKhamDto>();
        //    }
        //}
        public async Task<List<PhieuKhamDto>> GetThongTinKhamByMaBNAsync(string maBN)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"Phieukhambenhs/GetThongTinKhamByMaBN/{maBN}");
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                // 👉 In ra JSON gốc nhận được từ API
                Console.WriteLine("=== JSON KẾT QUẢ NHẬN ĐƯỢC ===");
                Console.WriteLine(json);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = System.Text.Json.JsonSerializer.Deserialize<List<PhieuKhamDto>>(json, options);
                return result ?? new List<PhieuKhamDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API GetThongTinKhamByMaBN: {ex.Message}");
                return new List<PhieuKhamDto>();
            }
        }


        public async Task<string> LuuPhieuKhamAsync(PHIEUKHAMBENH phieu)
        {
            try
            {
                var json = JsonSerializer.Serialize(phieu);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync("Phieukhambenhs/LuuPhieu", content);

                if (!response.IsSuccessStatusCode)
                {
                    string err = await response.Content.ReadAsStringAsync();
                    return $"❌ Lưu thất bại: {err}";
                }

                string result = await response.Content.ReadAsStringAsync();
                return $"✅ {result}";
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi khi gọi API: {ex.Message}";
            }
        }

        public async Task<string> KiemTraPhieuChuaHoanTatAsync(string maBN)

        {
            try
            {
                // 🔹 Không cần ghi _baseUrl vì _client.BaseAddress đã có sẵn 
                string url = $"Phieukhambenhs/KiemTraPhieuChuaHoanTat/{maBN}";
                var response = await _client.GetAsync(url);

                // ❗ Nếu không thành công → log + return null
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"⚠️ API trả về mã lỗi {response.StatusCode} khi kiểm tra phiếu chưa hoàn tất.");
                    return null;
                }

                // 🧩 Đọc chuỗi JSON trả về
                string json = await response.Content.ReadAsStringAsync();

                // 🧠 Nếu rỗng hoặc null → không có phiếu
                if (string.IsNullOrWhiteSpace(json) || json == "null")
                    return null;

                // 🧠 Giải mã JSON ví dụ: { "mapk": "PK001" }
                var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // 🔹 Lấy giá trị "mapk"
                if (data != null && data.TryGetValue("mapk", out var mapkValue))
                {
                    return mapkValue?.ToString();
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi kiểm tra phiếu chưa hoàn tất: {ex.Message}");
                return null;
            }
        }
    }
}
