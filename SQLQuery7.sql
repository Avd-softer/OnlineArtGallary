CREATE PROCEDURE sp_DeleteArtist
    @ArtistId INT
AS
BEGIN
    DELETE FROM Artists WHERE ArtistId = @ArtistId;
END
