USE PortfolioDB;
GO


CREATE OR ALTER PROCEDURE GetAbout
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Guid, PortfolioId, FullName, ShortDescription, LongDescription
    FROM About
    WHERE PortfolioId = @PortfolioId;
END



CREATE OR ALTER PROCEDURE GetContact
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Guid, PortfolioId, Email, Phone, Address, City, Country
    FROM Contact
    WHERE PortfolioId = @PortfolioId;
END
GO


CREATE OR ALTER PROCEDURE GetProjects
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Guid, PortfolioId, Title, Description, TechnologyStack, GithubUrl, LiveUrl, StartDate, EndDate
    FROM Projects
    WHERE PortfolioId = @PortfolioId
    ORDER BY StartDate DESC;
END
GO


CREATE OR ALTER PROCEDURE GetExperience
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Guid, PortfolioId, Company, Position, EmploymentType, Description, StartDate, EndDate, IsCurrent
    FROM Experience
    WHERE PortfolioId = @PortfolioId
    ORDER BY StartDate DESC;
END
GO


CREATE OR ALTER PROCEDURE GetEducation
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Guid, PortfolioId, Institution, Degree, FieldOfStudy, StartYear, EndYear, Grade
    FROM Education
    WHERE PortfolioId = @PortfolioId
    ORDER BY StartYear DESC;
END
GO


CREATE OR ALTER PROCEDURE GetSocialLinks
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Guid, PortfolioId, Platform, Url
    FROM SocialLinks
    WHERE PortfolioId = @PortfolioId;
END
GO



CREATE OR ALTER PROCEDURE GetSkills
    @PortfolioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id            AS SkillId,
        s.SkillName,
        sc.Id           AS SkillCategoryId,
        sc.CategoryName
    FROM PortfolioSkills ps
    INNER JOIN Skills s ON ps.SkillId = s.Id
    INNER JOIN SkillCategories sc ON s.SkillCategoryId = sc.Id
    WHERE ps.PortfolioId = @PortfolioId;
END
GO


EXEC GetAbout @PortfolioId = 1;
EXEC GetContact @PortfolioId = 1;
EXEC GetProjects @PortfolioId = 1;
EXEC GetExperience @PortfolioId = 1;
EXEC GetEducation @PortfolioId = 1;
EXEC GetSocialLinks @PortfolioId = 1;
EXEC GetSkills @PortfolioId = 1;