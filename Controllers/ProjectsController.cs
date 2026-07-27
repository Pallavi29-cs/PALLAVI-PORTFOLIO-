using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly PortfolioRepository _repository;

        public ProjectsController(PortfolioRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var portfolioIdClaim = User.FindFirst("PortfolioId")?.Value;
            if (!int.TryParse(portfolioIdClaim, out int portfolioId))
                return BadRequest(new { message = "No portfolio linked to this account" });

            var projects = await _repository.GetProjectsAsync(portfolioId);
            return Ok(projects);
        }
    }
}