using Newtonsoft.Json;

namespace PhongKham.Models
{
    public class PhieuChiDinhChuaThanhToanDto
    {
        [JsonProperty("mapcd")]
        public string MAPCD { get; set; }

        [JsonProperty("mabn")]
        public string MABN { get; set; }

        [JsonProperty("tenbn")]
        public string TENBN { get; set; }

        public decimal THANHTIENCD { get; set; }
    }
}
