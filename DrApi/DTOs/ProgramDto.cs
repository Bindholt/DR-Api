namespace DrApi.Dtos
{
    public class ProgramDto
    {
        public string Id { get; set; } = string.Empty;
        public int ChannelId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<string> Keywords { get; set; } = new List<string>();
    }
}
