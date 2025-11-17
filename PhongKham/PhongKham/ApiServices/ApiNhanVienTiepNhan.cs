using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

using System.Text.Json;
using System.Threading.Tasks;
//using Newtonsoft.Json;
using PhongKham.Models;


namespace PhongKham.ApiServices
{
    public class ApiNhanVienTiepNhan : ApiBase
    {
        // 🔹 Lấy thông tin chi tiết nhân viên theo mã
        public async Task<NhanVienChiTietDto> LayNhanVienTheoMaAsync(string maNV)
        {
            try
            {
                var response = await _client.GetAsync($"Nhanviens/ThongTinChiTiet/{maNV}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<NhanVienChiTietDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayNhanVienTheoMaAsync: {ex.Message}");
                return null;
            }
        }

        // 🔹 Lấy danh sách phiếu hẹn
        public async Task<List<PhieuHenDto>> LayDanhSachPhieuHenAsync()
        {
            try
            {
                var response = await _client.GetAsync("PhieuHen");

                if (!response.IsSuccessStatusCode)
                    return new List<PhieuHenDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<PhieuHenDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<PhieuHenDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhSachPhieuHenAsync: {ex.Message}");
                return new List<PhieuHenDto>();
            }
        }

        // 🔹 Tìm kiếm phiếu hẹn theo từ khóa (tên, sđt hoặc cccd)
        public async Task<List<PhieuHenDto>> TimKiemPhieuHenAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return new List<PhieuHenDto>();

                var response = await _client.GetAsync($"PhieuHen/timkiem?keyword={Uri.EscapeDataString(keyword)}");

                if (!response.IsSuccessStatusCode)
                    return new List<PhieuHenDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<PhieuHenDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<PhieuHenDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemPhieuHenAsync: {ex.Message}");
                return new List<PhieuHenDto>();
            }
        }

        // 🔹 Cập nhật thông tin nhân viên
        public async Task<bool> CapNhatThongTinNhanVienAsync(NhanVienChiTietDto dto)
        {
            try
            {
                string json = JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true });
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                // ✨ Sửa đường dẫn đúng với controller
                var response = await _client.PutAsync("Nhanviens/capnhat", content);

                string responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine("=== API CẬP NHẬT ===");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine($"Request body:\n{json}");
                Console.WriteLine($"Response body:\n{responseBody}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] CapNhatThongTinNhanVienAsync: {ex.Message}");
                return false;
            }
        }

        // 🔹 Cập nhật trạng thái phiếu hẹn của bệnh nhân (Đã tiếp nhận)
        public async Task<bool> CapNhatTrangThaiPhieuHenTheoMaBNAsync(string maBN, string trangThai = "Đã tiếp nhận")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maBN))
                {
                    Console.WriteLine("[API ERROR] Thiếu mã bệnh nhân!");
                    return false;
                }

                var body = new { TrangThai = trangThai };
                string json = JsonSerializer.Serialize(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = $"PhieuHen/CapNhatTrangThaiTheoMaBN/{maBN}";
                var response = await _client.PutAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== API CẬP NHẬT TRẠNG THÁI PHIẾU HẸN ===");
                Console.WriteLine($"URL: {_client.BaseAddress}{url}");
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Body gửi đi: {json}");
                Console.WriteLine($"Response body:\n{responseBody}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Cập nhật thành công!");
                    return true;
                }
                else
                {
                    Console.WriteLine($"❌ Cập nhật thất bại! StatusCode = {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] CapNhatTrangThaiPhieuHenTheoMaBNAsync: {ex.Message}");
                return false;
            }
        }


        public async Task<List<PhieuHenChiTietDto>> LayTatCaPhieuHenAsync()
        {
            try
            {
                var response = await _client.GetAsync("PhieuHen/tatca");
                string responseBody = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine("=== API LẤY TẤT CẢ PHIẾU HẸN ===");
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine(responseBody);

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var danhSach = JsonSerializer.Deserialize<List<PhieuHenChiTietDto>>(responseBody, options);
                    return danhSach ?? new List<PhieuHenChiTietDto>();
                }
                else
                {
                    return new List<PhieuHenChiTietDto>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API ERROR] LayTatCaPhieuHenAsync: {ex.Message}");
                return new List<PhieuHenChiTietDto>();
            }
        }
        public async Task<PhieuHenDto> LayPhieuHenTheoMaAsync(string maDK)
        {
            try
            {
                if (string.IsNullOrEmpty(maDK))
                    return null;

                var response = await _client.GetAsync($"PhieuHen/{maDK}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ API lỗi: {response.StatusCode}");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();
                Console.WriteLine("=== API LẤY PHIẾU HẸN THEO MÃ ===");
                Console.WriteLine($"URL: {_client.BaseAddress}PhieuHen/{maDK}");
                Console.WriteLine($"Response:\n{json}");

                return JsonSerializer.Deserialize<PhieuHenDto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayPhieuHenTheoMaAsync: {ex.Message}");
                return null;
            }
        }

        // 🔹 Lấy danh sách bác sĩ theo mã phòng
        public async Task<List<BacSiTheoPhongDto>> LayBacSiTheoPhongAsync(string maPhong)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maPhong))
                    return new List<BacSiTheoPhongDto>();

                var response = await _client.GetAsync($"PhieuHen/BacSiTheoPhong/{maPhong}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ API lỗi khi lấy bác sĩ theo phòng {maPhong}: {response.StatusCode}");
                    return new List<BacSiTheoPhongDto>();
                }

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<BacSiTheoPhongDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<BacSiTheoPhongDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayBacSiTheoPhongAsync: {ex.Message}");
                return new List<BacSiTheoPhongDto>();
            }
        }
        public async Task<List<NhanVienDto>> LayNhanVienTheoDonViAsync(string maDonVi)
        {
            try
            {
                var response = await _client.GetAsync($"Nhanviens/TheoDonVi/{maDonVi}");

                if (!response.IsSuccessStatusCode)
                    return new List<NhanVienDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<NhanVienDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayNhanVienTheoDonViAsync: {ex.Message}");
                return new List<NhanVienDto>();
            }
        }
        //public async Task<List<LichLamViecDto>> LayLichLamViecTheoNhanVienAsync(string maNhanVien)
        //{
        //    try
        //    {
        //        var response = await _client.GetAsync($"NhanVien/LichLamViec/{maNhanVien}");
        //        if (!response.IsSuccessStatusCode)
        //            return new List<LichLamViecDto>();

        //        string json = await response.Content.ReadAsStringAsync();
        //        return JsonSerializer.Deserialize<List<LichLamViecDto>>(json,
        //            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"[API ERROR] LayLichLamViecTheoNhanVienAsync: {ex.Message}");
        //        return new List<LichLamViecDto>();
        //    }
        //}
        public async Task<List<LichLamViecDto>> LayLichLamViecTheoNhanVienAsync(string maNhanVien)
        {
            try
            {
                // Sửa URL cho đúng với route API
                var response = await _client.GetAsync($"Nhanviens/lichlamviec/{maNhanVien}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] StatusCode: {response.StatusCode}");
                    return new List<LichLamViecDto>();
                }

                string json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[DEBUG] JSON trả về cho NV {maNhanVien}: {json}");

                return JsonSerializer.Deserialize<List<LichLamViecDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayLichLamViecTheoNhanVienAsync: {ex.Message}");
                return new List<LichLamViecDto>();
            }
        }

        public async Task<string> TaoMaBacSiMoiAsync()
        {
            try
            {
                var response = await _client.GetAsync("Nhanviens/TaoMaMoi");

                if (!response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    throw new Exception($"StatusCode={response.StatusCode}, Content={content}");
                }

                string json = await response.Content.ReadAsStringAsync();

                using (var doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("maNhanVienMoi", out var maBS)) // chữ thường
                    {
                        return maBS.GetString() ?? string.Empty;
                    }
                    else
                    {
                        throw new Exception($"Không tìm thấy property 'maNhanVienMoi' trong JSON trả về.\nJSON: {json}");
                    }
                }


                throw new Exception("Không tìm thấy property 'MaBacSiMoi' trong JSON trả về.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi gọi API TaoMaNhanVienMoi: {ex.Message}", ex);
            }
        }

        public async Task<QuyenDto> LayQuyenMacDinhAsync()
        {
            try
            {
                var response = await _client.GetAsync("Nhanviens/MacDinh"); // đúng đường dẫn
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

        public async Task<string> ThemNhanVienMoiAsync(ThemNhanVienDto dto)
        {
            try
            {
                // Chuyển dto thành JSON
                string json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Gọi API POST api/Bacsis/ThemMoi
                var response = await _client.PostAsync("Nhanviens/ThemNhanVienMoi", content);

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



        public async Task<List<NhanVienDto>> TimKiemNhanVienTheoDonViAsync(string maDonVi, string maNV = "", string tenNV = "", string sdt = "", string email = "")
        {
            try
            {
                var query = new List<string>();

                if (!string.IsNullOrEmpty(maDonVi)) query.Add($"maDonVi={Uri.EscapeDataString(maDonVi)}");
                if (!string.IsNullOrEmpty(maNV)) query.Add($"maNV={Uri.EscapeDataString(maNV)}");
                if (!string.IsNullOrEmpty(tenNV)) query.Add($"tenNV={Uri.EscapeDataString(tenNV)}");
                if (!string.IsNullOrEmpty(sdt)) query.Add($"sdt={Uri.EscapeDataString(sdt)}");
                if (!string.IsNullOrEmpty(email)) query.Add($"email={Uri.EscapeDataString(email)}");

                string url = "Nhanviens/TimKiem";
                if (query.Count > 0)
                    url += "?" + string.Join("&", query);

                var response = await _client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return new List<NhanVienDto>();

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<NhanVienDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<NhanVienDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemBacSiTheoDonViAsync: {ex.Message}");
                return new List<NhanVienDto>();
            }
        }
        public async Task<List<DonViDto>> LayTatCaDonViNhanVien()
        {
            try
            {
                var response = await _client.GetAsync("NhanViens/TatCa/DonVi/NhanVien");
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


        public async Task<List<NhanVienDto>> LayNhanVienAsync()
        {
            try
            {
                var response = await _client.GetAsync("Nhanviens/TatCa");

                if (!response.IsSuccessStatusCode)
                    return new List<NhanVienDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<NhanVienDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<NhanVienDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayNhanVienAsync: {ex.Message}");
                return new List<NhanVienDto>();
            }
        }
        // 🔹 Tìm kiếm nhân viên theo từ khóa
        public async Task<List<NhanVienDto>> TimKiemNhanVienAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"Nhanviens/TimKiem_NV?keyword={keyword}");

                if (!response.IsSuccessStatusCode)
                    return new List<NhanVienDto>();

                string json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<List<NhanVienDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimKiemNhanVienAsync: {ex.Message}");
                return new List<NhanVienDto>();
            }
        }

        public async Task<List<NhanVienDto>> LayNhanVienTheoNgayVaDonViAsync(DateTime? ngay, string tenDonVi)
        {
            try
            {
                var url = $"Nhanviens/TheoNgayVaDonVi?";
                if (ngay.HasValue) url += $"ngay={ngay.Value:yyyy-MM-dd}&";
                if (!string.IsNullOrEmpty(tenDonVi)) url += $"tenDonVi={Uri.EscapeDataString(tenDonVi)}";

                var response = await _client.GetAsync(url.TrimEnd('&'));
                if (!response.IsSuccessStatusCode) return new List<NhanVienDto>();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<NhanVienDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<NhanVienDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayNhanVienTheoNgayVaDonViAsync: {ex.Message}");
                return new List<NhanVienDto>();
            }
        }

    }
}
