namespace PortfolioApi.Models
{
    public class Education
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public int PortfolioId { get; set; }
        public string Institution { get; set; } = string.Empty;
        public string? Degree { get; set; }
        public string? FieldOfStudy { get; set; }
        public int? StartYear { get; set; }
        public int? EndYear { get; set; }
        public string? Grade { get; set; }
    }
}