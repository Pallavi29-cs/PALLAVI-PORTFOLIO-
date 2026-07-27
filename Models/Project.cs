namespace PortfolioApi.Models
{
    public class Project
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public int PortfolioId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? TechnologyStack { get; set; }
        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}