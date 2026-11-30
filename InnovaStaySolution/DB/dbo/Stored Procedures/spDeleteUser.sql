
CREATE   PROCEDURE [dbo].[spDeleteUser]
    @UserId INT = NULL,
    @Username NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @UserId IS NOT NULL AND @UserId > 0
    BEGIN
        DELETE FROM [dbo].[Users]
        WHERE [UserId] = @UserId;
    END
    ELSE IF @Username IS NOT NULL AND LTRIM(RTRIM(@Username)) <> ''
    BEGIN
        DELETE FROM [dbo].[Users]
        WHERE [Username] = LTRIM(RTRIM(@Username));
    END
    ELSE
    BEGIN
        RAISERROR('UserId or Username is required to delete a user.', 16, 1);
        RETURN;
    END

    SELECT @@ROWCOUNT AS [RowsAffected];
END;