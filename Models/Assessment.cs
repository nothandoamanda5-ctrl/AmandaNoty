namespace AmandaNoty.Models
{
    public class Assessment
    {
        public int Id { get; set; }
        public int DocketId { get; set; }
        public Docket? Docket { get; set; }
        public string? OfficerId { get; set; }
        public string? Action { get; set; }
        public string? Notes { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
