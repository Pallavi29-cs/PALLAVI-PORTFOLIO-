namespace PortfolioApi.Models
{
    public class Skill
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public int SkillCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}