namespace AmandaNoty.Models
{
    public class RequiredDocumentType
    {
        public int Id { get; set; }
        public string? DocumentTypeName { get; set; }
        public bool IsMandatory { get; set; } = true;
    }
}
