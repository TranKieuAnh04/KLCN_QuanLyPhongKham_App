using PhongKham.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PhongKham.Models;
using System.Net.Http;
namespace PhongKham.ApiServices
{
    public class ApiBacSi : ApiBase
    {
        public async Task<BacSiChiTietDto> LayBacSiTheoMaAsync(string maBS)
        {
            try
            {
                // Gọi đến API: GET api/Bacsis/ThongTinChiTiet/{maBS}
                var response = await _client.GetAsync($"Bacsis/ThongTinChiTiet/{maBS}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                // Giải mã JSON trả về thành DTO
                return JsonSerializer.Deserialize<BacSiChiTietDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBacSiTheoMaAsync: {ex.Message}");
                return null;
            }
        }

        // ✅ Lấy danh sách bác sĩ theo MaDonVi
        public async Task<List<BacSiDto>> LayBacSiTheoDonViAsync(string maDonVi)
        {
            try
            {
                var response = await _client.GetAsync($"Bacsis/TheoDonVi/{maDonVi}");

                if (!response.IsSuccessStatusCode)
                    return new List<BacSiDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BacSiDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBacSiTheoDonViAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }
        public async Task<List<LichLamViecDto>> LayLichLamViecTheoBacSiAsync(string maBS)
        {
            try
            {
                // Gọi API GET api/Bacsis/lichlamviec/{maBS}
                var response = await _client.GetAsync($"Bacsis/lichlamviec/{maBS}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] LayLichLamViecTheoBacSiAsync: StatusCode={response.StatusCode}");
                    return new List<LichLamViecDto>();
                }

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<LichLamViecDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<LichLamViecDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayLichLamViecTheoBacSiAsync: {ex.Message}");
                return new List<LichLamViecDto>();
            }
        }
        public async Task<string> AutoPhanCaTheoThangAsync(int nam, int thang, string maNguoiPhanCa)
        {
            try
            {
                string url = $"PhanCa/auto-advanced-month?nam={nam}&thang={thang}&maNguoiPhanCa={maNguoiPhanCa}";
                var response = await _client.PostAsync(url, null); // POST không có body

                string result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return $"✅ Thành công: {result}";
                else
                    return $"❌ Lỗi ({response.StatusCode}): {result}";
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi gọi API: {ex.Message}";
            }
        }

        public async Task<string> TaoMaBacSiMoiAsync()
        {
            try
            {
                var response = await _client.GetAsync("Bacsis/TaoMaMoi");

                if (!response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    throw new Exception($"StatusCode={response.StatusCode}, Content={content}");
                }

                string json = await response.Content.ReadAsStringAsync();

                using (var doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("maBacSiMoi", out var maBS)) // chữ thường
                    {
                        return maBS.GetString() ?? string.Empty;
                    }
                    else
                    {
                        throw new Exception($"Không tìm thấy property 'maBacSiMoi' trong JSON trả về.\nJSON: {json}");
                    }
                }


                throw new Exception("Không tìm thấy property 'MaBacSiMoi' trong JSON trả về.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi gọi API TaoMaBacSiMoi: {ex.Message}", ex);
            }
        }


        public async Task<string> ThemBacSiMoiAsync(ThemBacSiDto dto)
        {
            try
            {
                // Chuyển dto thành JSON
                string json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Gọi API POST api/Bacsis/ThemMoi
                var response = await _client.PostAsync("Bacsis/ThemMoi", content);

                string result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return $"✅ Thêm bác sĩ thành công: {result}";
                else
                    return $"❌ Lỗi ({response.StatusCode}): {result}";
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi khi gọi API: {ex.Message}";
            }
        }
        public async Task<QuyenDto> LayQuyenMacDinhAsync()
        {
            try
            {
                var response = await _client.GetAsync("Bacsis/MacDinh"); // đúng đường dẫn
                if (!response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    throw new Exception($"StatusCode={response.StatusCode}, Content={content}");
                }

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<QuyenDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi gọi API LayQuyenMacDinh: {ex.Message}", ex);
            }
        }

        // ✅ Tìm kiếm bác sĩ theo Mã, Tên, SĐT, Email
        public async Task<List<BacSiDto>> TimKiemBacSiTheoDonViAsync(string maDonVi, string maBS = "", string tenBS = "", string sdt = "", string email = "")
        {
            try
            {
                var query = new List<string>();

                if (!string.IsNullOrEmpty(maDonVi)) query.Add($"maDonVi={Uri.EscapeDataString(maDonVi)}");
                if (!string.IsNullOrEmpty(maBS)) query.Add($"maBS={Uri.EscapeDataString(maBS)}");
                if (!string.IsNullOrEmpty(tenBS)) query.Add($"tenBS={Uri.EscapeDataString(tenBS)}");
                if (!string.IsNullOrEmpty(sdt)) query.Add($"sdt={Uri.EscapeDataString(sdt)}");
                if (!string.IsNullOrEmpty(email)) query.Add($"email={Uri.EscapeDataString(email)}");

                string url = "Bacsis/TimKiem";
                if (query.Count > 0)
                    url += "?" + string.Join("&", query);

                var response = await _client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return new List<BacSiDto>();

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<BacSiDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<BacSiDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemBacSiTheoDonViAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }


        // ✅ Lấy thống kê bác sĩ theo đơn vị (tổng, nam, nữ)
        public async Task<ThongKeBacSiDto> LayThongKeTheoDonViAsync(string maDonVi)
        {
            try
            {
                var response = await _client.GetAsync($"Bacsis/ThongKeTheoDonVi/{maDonVi}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] LayThongKeTheoDonViAsync: StatusCode={response.StatusCode}");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ThongKeBacSiDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayThongKeTheoDonViAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<ThongKePhieuKhamDto> LayThongKePhieuKhamAsync(
     string maDonVi,
     string ngay = null,
     int? thang = null,
     int? nam = null)
        {
            try
            {
                var query = new List<string>();
                if (!string.IsNullOrEmpty(maDonVi)) query.Add($"maDonVi={Uri.EscapeDataString(maDonVi)}");
                if (!string.IsNullOrEmpty(ngay)) query.Add($"ngay={Uri.EscapeDataString(ngay)}");
                if (thang.HasValue) query.Add($"thang={thang.Value}");
                if (nam.HasValue) query.Add($"nam={nam.Value}");

                string url = "Bacsis/ThongKePhieuKham";
                if (query.Count > 0)
                    url += "?" + string.Join("&", query);

                var response = await _client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] LayThongKePhieuKhamAsync: StatusCode={response.StatusCode}");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ThongKePhieuKhamDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayThongKePhieuKhamAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<ThongKeHoaDonDto> LayThongKeHoaDonAsync(string maDonVi)
        {
            try
            {
                if (string.IsNullOrEmpty(maDonVi))
                    throw new ArgumentException("Vui lòng nhập mã đơn vị!");

                // Xây dựng URL
                string url = $"Bacsis/ThongKeHoaDon?maDonVi={Uri.EscapeDataString(maDonVi)}";

                var response = await _client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[API ERROR] LayThongKeHoaDonAsync: StatusCode={response.StatusCode}, Content={errorContent}");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();

                // Giải mã JSON về DTO
                return JsonSerializer.Deserialize<ThongKeHoaDonDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayThongKeHoaDonAsync: {ex.Message}");
                return null;
            }
        }
        public async Task<string> CapNhatBacSiAsync(CapNhatBacSiDto dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                // Chuyển dto thành JSON
                string json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Gọi API PUT
                var response = await _client.PutAsync("Bacsis/capnhat", content);

                string result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return $"✅ Cập nhật bác sĩ thành công: {result}";
                else
                    return $"❌ Lỗi ({response.StatusCode}): {result}";
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi khi gọi API CapNhatBacSiAsync: {ex.Message}";
            }
        }


           public async Task<List<BacSiDto>> LayTatCaBacSiAsync()
        {
            try
            {
                var response = await _client.GetAsync("BacSis/TatCa");

                if (!response.IsSuccessStatusCode)
                    return new List<BacSiDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BacSiDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<BacSiDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayTatCaBacSiAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }
   
        public async Task<List<DonViDto>> LayTatCaDonViBacSi()
        {
            try
            {
                var response = await _client.GetAsync("BacSis/TatCa/DonVi/BacSi");
                // var response = await _client.GetAsync("BacSis/TatCa/DonVi");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var dsDonVi = JsonSerializer.Deserialize<List<DonViDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DonViDto>();

                return dsDonVi;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayTatCaDonViAsync: {ex.Message}");
                return new List<DonViDto>();
            }
        }

        public async Task<List<BacSiDto>> LayBacSiTheoDonVi_QLAsync(string tenDonVi)
        {
            try
            {
                var response = await _client.GetAsync($"BacSis/TheoDonVi?tenDonVi={Uri.EscapeDataString(tenDonVi)}");

                if (!response.IsSuccessStatusCode)
                    return new List<BacSiDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BacSiDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<BacSiDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBacSiTheoDonViAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }
        public async Task<List<BacSiDto>> LayBacSiTheoNgayAsync(DateTime ngay)
        {
            try
            {
                var response = await _client.GetAsync($"BacSis/TheoNgay?ngay={ngay:yyyy-MM-dd}");
                if (!response.IsSuccessStatusCode)
                    return new List<BacSiDto>();

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<BacSiDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<BacSiDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBacSiTheoNgayAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }
        public async Task<List<BacSiDto>> LayBacSiTheoNgayVaDonViAsync(DateTime? ngay, string tenDonVi)
        {
            try
            {
                var url = $"BacSis/TheoNgayVaDonVi?";
                if (ngay.HasValue) url += $"ngay={ngay.Value:yyyy-MM-dd}&";
                if (!string.IsNullOrEmpty(tenDonVi)) url += $"tenDonVi={Uri.EscapeDataString(tenDonVi)}";

                var response = await _client.GetAsync(url.TrimEnd('&'));
                if (!response.IsSuccessStatusCode) return new List<BacSiDto>();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<BacSiDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<BacSiDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBacSiTheoNgayVaDonViAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }
        public async Task<List<BacSiDto>> TimKiemBacSiAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"BacSis/TimKiem_QL?keyword={Uri.EscapeDataString(keyword)}");

                if (!response.IsSuccessStatusCode)
                    return new List<BacSiDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<BacSiDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<BacSiDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemBacSiAsync: {ex.Message}");
                return new List<BacSiDto>();
            }
        }
    }
}
