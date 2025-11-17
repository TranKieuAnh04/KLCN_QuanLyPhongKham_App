using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PhongKham.Models;
using static PhongKham.ChiTietDV;
namespace PhongKham.ApiServices
{
    public class ApiPhieuChiDinh : ApiBase
    {
        // Hàm gọi API lấy danh sách phiếu chỉ định chưa thanh toán
        public async Task<List<PhieuChiDinhChuaThanhToanDto>> GetPhieuChiDinhChuaThanhToanAsync()
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync("Phieuchidinhs/ChuaThanhToan");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<PhieuChiDinhChuaThanhToanDto>>(json);
                    return list ?? new List<PhieuChiDinhChuaThanhToanDto>();
                }
                else
                {
                    Console.WriteLine($"❌ Lỗi khi gọi API: {response.StatusCode}");
                    return new List<PhieuChiDinhChuaThanhToanDto>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi kết nối API: {ex.Message}");
                return new List<PhieuChiDinhChuaThanhToanDto>();
            }
        }
        // ----------------------------
        // Tìm kiếm phiếu chỉ định hoặc toa thuốc chưa thanh toán
        // ----------------------------
        public async Task<(string Loai, object Data)> TimKiemChuaThanhToanAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"Phieuchidinhs/TimKiemChuaThanhToan?keyword={keyword}");
                if (!response.IsSuccessStatusCode)
                    return (null, null);

                string json = await response.Content.ReadAsStringAsync();

                // ✅ Tạo model cho phản hồi từ API
                var result = JsonConvert.DeserializeObject<TimKiemResponse>(json);

                return (result?.Loai, result?.Data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi gọi API: {ex.Message}");
                return (null, null);
            }
        }
        // ----------------------------
        // Lấy chi tiết phiếu chỉ định theo mã MAPCD
        // ----------------------------
        //public async Task<object> GetChiTietPhieuChiDinhTheoMaAsync(string mapcd)
        //{
        //    try
        //    {
        //        HttpResponseMessage response = await _client.GetAsync($"Phieuchidinhs/ChiTietPhieuChiDinh/{mapcd}");

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            Console.WriteLine($"❌ Lỗi khi gọi API: {response.StatusCode}");
        //            return null;
        //        }

        //        string json = await response.Content.ReadAsStringAsync();

        //        // Dữ liệu trả về gồm 2 phần: PhieuChiDinh + ChiTietDichVu
        //        var result = JsonConvert.DeserializeObject<dynamic>(json);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"⚠️ Lỗi khi kết nối API: {ex.Message}");
        //        return null;
        //    }
        //}
        public async Task<ChiTietPhieuChiDinhResponse> GetChiTietPhieuChiDinhTheoMaAsync(string mapcd)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"Phieuchidinhs/ChiTietPhieuChiDinh/{mapcd}");
                if (!response.IsSuccessStatusCode) return null;

                string json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ChiTietPhieuChiDinhResponse>(json);
                return result;
            }
            catch
            {
                return null;
            }
        }


        //KANH
        public async Task<string> TaoMaCDMoiAsync()
        {
            try
            {
                // Gọi API tạo mã phiếu chỉ định mới
                var response = await _client.GetAsync("Phieuchidinhs/TaoMaMoi");

                if (!response.IsSuccessStatusCode)
                    return string.Empty; // trả về chuỗi rỗng nếu API lỗi

                string maCD = await response.Content.ReadAsStringAsync();

                // Loại bỏ dấu " nếu API trả về JSON string
                return maCD.Replace("\"", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TaoMaCDMoiAsync: {ex.Message}");
                return string.Empty;
            }
        }
        public async Task<List<DichVuDto>> LayDanhMucDichVuGiaMoiNhatAsync()
        {
            try
            {
                var response = await _client.GetAsync("Danhmucdichvus/GiaMoiNhat");

                if (!response.IsSuccessStatusCode)
                    return new List<DichVuDto>();

                string json = await response.Content.ReadAsStringAsync();

                return System.Text.Json.JsonSerializer.Deserialize<List<DichVuDto>>(json,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<DichVuDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhMucDichVuGiaMoiNhatAsync: {ex.Message}");
                return new List<DichVuDto>();
            }
        }

        public async Task<bool> CapNhatGiaDichVuAsync(DichVuDto model)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync("Danhmucdichvus/CapNhatGia", content);

            return response.IsSuccessStatusCode;
        }
        public async Task<DichVuDto> LayChiTietDichVuTheoMaAsync(string madv)
        {
            var response = await _client.GetAsync($"Danhmucdichvus/ChiTiet/{madv}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return System.Text.Json.JsonSerializer.Deserialize<DichVuDto>(json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        public async Task<List<DichVuDto>> LayDichVuTheoMaBNAsync(string maBN)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"PhieuChiDinhs/GetDichVuByMaBN/{maBN}");
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                //var ds = JsonSerializer.Deserialize<List<DichVuDto>>(json, options);
                var ds = System.Text.Json.JsonSerializer.Deserialize<List<DichVuDto>>(json, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Console.WriteLine($"✅ Đã nhận {ds?.Count ?? 0} dịch vụ của bệnh nhân {maBN}");
                return ds ?? new List<DichVuDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API GetDichVuByMaBN: {ex.Message}");
                return new List<DichVuDto>();
            }
        }
        public async Task<List<DichVuDto>> LayDichVuTheoMaBN_MaPKAsync(string maBN, string maPK)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"PhieuChiDinhs/GetDichVuByMaBN_MaPK/{maBN}/{maPK}");
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                //var ds = JsonSerializer.Deserialize<List<DichVuDto>>(json, options);
                var ds = System.Text.Json.JsonSerializer.Deserialize<List<DichVuDto>>(json, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Console.WriteLine($"✅ Đã nhận {ds?.Count ?? 0} dịch vụ của bệnh nhân {maBN}");
                return ds ?? new List<DichVuDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API GetDichVuByMaBN: {ex.Message}");
                return new List<DichVuDto>();
            }
        }

        public async Task<List<DichVuDto>> LayDichVuTheoMaBN_MaPK_NgayHTAsync(string maBN, string maPK)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"PhieuChiDinhs/GetDichVuByMaBN_MaPK_NgayHT/{maBN}/{maPK}");
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                //var ds = JsonSerializer.Deserialize<List<DichVuDto>>(json, options);
                var ds = System.Text.Json.JsonSerializer.Deserialize<List<DichVuDto>>(json, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Console.WriteLine($"✅ Đã nhận {ds?.Count ?? 0} dịch vụ của bệnh nhân {maBN}");
                return ds ?? new List<DichVuDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API GetDichVuByMaBN: {ex.Message}");
                return new List<DichVuDto>();
            }
        }

        public async Task<List<DichVuDto>> LayDanhMucDichVuAsync()
        {
            try
            {
                var response = await _client.GetAsync("Danhmucdichvus"); // hoặc api gốc

                if (!response.IsSuccessStatusCode)
                    return new List<DichVuDto>();

                string json = await response.Content.ReadAsStringAsync();

                return System.Text.Json.JsonSerializer.Deserialize<List<DichVuDto>>(json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<DichVuDto>();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhMucDichVuAsync: {ex.Message}");
                return new List<DichVuDto>();
            }
        }
        public async Task<List<TenChiTietDichVuDto>> GetChiTietDichVuTheoMaDVAsync(string maDV)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"Danhmucdichvus/CT_DichVu/{maDV}");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<TenChiTietDichVuDto>>(json);
                    return list ?? new List<TenChiTietDichVuDto>();
                }
                else
                {
                    return new List<TenChiTietDichVuDto>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Lỗi API: " + ex.Message);
                return new List<TenChiTietDichVuDto>();
            }
        }

        public async Task<DVCT_DaChon> GetChiTietDVAsync(string tenCTDV)
        {
            try
            {
                var response = await _client.GetAsync($"Danhmucdichvus/ChiTiet?tenCTDV={tenCTDV}");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var ctDV = JsonConvert.DeserializeObject<DVCT_DaChon>(json);
                    return ctDV;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }
        public async Task<string> LuuPhieuChiDinhAsync(ToaChiDinhRequest request)
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync("Phieuchidinhs/LuuChiDinh", content);

                string result = await response.Content.ReadAsStringAsync();
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LuuPhieuChiDinhAsync: {ex.Message}");
                return string.Empty;
            }
        }

        public async Task<List<ChiTietCDView>> GetChiTietByMaPCDAsync(string mapcd)
        {
            var response = await _client.GetAsync($"Phieuchidinhs/GetChiTietByMaPCD/{mapcd}");

            if (!response.IsSuccessStatusCode)
                return new List<ChiTietCDView>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ChiTietCDView>>(json);
        }

        public async Task<dynamic> GetChiTietPCD_By_DV(string maDV, string maCTDV, string MAPCD)
        {
            var response = await _client.GetAsync($"Phieuchidinhs/GetChiTietPCD_By_DV/{maDV}/{maCTDV}/{MAPCD}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            // ✅ Dùng Newtonsoft.Json để parse dynamic
            return Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);
        }
        public async Task<List<PhieuChiDinhChuaKham>> GetDichVuHomNayAsync()
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync("Phieuchidinhs/ThucHienDichVuHomNay");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<PhieuChiDinhChuaKham>>(json);
                    return list ?? new List<PhieuChiDinhChuaKham>();
                }
                else
                {
                    Console.WriteLine($"❌ Lỗi khi gọi API: {response.StatusCode}");
                    return new List<PhieuChiDinhChuaKham>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi kết nối API: {ex.Message}");
                return new List<PhieuChiDinhChuaKham>();
            }
        }
        public async Task<bool> CapNhatChiTietCDAsync(string mapcd, string madv, string mactdv, string ketqua, string hinhanh)
        {
            try
            {
                var model = new
                {
                    Mapcd = mapcd,
                    Madv = madv,
                    Mactdv = mactdv,
                    Ketqua = ketqua,
                    Hinhanh = hinhanh
                };

                string json = JsonConvert.SerializeObject(model);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _client.PutAsync("Phieuchidinhs/CapNhatChiTietCD", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi cập nhật chi tiết CD: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CapNhatTrangThaiPhieuAsync(string mapcd)
        {
            try
            {
                HttpResponseMessage response = await _client.PutAsync($"Phieuchidinhs/CapNhatTrangThai/{mapcd}", null);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi cập nhật trạng thái phiếu: {ex.Message}");
                return false;
            }
        }


    }


}
