using System.ComponentModel.DataAnnotations;

namespace AmandaNoty.Models
{
    public class CaseRecord
    {
        public int Id { get; set; }
        [Required]
        public string? CaseNumber { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? CreatedByOfficerId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Docket>? Dockets { get; set; }
    }
}
