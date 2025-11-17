using Newtonsoft.Json;
using System;

namespace PhongKham.Models
{
    public class PhieuHenDto
    {
        public string Madk { get; set; }
        public string Mabn { get; set; }
        public string Tenbn { get; set; }
        public DateTime? Ngaykham { get; set; }
        public string Thoigian { get; set; }
        public string TrieuChung { get; set; }

        public string Mabs { get; set; }
        public string Tenbs { get; set; }

        [JsonProperty("maphong")]
        public string Maphong { get; set; }

        [JsonProperty("tenphong")]
        public string Tenphong { get; set; }

        [JsonProperty("donvi")] // 🟢 ánh xạ đúng trường JSON
        public string Madonvi { get; set; }

        [JsonProperty("tendonvi")]
        public string Tendonvi { get; set; }

        public override string ToString()
        {
            return $"{Madk} - {Tenbn} ({Mabn}) | {Ngaykham:dd/MM/yyyy} - {Thoigian} | BS: {Tenbs} | Phòng: {Tenphong} | Đơn vị: {Tendonvi}";
        }
    }
}
