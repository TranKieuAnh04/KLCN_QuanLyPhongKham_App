namespace PhongKhamAPI.Dtos
{
    public class PhieuKhamRequest
    {
        public string Mapk { get; set; } = null!;
        public string Mabn { get; set; } = null!;
        public string? Mabs { get; set; }
        public string? Chandoan { get; set; }
        public string? Ketluan { get; set; }
    }
}
