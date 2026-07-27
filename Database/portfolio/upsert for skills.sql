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


EXEC GetAllSkillsMaster;
SELECT s.SkillName FROM PortfolioSkills ps JOIN Skills s ON ps.SkillId = s.Id WHERE ps.PortfolioId = 1;