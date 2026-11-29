-- 1. Sa spGetAllUsersWithProfiles.sql: I-join lang ang UserProfiles para makuha ang totoong FullName
CREATE PROCEDURE spGetAllUsersWithProfiles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.UserID,
        u.Username,
        u.PasswordHash,
        u.Role,
        'Active' AS Status,
        0 AS FailedAttempts,
        CAST(0 AS BIT) AS IsLocked,
        u.CreatedAt,
        u.CreatedAt AS UpdatedAt,
        ISNULL(up.FullName, u.Username) AS FullName,
        '' AS Email,
        '' AS PhoneNumber
    FROM dbo.Users u
    LEFT JOIN dbo.UserProfiles up ON u.UserID = up.UserID;
END
GO

-- 2. Sa spUpdateUserWithProfile.sql: Idagdag ang UPDATE/INSERT sa dbo.UserProfiles sa ibaba ng UPDATE dbo.Users
CREATE PROCEDURE dbo.spUpdateUserWithProfile
    @UserID INT,
    @Username NVARCHAR(50),
    @FullName NVARCHAR(100) = NULL,
    @Role NVARCHAR(50),
    @IsLocked BIT = 0,
    @PasswordHash NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NormalizedRole NVARCHAR(50) = 
        CASE 
            WHEN REPLACE(@Role, ' ', '') = 'FrontDesk' THEN 'Front Desk'
            ELSE @Role
        END;

    IF EXISTS (SELECT 1 FROM dbo.Users WHERE Username = @Username AND UserID <> @UserID)
    BEGIN
        RAISERROR('Username already exists.', 16, 1);
        RETURN;
    END

    UPDATE dbo.Users
    SET Username = @Username,
        Role = @NormalizedRole,
        IsLocked = @IsLocked,
        FailedAttempts = CASE WHEN @IsLocked = 0 THEN 0 ELSE FailedAttempts END,
        PasswordHash = CASE 
                           WHEN @PasswordHash IS NOT NULL AND LTRIM(RTRIM(@PasswordHash)) <> '' 
                           THEN @PasswordHash 
                           ELSE PasswordHash 
                       END
    WHERE UserID = @UserID;

    -- Idagdag ito para ma-save din ang FullName update:
    IF @FullName IS NOT NULL AND LTRIM(RTRIM(@FullName)) <> ''
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.UserProfiles WHERE UserID = @UserID)
            UPDATE dbo.UserProfiles SET FullName = @FullName WHERE UserID = @UserID;
        ELSE
            INSERT INTO dbo.UserProfiles (UserID, FullName, CreatedAt) VALUES (@UserID, @FullName, GETDATE());
    END
END
GO