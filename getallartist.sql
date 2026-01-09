USE ArtGalleryDB;
GO

IF OBJECT_ID('sp_GetAllArtists', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetAllArtists;
GO

CREATE PROCEDURE sp_GetAllArtists
AS
BEGIN
    SELECT
        ArtistId,
        Name,
        Email,
        ArtCategory,
        ArtworkFileName,
        CreatedAt
    FROM Artists
    ORDER BY CreatedAt DESC;
END;
GO
