using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EducationController : ControllerBase
    {
        private readonly PortfolioRepository _repository;

        public EducationController(PortfolioRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var portfolioIdClaim = User.FindFirst("PortfolioId")?.Value;
            if (!int.TryParse(portfolioIdClaim, out int portfolioId))
                return BadRequest(new { message = "No portfolio linked to this account" });

            var education = await _repository.GetEducationAsync(portfolioId);
            return Ok(education);
        }
    }
}