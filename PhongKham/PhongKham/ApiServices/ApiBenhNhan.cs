using PhongKham.Models; // FE DTO
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PhongKham.ApiServices
{
    public class ApiBenhNhan : ApiBase
    {
        // 🔹 Lấy thông tin chi tiết bệnh nhân theo mã
        public async Task<BenhNhanDto> LayBenhNhanTheoMaAsync(string maBN)
        {
            try
            {
                var response = await _client.GetAsync($"Benhnhans/maBN/{maBN}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<BenhNhanDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBenhNhanTheoMaAsync: {ex.Message}");
                return null;
            }
        }

        // 🔹 Thêm bệnh nhân mới
        public async Task<(bool Success, string ErrorMessage)> ThemBenhNhanAsync(BenhNhanDto dto)
        {
            try
            {
                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("Benhnhans/themmoi", content);

                var body = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return (false, $"HTTP lỗi: {response.StatusCode}");

                using (var doc = JsonDocument.Parse(body))
                {
                    bool success = doc.RootElement.GetProperty("success").GetBoolean();
                    string message = doc.RootElement.GetProperty("message").GetString() ?? "Không rõ lỗi";

                    return (success, message);
                }


               
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi khi gọi API: {ex.Message}");
            }
        }


        // 🔹 Cập nhật thông tin bệnh nhân
        // PhongKham/ApiServices/ApiBenhNhan.cs
        public async Task<(bool Success, string ErrorMessage)> CapNhatBenhNhanAsync(BenhNhanDto dto)
        {
            try
            {
                string json = JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // GỌI ĐÚNG endpoint theo controller: PUT api/Benhnhans/capnhat
                var response = await _client.PutAsync("Benhnhans/capnhat", content);

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API CẬP NHẬT BỆNH NHÂN ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Request body:\n{json}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (response.IsSuccessStatusCode)
                    return (true, null);
                else
                    return (false, $"StatusCode: {response.StatusCode}\nResponse: {responseBody}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }


        // 🔹 Tạo mã bệnh nhân mới tự động (gọi API: GET api/Benhnhans/taoma)
        public async Task<string> TaoMaBenhNhanMoiAsync()
        {
            try
            {
                var response = await _client.GetAsync("Benhnhans/taoma");

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API TẠO MÃ BỆNH NHÂN MỚI ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return null;

                // Parse JSON { "maMoi": "BN004" }
                var doc = JsonDocument.Parse(responseBody);
                string maMoi = doc.RootElement.GetProperty("maMoi").GetString();
                doc.Dispose(); // Giải phóng tài nguyên thủ công


                return maMoi;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TaoMaBenhNhanMoiAsync: {ex.Message}");
                return null;
            }
        }
        // 🔍 Tìm kiếm bệnh nhân theo CCCD, BHYT, SĐT hoặc Email
        public async Task<List<BenhNhanDto>> TimKiemBenhNhanTheoTuKhoaAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return new List<BenhNhanDto>();

                // Gọi API: GET api/Benhnhans/timkiem?keyword=...
                var response = await _client.GetAsync($"Benhnhans/timkiem?keyword={keyword}");

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API TÌM KIẾM BỆNH NHÂN ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Keyword: {keyword}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return new List<BenhNhanDto>();

                // ✅ Deserialize JSON trả về thành danh sách BenhNhanDto
                var danhSach = JsonSerializer.Deserialize<List<BenhNhanDto>>(
                    responseBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return danhSach ?? new List<BenhNhanDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemBenhNhanTheoTuKhoaAsync: {ex.Message}");
                return new List<BenhNhanDto>();
            }
        }

        //public async Task<BenhNhanDto> TimKiemBenhNhanAsync(string keyword)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(keyword))
        //            return null;

        //        // Gọi API: GET api/Benhnhans/timkiem?keyword=...
        //        var response = await _client.GetAsync($"Benhnhans/timkiem?keyword={keyword}");

        //        string responseBody = await response.Content.ReadAsStringAsync();

        //        Console.WriteLine("=== API TÌM KIẾM BỆNH NHÂN ===");
        //        Console.WriteLine($"Status: {response.StatusCode}");
        //        Console.WriteLine($"Keyword: {keyword}");
        //        Console.WriteLine($"Response body:\n{responseBody}");

        //        if (!response.IsSuccessStatusCode)
        //            return null;

        //        // Deserialize JSON trả về thành BenhNhanDto
        //        var benhNhan = JsonSerializer.Deserialize<BenhNhanDto>(
        //            responseBody,
        //            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        //        );

        //        return benhNhan;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"[API ERROR] TimKiemBenhNhanAsync: {ex.Message}");
        //        return null;
        //    }
        //}

        // 🔹 Lấy toàn bộ danh sách bệnh nhân (GET api/Benhnhans/all)
        public async Task<List<BenhNhanDto>> LayTatCaBenhNhanAsync()
        {
            try
            {
                var response = await _client.GetAsync("Benhnhans/all");

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API LẤY TẤT CẢ BỆNH NHÂN ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return null;

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var danhSachBenhNhan = JsonSerializer.Deserialize<List<BenhNhanDto>>(responseBody, options);

                return danhSachBenhNhan;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayTatCaBenhNhanAsync: {ex.Message}");
                return null;
            }
        }
        // 🔹 Lấy thông tin chi tiết bệnh nhân theo mã (api/Benhnhans/thongtin/{maBN})
        public async Task<BenhNhanDto> LayThongTinBenhNhanAsync(string maBN)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maBN))
                    return null;

                // Gọi API
                var response = await _client.GetAsync($"Benhnhans/thongtin/{maBN}");

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API LẤY THÔNG TIN BỆNH NHÂN ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Mã bệnh nhân: {maBN}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return null;

                // Deserialize JSON thành BenhNhanDto
                var benhNhan = JsonSerializer.Deserialize<BenhNhanDto>(
                    responseBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return benhNhan;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayThongTinBenhNhanAsync: {ex.Message}");
                return null;
            }
        }
        public async Task<List<BenhNhan_MAPTNDto>> LocBenhNhanTheoNgayVaTrangThaiAsync(DateTime ngay, string trangThai)
        {
            try
            {
                var url = $"Benhnhans/LocTheoNgayVaTrangThai?ngay={ngay:yyyy-MM-dd}&trangThai={trangThai}";
                var response = await _client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BenhNhan_MAPTNDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<BenhNhanDto>> LayDanhSachTimKiem_QLAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"Benhnhans/TimKiem_QL?keyword={keyword}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BenhNhanDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return null;
            }
        }
    }
}
