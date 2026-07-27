using Microsoft.Data.SqlClient;
using System.Data;
using PortfolioApi.Models;

namespace PortfolioApi.Data
{
    public class PortfolioRepository
    {
        private readonly string _connectionString;

        public PortfolioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Connection string not found");
        }

        public async Task<About?> GetAboutAsync(int portfolioId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetAbout", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new About
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    PortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    ShortDescription = reader.IsDBNull(reader.GetOrdinal("ShortDescription")) ? null : reader.GetString(reader.GetOrdinal("ShortDescription")),
                    LongDescription = reader.IsDBNull(reader.GetOrdinal("LongDescription")) ? null : reader.GetString(reader.GetOrdinal("LongDescription"))
                };
            }
            return null;
        }

        public async Task<Contact?> GetContactAsync(int portfolioId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetContact", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Contact
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    PortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                    Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                    City = reader.IsDBNull(reader.GetOrdinal("City")) ? null : reader.GetString(reader.GetOrdinal("City")),
                    Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader.GetString(reader.GetOrdinal("Country"))
                };
            }
            return null;
        }

        public async Task<List<Project>> GetProjectsAsync(int portfolioId)
        {
            var list = new List<Project>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetProjects", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Project
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    PortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    TechnologyStack = reader.IsDBNull(reader.GetOrdinal("TechnologyStack")) ? null : reader.GetString(reader.GetOrdinal("TechnologyStack")),
                    GithubUrl = reader.IsDBNull(reader.GetOrdinal("GithubUrl")) ? null : reader.GetString(reader.GetOrdinal("GithubUrl")),
                    LiveUrl = reader.IsDBNull(reader.GetOrdinal("LiveUrl")) ? null : reader.GetString(reader.GetOrdinal("LiveUrl")),
                    StartDate = reader.IsDBNull(reader.GetOrdinal("StartDate")) ? null : reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate"))
                });
            }
            return list;
        }

        public async Task<List<Experience>> GetExperienceAsync(int portfolioId)
        {
            var list = new List<Experience>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetExperience", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Experience
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    PortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId")),
                    Company = reader.GetString(reader.GetOrdinal("Company")),
                    Position = reader.GetString(reader.GetOrdinal("Position")),
                    EmploymentType = reader.IsDBNull(reader.GetOrdinal("EmploymentType")) ? null : reader.GetString(reader.GetOrdinal("EmploymentType")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    StartDate = reader.IsDBNull(reader.GetOrdinal("StartDate")) ? null : reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    EndDate = reader.IsDBNull(reader.GetOrdinal("EndDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                    IsCurrent = reader.GetBoolean(reader.GetOrdinal("IsCurrent"))
                });
            }
            return list;
        }

        public async Task<List<Education>> GetEducationAsync(int portfolioId)
        {
            var list = new List<Education>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetEducation", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Education
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    PortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId")),
                    Institution = reader.GetString(reader.GetOrdinal("Institution")),
                    Degree = reader.IsDBNull(reader.GetOrdinal("Degree")) ? null : reader.GetString(reader.GetOrdinal("Degree")),
                    FieldOfStudy = reader.IsDBNull(reader.GetOrdinal("FieldOfStudy")) ? null : reader.GetString(reader.GetOrdinal("FieldOfStudy")),
                    StartYear = reader.IsDBNull(reader.GetOrdinal("StartYear")) ? null : reader.GetInt32(reader.GetOrdinal("StartYear")),
                    EndYear = reader.IsDBNull(reader.GetOrdinal("EndYear")) ? null : reader.GetInt32(reader.GetOrdinal("EndYear")),
                    Grade = reader.IsDBNull(reader.GetOrdinal("Grade")) ? null : reader.GetString(reader.GetOrdinal("Grade"))
                });
            }
            return list;
        }

        public async Task<List<SocialLink>> GetSocialLinksAsync(int portfolioId)
        {
            var list = new List<SocialLink>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetSocialLinks", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new SocialLink
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    PortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId")),
                    Platform = reader.GetString(reader.GetOrdinal("Platform")),
                    Url = reader.GetString(reader.GetOrdinal("Url"))
                });
            }
            return list;
        }

        public async Task<List<Skill>> GetSkillsAsync(int portfolioId)
        {
            var list = new List<Skill>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetSkills", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Skill
                {
                    SkillId = reader.GetInt32(reader.GetOrdinal("SkillId")),
                    SkillName = reader.GetString(reader.GetOrdinal("SkillName")),
                    SkillCategoryId = reader.GetInt32(reader.GetOrdinal("SkillCategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName"))
                });
            }
            return list;
        }
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetUserByUsername", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Username", username);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Guid = reader.GetGuid(reader.GetOrdinal("Guid")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                    PortfolioId = reader.IsDBNull(reader.GetOrdinal("PortfolioId")) ? null : reader.GetInt32(reader.GetOrdinal("PortfolioId"))
                };
            }
            return null;
        }
        // Add these methods inside the existing PortfolioRepository class

        public async Task<List<UserListItem>> GetAllUsersAsync()
        {
            var list = new List<UserListItem>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetAllUsers", conn) { CommandType = CommandType.StoredProcedure };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new UserListItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    PortfolioId = reader.IsDBNull(reader.GetOrdinal("PortfolioId")) ? null : reader.GetInt32(reader.GetOrdinal("PortfolioId"))
                });
            }
            return list;
        }

        public async Task<(int UserId, int PortfolioId)> AddUserWithPortfolioAsync(string username, string email, string passwordHash, string role, string portfolioTitle)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddUserWithPortfolio", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@Role", role);
            cmd.Parameters.AddWithValue("@PortfolioTitle", portfolioTitle);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                int newUserId = reader.GetInt32(reader.GetOrdinal("UserId"));
                int newPortfolioId = reader.GetInt32(reader.GetOrdinal("PortfolioId"));
                return (newUserId, newPortfolioId);
            }
            throw new Exception("Failed to create user and portfolio");
        }

        public async Task UpdateUserAsync(int id, string username, string email, string role)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateUser", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Role", role);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task SoftDeleteUserAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SoftDeleteUser", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int?> GetPortfolioIdByUserIdAsync(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetPortfolioIdByUserId", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@UserId", userId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return reader.GetInt32(reader.GetOrdinal("PortfolioId"));

            return null;
        }
        // Add these into the existing PortfolioRepository class

        public async Task UpsertAboutAsync(int portfolioId, string fullName, string shortDescription, string longDescription)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpsertAbout", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@ShortDescription", (object?)shortDescription ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LongDescription", (object?)longDescription ?? DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpsertContactAsync(int portfolioId, string email, string phone, string address, string city, string country)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpsertContact", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@Email", (object?)email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@City", (object?)city ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", (object?)country ?? DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        // Add these into the existing PortfolioRepository class

        public async Task<List<Skill>> GetAllSkillsMasterAsync()
        {
            var list = new List<Skill>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetAllSkillsMaster", conn) { CommandType = CommandType.StoredProcedure };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Skill
                {
                    SkillId = reader.GetInt32(reader.GetOrdinal("SkillId")),
                    SkillName = reader.GetString(reader.GetOrdinal("SkillName")),
                    SkillCategoryId = reader.GetInt32(reader.GetOrdinal("SkillCategoryId")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName"))
                });
            }
            return list;
        }

        public async Task AddSkillToPortfolioAsync(int portfolioId, int skillId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddSkillToPortfolio", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task RemoveSkillFromPortfolioAsync(int portfolioId, int skillId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("RemoveSkillFromPortfolio", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@SkillId", skillId);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        // Add all of these into the existing PortfolioRepository class

        // ===== PROJECTS =====
        public async Task<int> AddProjectAsync(int portfolioId, string title, string description, string technologyStack, string githubUrl, string liveUrl, DateTime? startDate, DateTime? endDate)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddProject", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TechnologyStack", (object?)technologyStack ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GithubUrl", (object?)githubUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LiveUrl", (object?)liveUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task UpdateProjectAsync(int id, string title, string description, string technologyStack, string githubUrl, string liveUrl, DateTime? startDate, DateTime? endDate)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateProject", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TechnologyStack", (object?)technologyStack ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GithubUrl", (object?)githubUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LiveUrl", (object?)liveUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteProjectAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DeleteProject", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        // ===== EXPERIENCE =====
        public async Task<int> AddExperienceAsync(int portfolioId, string company, string position, string employmentType, string description, DateTime? startDate, DateTime? endDate, bool isCurrent)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddExperience", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@Company", company);
            cmd.Parameters.AddWithValue("@Position", position);
            cmd.Parameters.AddWithValue("@EmploymentType", (object?)employmentType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsCurrent", isCurrent);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task UpdateExperienceAsync(int id, string company, string position, string employmentType, string description, DateTime? startDate, DateTime? endDate, bool isCurrent)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateExperience", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Company", company);
            cmd.Parameters.AddWithValue("@Position", position);
            cmd.Parameters.AddWithValue("@EmploymentType", (object?)employmentType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsCurrent", isCurrent);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteExperienceAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DeleteExperience", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        // ===== EDUCATION =====
        public async Task<int> AddEducationAsync(int portfolioId, string institution, string degree, string fieldOfStudy, int? startYear, int? endYear, string grade)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddEducation", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@Institution", institution);
            cmd.Parameters.AddWithValue("@Degree", (object?)degree ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FieldOfStudy", (object?)fieldOfStudy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartYear", (object?)startYear ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndYear", (object?)endYear ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Grade", (object?)grade ?? DBNull.Value);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task UpdateEducationAsync(int id, string institution, string degree, string fieldOfStudy, int? startYear, int? endYear, string grade)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateEducation", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Institution", institution);
            cmd.Parameters.AddWithValue("@Degree", (object?)degree ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FieldOfStudy", (object?)fieldOfStudy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartYear", (object?)startYear ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndYear", (object?)endYear ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Grade", (object?)grade ?? DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteEducationAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DeleteEducation", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        // ===== SOCIALLINKS =====
        public async Task<int> AddSocialLinkAsync(int portfolioId, string platform, string url)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddSocialLink", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PortfolioId", portfolioId);
            cmd.Parameters.AddWithValue("@Platform", platform);
            cmd.Parameters.AddWithValue("@Url", url);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task UpdateSocialLinkAsync(int id, string platform, string url)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateSocialLink", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Platform", platform);
            cmd.Parameters.AddWithValue("@Url", url);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteSocialLinkAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DeleteSocialLink", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}