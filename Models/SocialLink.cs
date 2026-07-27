namespace PortfolioApi.Models
{
    public class SocialLink
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public int PortfolioId { get; set; }
        public string Platform { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}