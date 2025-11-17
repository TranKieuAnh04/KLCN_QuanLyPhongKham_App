using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PhongKham.Models;

namespace PhongKham.ApiServices
{
    public class ApiDangNhap : ApiBase
    {
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // ✅ 1️⃣ Đăng nhập
        public async Task<DangNhapResponse> DangNhapAsync(string tenDangNhap, string matKhau)
        {
            var request = new DangNhapRequest
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau
            };

            var content = CreateJsonContent(JsonSerializer.Serialize(request));
            var response = await _client.PostAsync("Auth/DangNhap", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<DangNhapResponse>(json, _jsonOptions);
        }

        // ✅ 2️⃣ Gửi mã xác nhận về email (Forgot Password Step 1)
        public async Task<ApiResponse> SendResetCodeAsync(string email)
        {
            var request = new { Email = email };
            var content = CreateJsonContent(JsonSerializer.Serialize(request));

            var response = await _client.PostAsync("Auth/send-reset-code", content);
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<ApiResponse>(json, _jsonOptions);
        }

        // ✅ 3️⃣ Xác minh mã xác nhận (Forgot Password Step 2)
        public async Task<ApiResponse> VerifyResetCodeAsync(string email, string code)
        {
            var request = new { Email = email, Code = code };
            var content = CreateJsonContent(JsonSerializer.Serialize(request));

            var response = await _client.PostAsync("Auth/verify-reset-code", content);
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<ApiResponse>(json, _jsonOptions);
        }

        // ✅ 4️⃣ Đặt lại mật khẩu mới (Forgot Password Step 3)
        public async Task<ApiResponse> ResetPasswordAsync(string email, string newPassword)
        {
            var request = new { Email = email, NewPassword = newPassword };
            var content = CreateJsonContent(JsonSerializer.Serialize(request));

            var response = await _client.PostAsync("Auth/reset-password", content);
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<ApiResponse>(json, _jsonOptions);
        }
    }

    // ✅ 5️⃣ Model chung cho phản hồi API
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
