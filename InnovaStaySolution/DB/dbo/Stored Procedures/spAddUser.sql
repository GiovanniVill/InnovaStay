
CREATE   PROCEDURE [dbo].[spAddUser]
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(255),
    @Role NVARCHAR(50),
    @FullName NVARCHAR(150) = NULL,
    @IsLocked BIT = 0,
    @FailedAttempts INT = 0,
    @Status NVARCHAR(50) = 'Active',
    @CreatedAt DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NormalizedRole NVARCHAR(50) = LTRIM(RTRIM(@Role));

    IF LOWER(REPLACE(@NormalizedRole, ' ', '')) = 'frontdesk'
        SET @NormalizedRole = N'Front Desk';
    ELSE IF LOWER(@NormalizedRole) = 'admin'
        SET @NormalizedRole = N'Admin';

    IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Username] = @Username)
    BEGIN
        RAISERROR('Username already exists.', 16, 1);
        RETURN;
    END

    INSERT INTO [dbo].[Users]
        ([Username], [PasswordHash], [Role], [FailedAttempts], [IsLocked], [CreatedAt])
    VALUES
        (@Username, @PasswordHash, @NormalizedRole, COALESCE(@FailedAttempts, 0), COALESCE(@IsLocked, 0), COALESCE(@CreatedAt, GETDATE()));

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [UserId];
END;