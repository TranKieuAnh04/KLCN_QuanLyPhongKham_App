using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using PhongKham.Models;
namespace PhongKham.ApiServices
{
    public class ApiToaThuoc : ApiBase
    {
        // Hàm lấy danh sách toa thuốc chưa thanh toán
        public async Task<List<ToaThuocChuaThanhToanDto>> LayToaThuocChuaThanhToanAsync()
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync("Toathuocs/ChuaThanhToan");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<ToaThuocChuaThanhToanDto>>(json);
                    return list;
                }
                else
                {
                    Console.WriteLine($"❌ Lỗi API: {response.StatusCode}");
                    return new List<ToaThuocChuaThanhToanDto>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi gọi API: {ex.Message}");
                return new List<ToaThuocChuaThanhToanDto>();
            }
        }
        // 🔹 Hàm lấy chi tiết toa thuốc theo mã MATT
        public async Task<ChiTietToaThuocResponse> GetChiTietToaThuocTheoMaAsync(string matt)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"Toathuocs/ChiTietToaThuoc/{matt}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Lỗi khi gọi API: {response.StatusCode}");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ChiTietToaThuocResponse>(json);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi kết nối API: {ex.Message}");
                return null;
            }
        }
        public async Task<string> TaoMaTTMoiAsync()
        {
            try
            {
                var response = await _client.GetAsync("Toathuocs/TaoMaMoi");

                if (!response.IsSuccessStatusCode)
                    return string.Empty;

                string newID = await response.Content.ReadAsStringAsync();
                return newID.Replace("\"", ""); // loại bỏ dấu "
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TaoMaTTMoiAsync: {ex.Message}");
                return string.Empty;
            }
        }



        // 🔹 Lấy danh sách thuốc đã kê theo mã BN
        public async Task<List<ThuocDaKeDto>> LayDanhSachThuocTheoBNAsync(string maBN)
        {
            try
            {
                var response = await _client.GetAsync($"Toathuocs/DanhSachThuocTheoBN/{maBN}");

                if (!response.IsSuccessStatusCode)
                    return new List<ThuocDaKeDto>();


                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<ThuocDaKeDto>>(json)
                       ?? new List<ThuocDaKeDto>();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhSachThuocTheoBNAsync: {ex.Message}");
                return new List<ThuocDaKeDto>();
            }
        }


        // 🔹 Lấy danh sách thuốc đã kê theo mã BN
        public async Task<List<ThuocDaKeDto>> LayDanhSachThuocTheoBN_MaPKAsync(string maBN, string maPK)
        {
            try
            {
                var response = await _client.GetAsync($"Toathuocs/DanhSachThuocTheoBN_MaPK/{maBN}/{maPK}");

                if (!response.IsSuccessStatusCode)
                    return new List<ThuocDaKeDto>();


                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<ThuocDaKeDto>>(json)
                       ?? new List<ThuocDaKeDto>();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhSachThuocTheoBNAsync: {ex.Message}");
                return new List<ThuocDaKeDto>();
            }
        }
        public async Task<List<ThuocDaKeDto>> LayDanhSachThuocTheoBN_MaPK_NgayHTAsync(string maBN, string maPK)
        {
            try
            {
                var response = await _client.GetAsync($"Toathuocs/DanhSachThuocTheoBN_MaPK_NgayHT/{maBN}/{maPK}");

                if (!response.IsSuccessStatusCode)
                    return new List<ThuocDaKeDto>();


                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<ThuocDaKeDto>>(json)
                       ?? new List<ThuocDaKeDto>();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhSachThuocTheoBNAsync: {ex.Message}");
                return new List<ThuocDaKeDto>();
            }
        }
        //public async Task<List<ThuocDto>> LayDanhMucThuocAsync()
        //{
        //    try
        //    {
        //        var response = await _client.GetAsync("Danhmucthuocs"); // 👈 gọi đúng endpoint bạn có trong API Controller

        //        if (!response.IsSuccessStatusCode)
        //            return new List<ThuocDto>();

        //        string json = await response.Content.ReadAsStringAsync();

        //        return Newtonsoft.Json.JsonConvert.DeserializeObject<List<ThuocDto>>(json)
        //        ?? new List<ThuocDto>();

        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"[API ERROR] LayDanhMucThuocAsync: {ex.Message}");
        //        return new List<ThuocDto>();
        //    }
        //}
        public async Task<List<ThuocDto>> LayDanhMucThuoc_DGAsync()
        {
            try
            {
                var response = await _client.GetAsync("Danhmucthuocs"); // 👈 gọi đúng endpoint bạn có trong API Controller

                if (!response.IsSuccessStatusCode)
                    return new List<ThuocDto>();

                string json = await response.Content.ReadAsStringAsync();

                return Newtonsoft.Json.JsonConvert.DeserializeObject<List<ThuocDto>>(json)
                ?? new List<ThuocDto>();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayDanhMucThuocAsync: {ex.Message}");
                return new List<ThuocDto>();
            }
        }




        public async Task<(bool isSuccess, string message)> LuuToaThuocAsync(ToaThuocRequest request)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync("ToaThuocs/LuuToaThuoc", content);

                string result = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] Lưu thất bại: {result}");
                    return (false, result);
                }

                Console.WriteLine($"[API SUCCESS] {result}");
                return (true, result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LuuToaThuocAsync: {ex.Message}");
                return (false, ex.Message);
            }
        }


        // 🔍 Hàm tìm thuốc theo tên (đã sửa)
        public async Task<List<ThuocDto>> TimThuocTheoTenAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"ToaThuocs/TimThuoc?keyword={Uri.EscapeDataString(keyword)}");

                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] TimThuocTheoTenAsync thất bại: {result}");
                    return new List<ThuocDto>();
                }

                var thuocList = JsonConvert.DeserializeObject<List<ThuocDto>>(result);
                Console.WriteLine($"[API SUCCESS] Tìm thấy {thuocList?.Count ?? 0} thuốc cho từ khóa '{keyword}'");

                return thuocList ?? new List<ThuocDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimThuocTheoTenAsync: {ex.Message}");
                return new List<ThuocDto>();
            }
        }

        public async Task<List<ThuocDto>> TimThuocTheoTenQLAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"ToaThuocs/TimThuocQL?keyword={Uri.EscapeDataString(keyword)}");

                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] TimThuocTheoTenAsync thất bại: {result}");
                    return new List<ThuocDto>();
                }

                var thuocList = JsonConvert.DeserializeObject<List<ThuocDto>>(result);
                Console.WriteLine($"[API SUCCESS] Tìm thấy {thuocList?.Count ?? 0} thuốc cho từ khóa '{keyword}'");

                return thuocList ?? new List<ThuocDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] TimThuocTheoTenAsync: {ex.Message}");
                return new List<ThuocDto>();
            }
        }

        // ✅ Hàm lấy danh sách toa thuốc đã thanh toán
        public async Task<List<ToaThuocDaThanhToanModel>> LayDanhSachDaThanhToanAsync()
        {
            try
            {
                // Gọi API GET /api/Toathuocs/DaThanhToanThuoc
                var response = await _client.GetAsync("Toathuocs/DaThanhToanThuoc");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] LayDanhSachDaThanhToanAsync: {response.StatusCode}");
                    return new List<ToaThuocDaThanhToanModel>();
                }

                // Đọc nội dung JSON trả về
                string json = await response.Content.ReadAsStringAsync();

                // Giải mã JSON thành danh sách đối tượng
                var danhSach = JsonConvert.DeserializeObject<List<ToaThuocDaThanhToanModel>>(json);

                return danhSach ?? new List<ToaThuocDaThanhToanModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API EXCEPTION] LayDanhSachDaThanhToanAsync: {ex.Message}");
                return new List<ToaThuocDaThanhToanModel>();
            }
        }
        // 🔹 API: Lấy chi tiết toa thuốc theo mã
        public async Task<ToaThuocChiTietDto> LayChiTietToaTheoMATTAsync(string matt)
        {
            try
            {
                var response = await _client.GetAsync($"Toathuocs/ChiTiet/{matt}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API ERROR] Lấy chi tiết toa thất bại ({response.StatusCode})");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();

                // Deserialize JSON thành DTO
                var chiTiet = JsonConvert.DeserializeObject<ToaThuocChiTietDto>(json);
                return chiTiet;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayChiTietToaTheoMATTAsync: {ex.Message}");
                return null;
            }
        }


        public async Task<List<ToaThuocChiTietDto>> TimKiemToaThuocAsync(string keyword)
        {
            try
            {
                var response = await _client.GetAsync($"Toathuocs/TimKiem?keyword={Uri.EscapeDataString(keyword)}");
                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return new List<ToaThuocChiTietDto>();

                return JsonConvert.DeserializeObject<List<ToaThuocChiTietDto>>(result)
                       ?? new List<ToaThuocChiTietDto>();
            }
            catch
            {
                return new List<ToaThuocChiTietDto>();
            }
        }

        // 🔹 API cập nhật trạng thái ĐÃ CẤP PHÁT THUỐC
        public async Task<string> CapPhatThuocAsync(string matt)
        {
            try
            {
                string url = $"Toathuocs/CapPhatThuoc/{Uri.EscapeDataString(matt)}";

                var response = await _client.PutAsync(url, null);

                string result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[API SUCCESS] Cấp phát thuốc thành công (MATT = {matt}).");
                    return "OK"; // ✅ Trả về chữ OK để Form biết thành công
                }
                else
                {
                    Console.WriteLine($"[API ERROR] ({response.StatusCode}) {result}");
                    return result; // ❗ Trả về nội dung lỗi từ API
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API EXCEPTION] CapPhatThuocAsync: {ex.Message}");
                return $"Lỗi hệ thống: {ex.Message}";
            }
        }

        public async Task<bool> CapNhatThuocAsync(ThuocDto model)
        {
            try
            {
                // ✅ Tạo JSON đúng theo BE yêu cầu
                var jsonBody = new
                {
                    mathuoc = model.MaThuoc,
                    tenthuoc = model.TenThuoc,
                    hsd = model.hsd,
                    ngayCapNhat = model.ngayCapNhat, // 🟢 THÊM DÒNG NÀY
                    soluongton = model.SOLUONGTON,
                    donvitinh = model.donvitinh,
                    dongia = model.DonGia
                };

                string jsonData = JsonConvert.SerializeObject(jsonBody);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                // Gọi API PUT
                var response = await _client.PutAsync($"Toathuocs/CapNhatThuoc/{model.MaThuoc}", content);

                if (response.IsSuccessStatusCode)
                    return true;

                // In ra thông tin lỗi để debug
                string msg = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API ERROR] CapNhatThuocAsync: {msg}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] CapNhatThuocAsync: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> CapNhatThuoc_QLAsync(ThuocDto model)
        {
            try
            {
                // ✅ Tạo JSON đúng theo BE yêu cầu
                var jsonBody = new
                {
                    mathuoc = model.MaThuoc,
                    tenthuoc = model.TenThuoc,
                    hsd = model.hsd,
                    ngayCapNhat = model.ngayCapNhat, // 🟢 THÊM DÒNG NÀY
                    soluongton = model.SOLUONGTON,
                    donvitinh = model.donvitinh,
                    dongia = model.DonGia
                };

                string jsonData = JsonConvert.SerializeObject(jsonBody);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                // Gọi API PUT
                var response = await _client.PutAsync($"Toathuocs/CapNhatThuoc_QL/{model.MaThuoc}", content);

                if (response.IsSuccessStatusCode)
                    return true;

                // In ra thông tin lỗi để debug
                string msg = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API ERROR] CapNhatThuocAsync: {msg}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] CapNhatThuocAsync: {ex.Message}");
                return false;
            }
        }
        public async Task<string> TaoMaThuocMoiAsync()
        {
            try
            {
                // Gọi API: GET api/Danhmucthuocs/TaoMaThuocMoi
                var response = await _client.GetAsync("Danhmucthuocs/TaoMaThuocMoi");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"API lỗi khi tạo mã thuốc mới. Status: {response.StatusCode}");
                    return string.Empty;
                }

                // Đọc chuỗi trả về (ví dụ: "T005")
                string newID = await response.Content.ReadAsStringAsync();
                return newID.Replace("\"", ""); // bỏ dấu ngoặc kép
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Lỗi khi gọi API TaoMaThuocMoiAsync: {ex.Message}");
                return string.Empty;
            }
        }
        public async Task<bool> LuuThuocAsync(DanhMucThuocRequest thuoc)
        {
            try
            {
                // Chuyển đối tượng thuốc sang JSON
                var jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(thuoc);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                // Gửi request POST lên API
                var response = await _client.PostAsync("Toathuocs/LuuThuoc", content);

                // Đọc nội dung phản hồi
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API RESPONSE] {result}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("[API SUCCESS] Lưu thuốc thành công!");
                    return true;
                }
                else
                {
                    Console.WriteLine($"[API ERROR] Lưu thuốc thất bại: {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LuuThuocAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<DanhMucThuocDto> LayChiTietThuocAsync(string maThuoc)
        {
            try
            {
                var response = await _client.GetAsync($"Toathuocs/ChiTietThuoc/{maThuoc}");
                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                var thuoc = Newtonsoft.Json.JsonConvert.DeserializeObject<DanhMucThuocDto>(json);
                return thuoc;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API ERROR] LayChiTietThuocAsync: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> KiemTraSoLuongThuoc(string maThuoc, int tongThuoc)
        {
            try
            {
                HttpResponseMessage response = await _client.GetAsync($"Toathuocs/KiemTraSoLuong?mathuoc={maThuoc}&soluongKe={tongThuoc}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Lỗi API: {response.StatusCode}");
                    return false;
                }

                string json = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(json);

                // Nếu không đủ số lượng
                if (result.du == false)
                {
                    MessageBox.Show(result.message.ToString(), "Không đủ thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Đủ thuốc
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi khi kết nối API kiểm tra số lượng thuốc: {ex.Message}");
                return false;
            }
        }
        // FE: ApiToaThuoc.cs
        public async Task<bool> CapNhatSapHetHanAsync(int tgHSD)
        {
            try
            {
                // Gọi API PUT với query string tgHSD
                HttpResponseMessage response = await _client.PutAsync($"Toathuocs/CapNhatSapHetHan?tgHSD={tgHSD}", null);

                if (response.IsSuccessStatusCode)
                {
                    string resultContent = await response.Content.ReadAsStringAsync();

                    // Optional: hiển thị danh sách thuốc vừa cập nhật
                    Console.WriteLine($"[API SUCCESS] {resultContent}");

                    return true; // thành công
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"❌ Cập nhật thuốc thất bại: {response.StatusCode}\n{errorContent}",
                                    "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi gọi API cập nhật thuốc: {ex.Message}",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }


}
