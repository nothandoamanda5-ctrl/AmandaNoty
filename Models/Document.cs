namespace AmandaNoty.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int DocketId { get; set; }
        public Docket? Docket { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? ContentType { get; set; }
        public string? UploadedByOfficerId { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public bool IsRequired { get; set; } = false;
    }
}
