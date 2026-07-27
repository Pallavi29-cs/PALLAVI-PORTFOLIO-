CREATE DATABASE PortfolioDB;
USE PortfolioDB;

CREATE TABLE Portfolio (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Guid            UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    UserId          INT NULL,                      -- no FK yet, Users table not created tomorrow
    PortfolioTitle  NVARCHAR(200) NOT NULL,
    IsPublished     BIT NOT NULL DEFAULT 1,
    CreatedOn       DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedOn       DATETIME2 NULL,
    CreatedBy       INT NULL,
    UpdatedBy       INT NULL
);

CREATE TABLE About (
    Id                INT IDENTITY(1,1) PRIMARY KEY,
    Guid              UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId       INT NOT NULL,
    FullName          NVARCHAR(150) NOT NULL,
    ShortDescription  NVARCHAR(300) NULL,
    LongDescription   NVARCHAR(MAX) NULL,
    CreatedOn         DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedOn         DATETIME2 NULL,
    CreatedBy         INT NULL,
    UpdatedBy         INT NULL,
    CONSTRAINT FK_About_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id)
);
CREATE TABLE Contact (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Guid         UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId  INT NOT NULL,
    Email        NVARCHAR(150) NULL,
    Phone        NVARCHAR(20) NULL,
    Address      NVARCHAR(200) NULL,
    City         NVARCHAR(100) NULL,
    Country      NVARCHAR(100) NULL,
    CONSTRAINT FK_Contact_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id)
);
CREATE TABLE Projects (
    Id                INT IDENTITY(1,1) PRIMARY KEY,
    Guid              UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId       INT NOT NULL,
    Title             NVARCHAR(150) NOT NULL,
    Description       NVARCHAR(MAX) NULL,
    TechnologyStack   NVARCHAR(300) NULL,
    GithubUrl         NVARCHAR(300) NULL,
    LiveUrl           NVARCHAR(300) NULL,
    StartDate         DATE NULL,
    EndDate           DATE NULL,
    CONSTRAINT FK_Projects_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id)
);
CREATE TABLE Experience (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Guid            UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId     INT NOT NULL,
    Company         NVARCHAR(150) NOT NULL,
    Position        NVARCHAR(150) NOT NULL,
    EmploymentType  NVARCHAR(50) NULL,
    Description     NVARCHAR(MAX) NULL,
    StartDate       DATE NULL,
    EndDate         DATE NULL,
    IsCurrent       BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Experience_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id)
);
CREATE TABLE Education (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Guid          UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId   INT NOT NULL,
    Institution   NVARCHAR(200) NOT NULL,
    Degree        NVARCHAR(150) NULL,
    FieldOfStudy  NVARCHAR(150) NULL,
    StartYear     INT NULL,
    EndYear       INT NULL,
    Grade         NVARCHAR(50) NULL,
    CONSTRAINT FK_Education_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id)
);
CREATE TABLE SocialLinks (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Guid         UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId  INT NOT NULL,
    Platform     NVARCHAR(50) NOT NULL,
    Url          NVARCHAR(300) NOT NULL,
    CONSTRAINT FK_SocialLinks_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id)
);
CREATE TABLE SkillCategories (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Guid          UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    CategoryName  NVARCHAR(100) NOT NULL,
);
CREATE TABLE Skills (
    Id               INT IDENTITY(1,1) PRIMARY KEY,
    Guid             UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    SkillCategoryId  INT NOT NULL,
    SkillName        NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Skills_SkillCategories FOREIGN KEY (SkillCategoryId) REFERENCES SkillCategories(Id)
);
CREATE TABLE PortfolioSkills (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Guid         UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    PortfolioId  INT NOT NULL,
    SkillId      INT NOT NULL,
    CONSTRAINT FK_PortfolioSkills_Portfolio FOREIGN KEY (PortfolioId) REFERENCES Portfolio(Id),
    CONSTRAINT FK_PortfolioSkills_Skills FOREIGN KEY (SkillId) REFERENCES Skills(Id),
    CONSTRAINT UQ_PortfolioSkills UNIQUE (PortfolioId, SkillId) 
);



INSERT INTO Portfolio (PortfolioTitle, IsPublished)
VALUES ('Pallavi Portfolio', 1); 


INSERT INTO About (PortfolioId, FullName, ShortDescription, LongDescription)
VALUES (
    1,
    'Pallavi',                                  
    'Python  Developer',                     
    'I am a backend developer with experience in Python, Machine learning, and DataScience. I enjoy working across the full stack and solving real-world problems.'  -- TODO: your bio
);

INSERT INTO Contact (PortfolioId, Email, Phone, Address, City, Country)
VALUES (
    1,
    'pallavishiva2902@gmail.com',     
    '7899309770',             
    'Uttarahalli',         
    'Bengaluru',              
    'India'                     
);


INSERT INTO Projects (PortfolioId, Title, Description, TechnologyStack, GithubUrl, LiveUrl, StartDate, EndDate)
VALUES
(1, 'TradeMind AI', 'An AI-powered trading assistant that analyzes market data.', 'Java, Spring Boot, React, SQL Server', 'https://github.com/yourname/trademind-ai', 'https://trademind-ai.example.com', '2026-01-01', NULL),
(1, 'Hospital Management System', 'A system to manage hospital patients, doctors, and appointments.', 'Java, Spring Boot, MySQL', 'https://github.com/yourname/hospital-management', NULL, '2025-08-01', '2025-12-01'),
(1, 'Portfolio Website', 'Personal portfolio built with React and ASP.NET Core Web API.', 'React, ASP.NET Core, SQL Server', 'https://github.com/yourname/portfolio', NULL, '2026-07-01', NULL);

INSERT INTO Experience (PortfolioId, Company, Position, EmploymentType, Description, StartDate, EndDate, IsCurrent)
VALUES
(1, 'Company Name', 'Java Backend Developer', 'Full-time', 'Worked on backend APIs and database design.', '2024-06-01', NULL, 1);

INSERT INTO Education (PortfolioId, Institution, Degree, FieldOfStudy, StartYear, EndYear, Grade)
VALUES
(1, 'Your College Name', 'B.Tech', 'Computer Science', 2020, 2024, '8.5 CGPA');  

INSERT INTO SocialLinks (PortfolioId, Platform, Url)
VALUES
(1, 'GitHub', 'https://github.com/yourname'),         
(1, 'LinkedIn', 'https://linkedin.com/in/yourname'),   
(1, 'Twitter', 'https://twitter.com/yourname'); 

INSERT INTO SkillCategories (CategoryName)
VALUES
('Backend'),
('Frontend'),
('Database');

INSERT INTO Skills (SkillCategoryId, SkillName)
VALUES
(1, 'Java'),
(1, 'Spring Boot'),
(2, 'React'),
(2, 'JavaScript'),
(3, 'SQL Server');

INSERT INTO PortfolioSkills (PortfolioId, SkillId)
VALUES
(1, 1), 
(1, 2),  
(1, 3),  
(1, 4),  
(1, 5); 

SELECT * FROM Portfolio;
SELECT * FROM About;
SELECT * FROM Contact;
SELECT * FROM Projects;
SELECT * FROM Experience;
SELECT * FROM Education;
SELECT * FROM SocialLinks;
SELECT * FROM SkillCategories;
SELECT * FROM Skills;
SELECT * FROM PortfolioSkills;