using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PhongKham.Models
{
    public class ToaThuocChuaThanhToanDto
    {
        [JsonProperty("matoathuoc")]
        public string MATT { get; set; }

        [JsonProperty("matt")]
        private string MATT_Alias
        {
            set => MATT = value; // nếu JSON có "matt" thì gán luôn cho MATT
        }

        [JsonProperty("mabn")]
        public string MABN { get; set; }

        [JsonProperty("tenbn")]
        public string TENBN { get; set; }
    }
}
