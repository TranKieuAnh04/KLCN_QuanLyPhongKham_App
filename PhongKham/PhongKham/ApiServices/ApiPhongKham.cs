using PhongKham.Models;
using PhongKhamAPI.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PhongKham.ApiServices
{
    internal class ApiPhongKham: ApiBase
    {
        // 🔹 Lấy tất cả phòng khám
        public async Task<List<PhongKhamDto>> LayTatCaPhongKhamAsync()
        {
            try
            {
                var response = await _client.GetAsync("Phongkhams");

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API LẤY PHÒNG KHÁM ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return new List<PhongKhamDto>();

                // Deserialize JSON thành danh sách DTO
                var phongkhams = JsonSerializer.Deserialize<List<PhongKhamDto>>(
                    responseBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return phongkhams ?? new List<PhongKhamDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayTatCaPhongKhamAsync: {ex.Message}");
                return new List<PhongKhamDto>();
            }
        }
        // 🔹 Lấy STT tiếp nhận mới theo phòng
        //public async Task<int> LaySTTTheoPhongAsync(string maPhong)
        //{
        //    try
        //    {
        //        var response = await _client.GetAsync($"ChitietLichkhams/stt-theo-phong/{maPhong}");
        //        if (!response.IsSuccessStatusCode) return 1; // mặc định STT = 1

        //        string json = await response.Content.ReadAsStringAsync();

        //        using (var doc = JsonDocument.Parse(json))
        //        {
        //            int stt = doc.RootElement.GetProperty("stt").GetInt32();
        //            return stt;
        //        }
        //    }
        //    catch
        //    {
        //        return 1; // fallback
        //    }
        //}
        public async Task<int> LaySTTTheoPhongAsync(string maPhong)
        {
            try
            {
                var response = await _client.GetAsync($"ChitietLichkhams/stt-theo-phong/{maPhong}");

                string json = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API LẤY STT THEO PHÒNG ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Response:\n{json}");

                if (!response.IsSuccessStatusCode)
                    return 1; // nếu lỗi thì trả về mặc định

                var data = JsonSerializer.Deserialize<STTPhongResponse>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return data?.Stt ?? 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LaySTTTheoPhongAsync: {ex.Message}");
                return 1;
            }
        }


        // 🔹 Lấy tất cả đơn vị
        public async Task<List<DonViDto>> LayTatCaDonViAsync()
        {
            try
            {
                var response = await _client.GetAsync("Donvis");  // Gọi đến endpoint api/Donvis

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API LẤY ĐƠN VỊ ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return new List<DonViDto>();

                var donvis = JsonSerializer.Deserialize<List<DonViDto>>(
                    responseBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return donvis ?? new List<DonViDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayTatCaDonViAsync: {ex.Message}");
                return new List<DonViDto>();
            }
        }
        // 🔹 Lấy danh sách phòng theo mã đơn vị
        public async Task<List<PhongTheoDonViDto>> LayPhongTheoDonViAsync(string maDonVi)
        {
            try
            {
                var response = await _client.GetAsync($"Phongkhams/theo-donvi/{maDonVi}");

                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API LẤY PHÒNG THEO ĐƠN VỊ ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (!response.IsSuccessStatusCode)
                    return new List<PhongTheoDonViDto>();

                var dsPhong = JsonSerializer.Deserialize<List<PhongTheoDonViDto>>(
                    responseBody,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return dsPhong ?? new List<PhongTheoDonViDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayPhongTheoDonViAsync: {ex.Message}");
                return new List<PhongTheoDonViDto>();
            }
        }

    }
}

