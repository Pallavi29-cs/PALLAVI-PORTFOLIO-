using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SocialLinksController : ControllerBase
    {
        private readonly PortfolioRepository _repository;

        public SocialLinksController(PortfolioRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var portfolioIdClaim = User.FindFirst("PortfolioId")?.Value;
            if (!int.TryParse(portfolioIdClaim, out int portfolioId))
                return BadRequest(new { message = "No portfolio linked to this account" });

            var links = await _repository.GetSocialLinksAsync(portfolioId);
            return Ok(links);
        }
    }
}