using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Data;
using PortfolioApi.Models;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]   // ONLY users with Role = Admin can reach anything in this controller
    public class UsersController : ControllerBase
    {
        private readonly PortfolioRepository _repository;

        public UsersController(PortfolioRepository repository)
        {
            _repository = repository;
        }

        // GET /api/admin/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repository.GetAllUsersAsync();
            return Ok(users);
        }

        // POST /api/admin/users
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddUserRequest request)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var (userId, portfolioId) = await _repository.AddUserWithPortfolioAsync(
                request.Username,
                request.Email,
                passwordHash,
                request.Role,
                string.IsNullOrWhiteSpace(request.PortfolioTitle) ? $"{request.Username}'s Portfolio" : request.PortfolioTitle
            );

            return Ok(new { userId, portfolioId, message = "User and portfolio created successfully" });
        }

        // PUT /api/admin/users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            await _repository.UpdateUserAsync(id, request.Username, request.Email, request.Role);
            return Ok(new { message = "User updated successfully" });
        }

        // DELETE /api/admin/users/5   (soft delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.SoftDeleteUserAsync(id);
            return Ok(new { message = "User deleted successfully" });
        }

        // GET /api/admin/users/5/portfolio   (View button - see that user's portfolio)
        [HttpGet("{id}/portfolio")]
        public async Task<IActionResult> ViewPortfolio(int id)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null)
                return NotFound(new { message = "No portfolio found for this user" });

            var about = await _repository.GetAboutAsync(portfolioId.Value);
            var contact = await _repository.GetContactAsync(portfolioId.Value);
            var projects = await _repository.GetProjectsAsync(portfolioId.Value);
            var experience = await _repository.GetExperienceAsync(portfolioId.Value);
            var education = await _repository.GetEducationAsync(portfolioId.Value);
            var socialLinks = await _repository.GetSocialLinksAsync(portfolioId.Value);
            var skills = await _repository.GetSkillsAsync(portfolioId.Value);

            return Ok(new
            {
                about,
                contact,
                projects,
                experience,
                education,
                socialLinks,
                skills
            });
        }
        // PUT /api/admin/users/5/portfolio/about
        [HttpPut("{id}/portfolio/about")]
        public async Task<IActionResult> UpdateAbout(int id, [FromBody] UpdateAboutRequest request)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            await _repository.UpsertAboutAsync(portfolioId.Value, request.FullName, request.ShortDescription, request.LongDescription);
            return Ok(new { message = "About updated successfully" });
        }

        // PUT /api/admin/users/5/portfolio/contact
        [HttpPut("{id}/portfolio/contact")]
        public async Task<IActionResult> UpdateContact(int id, [FromBody] UpdateContactRequest request)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            await _repository.UpsertContactAsync(portfolioId.Value, request.Email, request.Phone, request.Address, request.City, request.Country);
            return Ok(new { message = "Contact updated successfully" });
        }
        // GET /api/admin/users/skills-master  (list every skill that exists, for a picker)
        [HttpGet("skills-master")]
        public async Task<IActionResult> GetSkillsMaster()
        {
            var skills = await _repository.GetAllSkillsMasterAsync();
            return Ok(skills);
        }

        // POST /api/admin/users/5/portfolio/skills/12  (link skill 12 to user 5's portfolio)
        [HttpPost("{id}/portfolio/skills/{skillId}")]
        public async Task<IActionResult> AddSkill(int id, int skillId)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            await _repository.AddSkillToPortfolioAsync(portfolioId.Value, skillId);
            return Ok(new { message = "Skill added successfully" });
        }

        // DELETE /api/admin/users/5/portfolio/skills/12  (unlink skill 12 from user 5's portfolio)
        [HttpDelete("{id}/portfolio/skills/{skillId}")]
        public async Task<IActionResult> RemoveSkill(int id, int skillId)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            await _repository.RemoveSkillFromPortfolioAsync(portfolioId.Value, skillId);
            return Ok(new { message = "Skill removed successfully" });
        }
        // Add all of these into the existing UsersController class

        // ===== PROJECTS =====
        [HttpPost("{id}/portfolio/projects")]
        public async Task<IActionResult> AddProject(int id, [FromBody] ProjectRequest request)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            var newId = await _repository.AddProjectAsync(portfolioId.Value, request.Title, request.Description, request.TechnologyStack, request.GithubUrl, request.LiveUrl, request.StartDate, request.EndDate);
            return Ok(new { id = newId, message = "Project added successfully" });
        }

        [HttpPut("portfolio/projects/{projectId}")]
        public async Task<IActionResult> UpdateProject(int projectId, [FromBody] ProjectRequest request)
        {
            await _repository.UpdateProjectAsync(projectId, request.Title, request.Description, request.TechnologyStack, request.GithubUrl, request.LiveUrl, request.StartDate, request.EndDate);
            return Ok(new { message = "Project updated successfully" });
        }

        [HttpDelete("portfolio/projects/{projectId}")]
        public async Task<IActionResult> DeleteProject(int projectId)
        {
            await _repository.DeleteProjectAsync(projectId);
            return Ok(new { message = "Project deleted successfully" });
        }

        // ===== EXPERIENCE =====
        [HttpPost("{id}/portfolio/experience")]
        public async Task<IActionResult> AddExperience(int id, [FromBody] ExperienceRequest request)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            var newId = await _repository.AddExperienceAsync(portfolioId.Value, request.Company, request.Position, request.EmploymentType, request.Description, request.StartDate, request.EndDate, request.IsCurrent);
            return Ok(new { id = newId, message = "Experience added successfully" });
        }

        [HttpPut("portfolio/experience/{experienceId}")]
        public async Task<IActionResult> UpdateExperience(int experienceId, [FromBody] ExperienceRequest request)
        {
            await _repository.UpdateExperienceAsync(experienceId, request.Company, request.Position, request.EmploymentType, request.Description, request.StartDate, request.EndDate, request.IsCurrent);
            return Ok(new { message = "Experience updated successfully" });
        }

        [HttpDelete("portfolio/experience/{experienceId}")]
        public async Task<IActionResult> DeleteExperience(int experienceId)
        {
            await _repository.DeleteExperienceAsync(experienceId);
            return Ok(new { message = "Experience deleted successfully" });
        }

        // ===== EDUCATION =====
        [HttpPost("{id}/portfolio/education")]
        public async Task<IActionResult> AddEducation(int id, [FromBody] EducationRequest request)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            var newId = await _repository.AddEducationAsync(portfolioId.Value, request.Institution, request.Degree, request.FieldOfStudy, request.StartYear, request.EndYear, request.Grade);
            return Ok(new { id = newId, message = "Education added successfully" });
        }

        [HttpPut("portfolio/education/{educationId}")]
        public async Task<IActionResult> UpdateEducation(int educationId, [FromBody] EducationRequest request)
        {
            await _repository.UpdateEducationAsync(educationId, request.Institution, request.Degree, request.FieldOfStudy, request.StartYear, request.EndYear, request.Grade);
            return Ok(new { message = "Education updated successfully" });
        }

        [HttpDelete("portfolio/education/{educationId}")]
        public async Task<IActionResult> DeleteEducation(int educationId)
        {
            await _repository.DeleteEducationAsync(educationId);
            return Ok(new { message = "Education deleted successfully" });
        }

        // ===== SOCIALLINKS =====
        [HttpPost("{id}/portfolio/sociallinks")]
        public async Task<IActionResult> AddSocialLink(int id, [FromBody] SocialLinkRequest request)
        {
            var portfolioId = await _repository.GetPortfolioIdByUserIdAsync(id);
            if (portfolioId == null) return NotFound(new { message = "No portfolio found for this user" });

            var newId = await _repository.AddSocialLinkAsync(portfolioId.Value, request.Platform, request.Url);
            return Ok(new { id = newId, message = "Social link added successfully" });
        }

        [HttpPut("portfolio/sociallinks/{linkId}")]
        public async Task<IActionResult> UpdateSocialLink(int linkId, [FromBody] SocialLinkRequest request)
        {
            await _repository.UpdateSocialLinkAsync(linkId, request.Platform, request.Url);
            return Ok(new { message = "Social link updated successfully" });
        }

        [HttpDelete("portfolio/sociallinks/{linkId}")]
        public async Task<IActionResult> DeleteSocialLink(int linkId)
        {
            await _repository.DeleteSocialLinkAsync(linkId);
            return Ok(new { message = "Social link deleted successfully" });
        }
    }
}