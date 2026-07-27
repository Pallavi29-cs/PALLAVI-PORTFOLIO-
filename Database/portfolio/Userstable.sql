USE PortfolioDB


CREATE TABLE Users (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Guid          UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    Username      NVARCHAR(100) NOT NULL UNIQUE,
    Email         NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(300) NOT NULL,   -- stores a HASHED password, never plain text
    Role          NVARCHAR(20) NOT NULL DEFAULT 'User',  -- 'Admin' or 'User'
    IsDeleted     BIT NOT NULL DEFAULT 0,   -- soft delete: mark deleted instead of removing the row
    CreatedOn     DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedOn     DATETIME2 NULL,
    CreatedBy     INT NULL,
    UpdatedBy     INT NULL
);

ALTER TABLE Portfolio
ADD CONSTRAINT FK_Portfolio_Users FOREIGN KEY (UserId) REFERENCES Users(Id);
GO


SELECT * FROM Users;


USE PortfolioDB;
GO

INSERT INTO Users (Username, Email, PasswordHash, Role)
VALUES (
    'pallaviadmin@123',
    '[email protected]',              -- reusing the real email from your Contact table; change if different
    '$2b$12$lcACgp3GzbNVLeleOWFQ0ui/quBS9us4Ace9xV7o2FbEQdmA1sP6e',
    'Admin'
);
GO


UPDATE Portfolio
SET UserId = (SELECT Id FROM Users WHERE Username = 'pallaviadmin@123')
WHERE Id = 1;
GO


SELECT * FROM Users;
SELECT Id, UserId, PortfolioTitle FROM Portfolio;



USE PortfolioDB;
GO

CREATE OR ALTER PROCEDURE GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Id, u.Guid, u.Username, u.Email, u.PasswordHash, u.Role, u.IsDeleted, p.Id AS PortfolioId
    FROM Users u
    LEFT JOIN Portfolio p ON p.UserId = u.Id
    WHERE u.Username = @Username AND u.IsDeleted = 0;
END
GO


EXEC GetUserByUsername @Username = 'pallaviadmin@123';