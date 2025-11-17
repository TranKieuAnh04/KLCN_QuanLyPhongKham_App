using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhongKham.ApiServices
{
    public class ApiChiTietLichKham : ApiBase
    {
        // ✅ KHÔNG cần khai báo HttpClient mới
        // private readonly HttpClient _httpClient;  ❌ XÓA DÒNG NÀY

        public async Task<string> CreateChiTietLichKhamAsync(ChitietLichkhamDto dto)
        {
            try
            {
                var json = JsonSerializer.Serialize(dto);
                var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");

                // In nội dung gửi lên
                System.Diagnostics.Debug.WriteLine("=== API GỬI LÊN ===");
                System.Diagnostics.Debug.WriteLine(json);

                var response = await _client.PostAsync("ChitietLichkhams", jsonContent);

                string responseBody = await response.Content.ReadAsStringAsync();

                // In kết quả trả về
                System.Diagnostics.Debug.WriteLine("=== API TRẢ VỀ ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    return responseBody;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] {ex.Message}");
                return null;
            }
        }
        public async Task<List<ChitietLichkhamDto>> LayTatCaChitietLichkhamAsync()
        {
            try
            {
                var response = await _client.GetAsync("ChitietLichkhams/tat-ca");
                string responseBody = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("=== API LẤY TẤT CẢ PHIẾU KHÁM ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    // Deserialize JSON thành danh sách DTO
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var danhSach = JsonSerializer.Deserialize<List<ChitietLichkhamDto>>(responseBody, options);
                    return danhSach;
                }
                else
                {
                    return new List<ChitietLichkhamDto>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] LayTatCaChitietLichkhamAsync: {ex.Message}");
                return new List<ChitietLichkhamDto>();
            }
        }
        public async Task<string> CapNhatChiTietLichKhamAsync(string maptn, ChitietLichkhamDto dto)
        {
            try
            {
                var json = JsonSerializer.Serialize(dto);
                var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");

                // In nội dung gửi lên
                System.Diagnostics.Debug.WriteLine("=== API CẬP NHẬT GỬI LÊN ===");
                System.Diagnostics.Debug.WriteLine(json);

                // ✅ ĐÚNG ĐƯỜNG DẪN
                var response = await _client.PutAsync($"ChitietLichkhams/cap-nhat/{maptn}", jsonContent);

                string responseBody = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("=== API CẬP NHẬT TRẢ VỀ ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    return responseBody;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] CapNhatChiTietLichKhamAsync: {ex.Message}");
                return null;
            }
        }


        public async Task<List<ChitietLichkhamDto>> TimKiemChiTietLichKhamAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return new List<ChitietLichkhamDto>();

                var response = await _client.GetAsync($"ChitietLichkhams/timkiem?keyword={keyword}");
                string responseBody = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("=== API TÌM KIẾM PHIẾU TIẾP NHẬN ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var danhSach = JsonSerializer.Deserialize<List<ChitietLichkhamDto>>(responseBody, options);
                    return danhSach ?? new List<ChitietLichkhamDto>();
                }
                else
                {
                    return new List<ChitietLichkhamDto>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] TimKiemChiTietLichKhamAsync: {ex.Message}");
                return new List<ChitietLichkhamDto>();
            }
        }

        public async Task<List<ChitietLichkhamDto>> LayPhieuTiepNhanChuaThanhToanAsync()
        {
            try
            {
                var response = await _client.GetAsync("ChitietLichkhams/ChuaThanhToan");
                string responseBody = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("=== API LẤY PHIẾU TIẾP NHẬN CHƯA THANH TOÁN ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var danhSach = JsonSerializer.Deserialize<List<ChitietLichkhamDto>>(responseBody, options);
                    return danhSach ?? new List<ChitietLichkhamDto>();
                }
                else
                {
                    return new List<ChitietLichkhamDto>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] LayPhieuTiepNhanChuaThanhToanAsync: {ex.Message}");
                return new List<ChitietLichkhamDto>();
            }
        }

        public async Task<ChitietLichkhamDto> LayChiTietPhieuTiepNhanTheoMaAsync(string maptn)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maptn))
                    throw new ArgumentException("Mã phiếu tiếp nhận không được để trống.");

                var response = await _client.GetAsync($"ChitietLichkhams/ChiTietPhieuTiepNhan/{maptn}");
                string responseBody = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("=== API LẤY CHI TIẾT PHIẾU TIẾP NHẬN ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var chiTiet = JsonSerializer.Deserialize<ChitietLichkhamDto>(responseBody, options);
                    return chiTiet;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] LayChiTietPhieuTiepNhanTheoMaAsync: {ex.Message}");
                return null;
            }
        }

        


    }



}
