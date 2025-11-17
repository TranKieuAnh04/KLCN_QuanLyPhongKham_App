using System;
using System.Security.Cryptography;
using System.Text;

public static class PasswordHelper
{
    /// <summary>
    /// Hash mật khẩu an toàn bằng PBKDF2 (Rfc2898DeriveBytes)
    /// </summary>
    /// <param name="password">Mật khẩu gốc</param>
    /// <param name="iterations">Số vòng lặp (nên >= 10000)</param>
    /// <param name="saltSize">Kích thước muối (byte)</param>
    /// <param name="hashSize">Kích thước hash (byte)</param>
    /// <returns>Chuỗi lưu trong DB theo dạng: iterations.saltBase64.hashBase64</returns>
    public static string HashPassword(string password, int iterations = 10000, int saltSize = 16, int hashSize = 32)
    {
        // Tạo muối ngẫu nhiên
        using (var rng = new RNGCryptoServiceProvider())
        {
            var salt = new byte[saltSize];
            rng.GetBytes(salt);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                var hash = pbkdf2.GetBytes(hashSize);
                return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
            }
        }
    }

    /// <summary>
    /// Kiểm tra mật khẩu có khớp với hash đã lưu không
    /// </summary>
    public static bool VerifyPassword(string password, string stored)
    {
        try
        {
            var parts = stored.Split('.');
            if (parts.Length != 3) return false;

            int iterations = int.Parse(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var hash = Convert.FromBase64String(parts[2]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                var hash2 = pbkdf2.GetBytes(hash.Length);
                return SlowEquals(hash, hash2); // So sánh an toàn
            }
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Hàm so sánh an toàn để tránh timing attack
    /// </summary>
    private static bool SlowEquals(byte[] a, byte[] b)
    {
        uint diff = (uint)a.Length ^ (uint)b.Length;
        for (int i = 0; i < a.Length && i < b.Length; i++)
        {
            diff |= (uint)(a[i] ^ b[i]);
        }
        return diff == 0;
    }
}
