CREATE PROCEDURE dbo.spAuthenticateUser
    @Username VARCHAR(50),
    @PasswordHash VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @UserID INT, @StoredHash VARCHAR(255), @Role VARCHAR(20), @FailedAttempts INT, @IsLocked BIT, @FullName VARCHAR(100);

    SELECT @UserID = u.UserID, 
           @StoredHash = u.PasswordHash, 
           @Role = u.Role,
           @FailedAttempts = u.FailedAttempts, 
           @IsLocked = u.IsLocked,
           @FullName = ISNULL(up.FullName, u.Username)
    FROM dbo.Users u
    LEFT JOIN dbo.UserProfiles up ON u.UserID = up.UserID
    WHERE u.Username = @Username;

    IF @UserID IS NULL
    BEGIN
        SELECT 'INVALID' AS AuthStatus, '' AS Role, 0 AS AttemptsLeft, 0 AS UserID, '' AS FullName;
        RETURN;
    END

    IF @IsLocked = 1
    BEGIN
        SELECT 'LOCKED' AS AuthStatus, @Role AS Role, 0 AS AttemptsLeft, @UserID AS UserID, @FullName AS FullName;
        RETURN;
    END

    IF @StoredHash = @PasswordHash
    BEGIN
        UPDATE dbo.Users SET FailedAttempts = 0 WHERE UserID = @UserID;
        SELECT 'SUCCESS' AS AuthStatus, @Role AS Role, 3 AS AttemptsLeft, @UserID AS UserID, @FullName AS FullName;
    END
    ELSE
    BEGIN
        DECLARE @NewAttempts INT = @FailedAttempts + 1;
        DECLARE @ShouldLock BIT = CASE WHEN @NewAttempts >= 3 THEN 1 ELSE 0 END;

        UPDATE dbo.Users 
        SET FailedAttempts = @NewAttempts, IsLocked = @ShouldLock 
        WHERE UserID = @UserID;

        IF @ShouldLock = 1
            SELECT 'LOCKED' AS AuthStatus, @Role AS Role, 0 AS AttemptsLeft, @UserID AS UserID, @FullName AS FullName;
        ELSE
            SELECT 'INVALID' AS AuthStatus, @Role AS Role, (3 - @NewAttempts) AS AttemptsLeft, @UserID AS UserID, @FullName AS FullName;
    END
END