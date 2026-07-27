using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExperienceController : ControllerBase
    {
        private readonly PortfolioRepository _repository;

        public ExperienceController(PortfolioRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var portfolioIdClaim = User.FindFirst("PortfolioId")?.Value;
            if (!int.TryParse(portfolioIdClaim, out int portfolioId))
                return BadRequest(new { message = "No portfolio linked to this account" });

            var experience = await _repository.GetExperienceAsync(portfolioId);
            return Ok(experience);
        }
    }
}