namespace DrApi.Clients.Models
{
    public class ProgramQueryOptions
    {
        public string Device { get; set; } = "web_browser";
        public int Duration { get; set; } = 24;
        public string Ff { get; set; } = "idp,ldp,rpt";
        public string GeoLocation { get; set; } = "dk";
        public int Hour { get; set; } = 0;
        public bool IsDeviceAbroad { get; set; } = false;
        public string Lang { get; set; } = "da";
        public string Segments { get; set; } = "drtv,optedin";
        public string Sub { get; set; } = "Anonymous";
    }
}