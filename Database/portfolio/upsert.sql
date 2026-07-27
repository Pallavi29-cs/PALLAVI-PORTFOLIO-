USE PortfolioDB;
GO

CREATE OR ALTER PROCEDURE UpsertAbout
    @PortfolioId INT,
    @FullName NVARCHAR(150),
    @ShortDescription NVARCHAR(300),
    @LongDescription NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM About WHERE PortfolioId = @PortfolioId)
    BEGIN
        UPDATE About
        SET FullName = @FullName,
            ShortDescription = @ShortDescription,
            LongDescription = @LongDescription
            
        WHERE PortfolioId = @PortfolioId;
    END
    ELSE
    BEGIN
        INSERT INTO About (PortfolioId, FullName, ShortDescription, LongDescription)
        VALUES (@PortfolioId, @FullName, @ShortDescription, @LongDescription);
    END
END
GO

CREATE OR ALTER PROCEDURE UpsertContact
    @PortfolioId INT,
    @Email NVARCHAR(150),
    @Phone NVARCHAR(20),
    @Address NVARCHAR(200),
    @City NVARCHAR(100),
    @Country NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Contact WHERE PortfolioId = @PortfolioId)
    BEGIN
        UPDATE Contact
        SET Email = @Email, Phone = @Phone, Address = @Address,
            City = @City, Country = @Country 
        WHERE PortfolioId = @PortfolioId;
    END
    ELSE
    BEGIN
        INSERT INTO Contact (PortfolioId, Email, Phone, Address, City, Country)
        VALUES (@PortfolioId, @Email, @Phone, @Address, @City, @Country);
    END
END

USE PortfolioDB;
GO

CREATE OR ALTER PROCEDURE GetAllSkillsMaster
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.Id AS SkillId, s.SkillName, sc.Id AS SkillCategoryId, sc.CategoryName
    FROM Skills s
    JOIN SkillCategories sc ON s.SkillCategoryId = sc.Id
    ORDER BY sc.CategoryName, s.SkillName;
END
GO


CREATE OR ALTER PROCEDURE AddSkillToPortfolio
    @PortfolioId INT,
    @SkillId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM PortfolioSkills WHERE PortfolioId = @PortfolioId AND SkillId = @SkillId)
    BEGIN
        INSERT INTO PortfolioSkills (PortfolioId, SkillId)
        VALUES (@PortfolioId, @SkillId);
    END
END
GO


CREATE OR ALTER PROCEDURE RemoveSkillFromPortfolio
    @PortfolioId INT,
    @SkillId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM PortfolioSkills WHERE PortfolioId = @PortfolioId AND SkillId = @SkillId;
END


USE PortfolioDB;
GO

SELECT * FROM SkillCategories;
GO


INSERT INTO Skills (SkillCategoryId, SkillName)
VALUES
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Languages'), 'Python'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Languages'), 'Java'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Languages'), 'C++'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Languages'), 'JavaScript'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Web & Frameworks'), 'HTML & CSS'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Web & Frameworks'), 'React.js'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Web & Frameworks'), 'Node.js'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'AI / ML'), 'Machine Learning'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'AI / ML'), 'Streamlit'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'AI / ML'), 'Hugging Face'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Database'), 'MySQL'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Tools & Systems'), 'Git & GitHub'),
((SELECT Id FROM SkillCategories WHERE CategoryName = 'Tools & Systems'), 'IoT Systems');
GO


INSERT INTO PortfolioSkills (PortfolioId, SkillId)
SELECT 1, Id FROM Skills
WHERE Id NOT IN (SELECT SkillId FROM PortfolioSkills WHERE PortfolioId = 1);
GO


SELECT s.SkillName FROM PortfolioSkills ps JOIN Skills s ON ps.SkillId = s.Id WHERE ps.PortfolioId = 1;


EXEC GetAllSkillsMaster;
SELECT COUNT(*) AS SkillCount FROM Skills;
SELECT COUNT(*) AS CategoryCount FROM SkillCategories;




USE PortfolioDB;
GO

CREATE OR ALTER PROCEDURE AddProject
    @PortfolioId INT, @Title NVARCHAR(150), @Description NVARCHAR(MAX),
    @TechnologyStack NVARCHAR(300), @GithubUrl NVARCHAR(300), @LiveUrl NVARCHAR(300),
    @StartDate DATE, @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Projects (PortfolioId, Title, Description, TechnologyStack, GithubUrl, LiveUrl, StartDate, EndDate)
    VALUES (@PortfolioId, @Title, @Description, @TechnologyStack, @GithubUrl, @LiveUrl, @StartDate, @EndDate);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

CREATE OR ALTER PROCEDURE UpdateProject
    @Id INT, @Title NVARCHAR(150), @Description NVARCHAR(MAX),
    @TechnologyStack NVARCHAR(300), @GithubUrl NVARCHAR(300), @LiveUrl NVARCHAR(300),
    @StartDate DATE, @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Projects
    SET Title = @Title, Description = @Description, TechnologyStack = @TechnologyStack,
        GithubUrl = @GithubUrl, LiveUrl = @LiveUrl, StartDate = @StartDate, EndDate = @EndDate  
     WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE DeleteProject
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Projects WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE AddExperience
    @PortfolioId INT, @Company NVARCHAR(150), @Position NVARCHAR(150),
    @EmploymentType NVARCHAR(50), @Description NVARCHAR(MAX),
    @StartDate DATE, @EndDate DATE, @IsCurrent BIT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Experience (PortfolioId, Company, Position, EmploymentType, Description, StartDate, EndDate, IsCurrent)
    VALUES (@PortfolioId, @Company, @Position, @EmploymentType, @Description, @StartDate, @EndDate, @IsCurrent);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

CREATE OR ALTER PROCEDURE UpdateExperience
    @Id INT, @Company NVARCHAR(150), @Position NVARCHAR(150),
    @EmploymentType NVARCHAR(50), @Description NVARCHAR(MAX),
    @StartDate DATE, @EndDate DATE, @IsCurrent BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Experience
    SET Company = @Company, Position = @Position, EmploymentType = @EmploymentType,
        Description = @Description, StartDate = @StartDate, EndDate = @EndDate,
        IsCurrent = @IsCurrent
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE DeleteExperience
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Experience WHERE Id = @Id;
END
GO


CREATE OR ALTER PROCEDURE AddEducation
    @PortfolioId INT, @Institution NVARCHAR(200), @Degree NVARCHAR(150),
    @FieldOfStudy NVARCHAR(150), @StartYear INT, @EndYear INT, @Grade NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Education (PortfolioId, Institution, Degree, FieldOfStudy, StartYear, EndYear, Grade)
    VALUES (@PortfolioId, @Institution, @Degree, @FieldOfStudy, @StartYear, @EndYear, @Grade);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

CREATE OR ALTER PROCEDURE UpdateEducation
    @Id INT, @Institution NVARCHAR(200), @Degree NVARCHAR(150),
    @FieldOfStudy NVARCHAR(150), @StartYear INT, @EndYear INT, @Grade NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Education
    SET Institution = @Institution, Degree = @Degree, FieldOfStudy = @FieldOfStudy,
        StartYear = @StartYear, EndYear = @EndYear, Grade = @Grade
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE DeleteEducation
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Education WHERE Id = @Id;
END

CREATE OR ALTER PROCEDURE AddSocialLink
    @PortfolioId INT, @Platform NVARCHAR(50), @Url NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO SocialLinks (PortfolioId, Platform, Url)
    VALUES (@PortfolioId, @Platform, @Url);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

CREATE OR ALTER PROCEDURE UpdateSocialLink
    @Id INT, @Platform NVARCHAR(50), @Url NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE SocialLinks
    SET Platform = @Platform, Url = @Url
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE DeleteSocialLink
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM SocialLinks WHERE Id = @Id;
END
GO