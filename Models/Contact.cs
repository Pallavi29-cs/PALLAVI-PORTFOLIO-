namespace PortfolioApi.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public int PortfolioId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
    }
}