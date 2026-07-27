namespace PortfolioApi.Models
{
    public class Experience
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public int PortfolioId { get; set; }
        public string Company { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? EmploymentType { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrent { get; set; }
    }
}