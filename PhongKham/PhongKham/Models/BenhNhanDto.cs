using System;
using System.Text.Json.Serialization;

public class BenhNhanDto
{

    public string MaBN { get; set; }
    public string TenBN { get; set; }
    public DateTime? NgaySinh { get; set; }
    public string GioiTinh { get; set; }
    public string CCCD { get; set; }
    public string DiaChi { get; set; }
    public string SDT { get; set; }
    public string Email { get; set; }
    // ✅ Cột BHYT / Thẻ BHYT
    [JsonPropertyName("thebhyt")]
    public string TheBHYT { get; set; }

    // ✅ Nếu API BE trả về "bhyt", thì vẫn map vào TheBHYT
    [JsonPropertyName("bhyt")]
    public string BHYT
    {
        set { TheBHYT = value; }
    }
}
