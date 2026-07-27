USE PortfolioDB;
GO


UPDATE About
SET
    FullName         = 'Pallavi S',                                                                
    ShortDescription = 'I am a passionate engineer creating robust software interfaces.',
    LongDescription  = 'Highly motivated Computer Science Engineering student tracking towards graduation in 2026. Possess proven hands-on experience designing embedded IoT systems, machine learning web modules, and user interfaces. Eager to bring my software development and clean coding competencies to a forward-thinking engineering workspace.'
WHERE PortfolioId = 1;
GO


UPDATE Contact
SET
    Email   = 'pallavishiva2902@gmail.com',
    Phone   = '+91-7899309770',
    City    = 'Bengaluru',           
    Country = 'India'                    
WHERE PortfolioId = 1;
GO


UPDATE SocialLinks SET Url = 'https://github.com/Pallavi29-cs' WHERE PortfolioId = 1 AND Platform = 'GitHub';
UPDATE SocialLinks SET Url = 'https://www.linkedin.com/in/pallaviscs/' WHERE PortfolioId = 1 AND Platform = 'LinkedIn';
DELETE FROM SocialLinks WHERE PortfolioId = 1 AND Platform = 'Twitter';  
GO


UPDATE Education
SET
    Institution  = 'AMC Engineering College, Bengaluru',
    Degree       = 'Bachelor of Engineering (B.E.)',
    FieldOfStudy = 'Computer Science',
    StartYear    = 2022,
    EndYear      = 2026,
    Grade        = '8.9.'  
WHERE PortfolioId = 1;
GO


UPDATE Experience
SET
    Company        = 'Sysfore Technologies Pvt Ltd',
    Position       = 'Assosiate Software Developer',
    EmploymentType = 'Internship',
    Description    = 'Conceptualized, prototyped, and tested end-to-end full-stack architectures. | Learning React,Dot net and database concepts from basic to advance level. | Designed responsive web viewport containers, cutting loading latency using declarative, stateful framework modules.',
    StartDate      = '2026-04-05',   
    EndDate        = NULL,
    IsCurrent      = 1
WHERE PortfolioId = 1;
GO


DELETE FROM Projects WHERE PortfolioId = 1;
GO

INSERT INTO Projects (PortfolioId, Title, Description, TechnologyStack, GithubUrl, LiveUrl, StartDate, EndDate)
VALUES
(1, 'Smart Helmet 3.0',
 'An IoT safety system that disables motorcycle ignition if alcohol is detected or if the helmet isn''t worn. Sends GPS coordinates via GSM SMS during a crash.',
 'IoT, MQ3 Sensors, IR Sensors, GPS/GSM',
 'https://github.com/Pallavi29-cs/Smart-helmet-3.0',   
 NULL, NULL, NULL),

(1, 'Shop Skin Care Website',
 'An e-commerce skin care platform utilizing a responsive React interface combined with a Python ML/Node.js backend for personalized routines.',
 'React.js, Python, Node.js, OpenAI, Streamlit',
 'https://github.com/Pallavi29-cs/ShopSkinCare',  
 NULL, NULL, NULL),

(1, 'Stock Prediction Analysis Platform',
 'Interactive financial visualizer tracking technical indicators (RSI, MACD, Bollinger Bands) backed by Hugging Face conversational AI tools.',
 'Python, Streamlit, Hugging Face, Data Visualization',
 'https://github.com/Pallavi29-cs/Stock-Prediction-Analysis',
 NULL, NULL, NULL),

(1, 'Dark Pattern Detector',
 'Vulnerability assessor website designed to detect malicious pop-ups and SQL injections on e-commerce storefronts using Mistral AI reporting logs.',
 'Python, Streamlit, Mistral AI, Cybersecurity',
 'https://github.com/Pallavi29-cs/Dark-Pattern-Detector', 
GO


DELETE FROM PortfolioSkills WHERE PortfolioId = 1;
DELETE FROM Skills;
DELETE FROM SkillCategories;
GO

INSERT INTO SkillCategories (CategoryName)
VALUES
('Languages'),          
('Web & Frameworks'),   
('AI / ML'),           
('Database'),           
('Tools & Systems');    
GO

INSERT INTO Skills (SkillCategoryId, SkillName)
VALUES
(1, 'Python'),
(1, 'Java'),
(1, 'C++'),
(1, 'JavaScript'),
(2, 'HTML & CSS'),
(2, 'React.js'),
(2, 'Node.js'),
(3, 'Machine Learning'),
(3, 'Streamlit'),
(4, 'MySQL'),
(5, 'Git & GitHub'),
(5, 'IoT Systems');
GO


INSERT INTO PortfolioSkills (PortfolioId, SkillId)
SELECT 1, Id FROM Skills;
GO


SELECT * FROM About WHERE PortfolioId = 1;
SELECT * FROM Contact WHERE PortfolioId = 1;
SELECT * FROM SocialLinks WHERE PortfolioId = 1;
SELECT * FROM Education WHERE PortfolioId = 1;
SELECT * FROM Experience WHERE PortfolioId = 1;
SELECT * FROM Projects WHERE PortfolioId = 1;
SELECT s.SkillName, sc.CategoryName FROM PortfolioSkills ps
  JOIN Skills s ON ps.SkillId = s.Id
  JOIN SkillCategories sc ON s.SkillCategoryId = sc.Id
  WHERE ps.PortfolioId = 1;