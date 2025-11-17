using System;
using System.Collections.Concurrent;

public class VerificationInfo
{
    public string Code { get; set; }
    public DateTime ExpireAt { get; set; }
    public int AttemptsLeft { get; set; }
}

public static class VerificationManager
{
    // key = email
    private static ConcurrentDictionary<string, VerificationInfo> _storage = new ConcurrentDictionary<string, VerificationInfo>();

    public static string GenerateAndStoreCode(string email, int length = 6, int expireMinutes = 10, int attempts = 5)
    {
        var code = GenerateNumericCode(length);
        var info = new VerificationInfo
        {
            Code = code,
            ExpireAt = DateTime.UtcNow.AddMinutes(expireMinutes),
            AttemptsLeft = attempts
        };
        _storage[email.ToLower()] = info;
        return code;
    }

    private static string GenerateNumericCode(int length)
    {
        var rnd = new Random();
        var s = "";
        for (int i = 0; i < length; i++) s += rnd.Next(0, 10).ToString();
        return s;
    }

    public static bool VerifyCode(string email, string code, out string message)
    {
        message = "";
        email = email.ToLower();
        if (!_storage.TryGetValue(email, out var info))
        {
            message = "Không có mã nào được tạo cho email này hoặc mã đã hết hạn.";
            return false;
        }

        if (DateTime.UtcNow > info.ExpireAt)
        {
            _storage.TryRemove(email, out _);
            message = "Mã đã hết hạn. Vui lòng yêu cầu gửi lại.";
            return false;
        }

        if (info.AttemptsLeft <= 0)
        {
            _storage.TryRemove(email, out _);
            message = "Bạn đã vượt quá số lần thử. Vui lòng tạo lại mã mới.";
            return false;
        }

        if (info.Code == code)
        {
            _storage.TryRemove(email, out _); // dùng 1 lần
            return true;
        }
        else
        {
            info.AttemptsLeft--;
            message = $"Mã không đúng. Bạn còn {info.AttemptsLeft} lần thử.";
            return false;
        }
    }

    // Tuỳ chọn: clear expired periodically (simple)
    public static void CleanupExpired()
    {
        foreach (var kv in _storage)
        {
            if (DateTime.UtcNow > kv.Value.ExpireAt)
                _storage.TryRemove(kv.Key, out _);
        }
    }
}
