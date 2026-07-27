USE PortfolioDB;
GO

-- Clean slate: remove any partial data from the failed attempt
DELETE FROM PortfolioSkills WHERE PortfolioId = 1;
DELETE FROM Skills;
DELETE FROM SkillCategories;
GO

-- Reset identity counters back to 0 so new rows start at Id = 1
-- (safe here because we just deleted everything above)
DBCC CHECKIDENT ('SkillCategories', RESEED, 0);
DBCC CHECKIDENT ('Skills', RESEED, 0);
GO

-- Insert categories
INSERT INTO SkillCategories (CategoryName)
VALUES
('Languages'),
('Web & Frameworks'),
('AI / ML'),
('Database'),
('Tools & Systems');
GO

-- Insert skills, looking up SkillCategoryId by name (no hardcoded numbers)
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

-- Link all skills to Portfolio 1
INSERT INTO PortfolioSkills (PortfolioId, SkillId)
SELECT 1, Id FROM Skills;
GO

-- Verify
SELECT s.SkillName, sc.CategoryName
FROM PortfolioSkills ps
JOIN Skills s ON ps.SkillId = s.Id
JOIN SkillCategories sc ON s.SkillCategoryId = sc.Id
WHERE ps.PortfolioId = 1
ORDER BY sc.CategoryName;