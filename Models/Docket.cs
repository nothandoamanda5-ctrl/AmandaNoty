using System.ComponentModel.DataAnnotations;

namespace AmandaNoty.Models
{
    public enum DocketStatus { Open, UnderReview, Closed }

    public class Docket
    {
        public int Id { get; set; }
        public int CaseRecordId { get; set; }
        public CaseRecord? CaseRecord { get; set; }
        [Required]
        public string? DocketNumber { get; set; }
        public DocketStatus Status { get; set; } = DocketStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Document>? Documents { get; set; }
        public ICollection<Assessment>? Assessments { get; set; }
    }
}
