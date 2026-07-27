namespace PortfolioApi.Models
{
    public class About
    {
        public int Id { get; set; }
        
        public Guid Guid { get; set; }

        public int PortfolioId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }
    }
}