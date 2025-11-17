// PhongKhamAPI/Dtos/BenhNhanDto.cs
using System;
using System.Text.Json.Serialization;

namespace PhongKhamAPI.Dtos
{
    public class BenhNhanDto
    {
        [JsonPropertyName("maBN")]
        public string MaBN { get; set; }

        [JsonPropertyName("tenBN")]
        public string TenBN { get; set; }

        [JsonPropertyName("NgaySinh")]
        public DateTime? NgaySinh { get; set; }

        [JsonPropertyName("gioiTinh")]
        public string GioiTinh { get; set; }

        [JsonPropertyName("cccd")]
        public string CCCD { get; set; }

        [JsonPropertyName("diaChi")]
        public string DiaChi { get; set; }

        [JsonPropertyName("sdt")]
        public string SDT { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("thebhyt")]
        public string TheBHYT { get; set; }

        [JsonPropertyName("bhyt")]
        public string BHYT
        {
            set { TheBHYT = value; }
        }
    }
}
