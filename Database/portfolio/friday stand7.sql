

USE PortfolioDB;
GO


CREATE OR ALTER PROCEDURE GetAllUsers
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Id, u.Username, u.Email, u.Role, p.Id AS PortfolioId
    FROM Users u
    LEFT JOIN Portfolio p ON p.UserId = u.Id
    WHERE u.IsDeleted = 0
    ORDER BY u.Id;
END
GO


CREATE OR ALTER PROCEDURE AddUserWithPortfolio
    @Username NVARCHAR(100),
    @Email NVARCHAR(150),
    @PasswordHash NVARCHAR(300),
    @Role NVARCHAR(20),
    @PortfolioTitle NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO Users (Username, Email, PasswordHash, Role)
        VALUES (@Username, @Email, @PasswordHash, @Role);

        DECLARE @NewUserId INT = SCOPE_IDENTITY();

        INSERT INTO Portfolio (UserId, PortfolioTitle, IsPublished)
        VALUES (@NewUserId, @PortfolioTitle, 1);

        DECLARE @NewPortfolioId INT = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT @NewUserId AS UserId, @NewPortfolioId AS PortfolioId;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE UpdateUser
    @Id INT,
    @Username NVARCHAR(100),
    @Email NVARCHAR(150),
    @Role NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Users
    SET Username = @Username,
        Email = @Email,
        Role = @Role,
        UpdatedOn = GETUTCDATE()
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE SoftDeleteUser
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Users
    SET IsDeleted = 1,
        UpdatedOn = GETUTCDATE()
    WHERE Id = @Id;
END
GO


CREATE OR ALTER PROCEDURE GetPortfolioIdByUserId
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id AS PortfolioId FROM Portfolio WHERE UserId = @UserId;
END
GO


EXEC GetAllUsers;