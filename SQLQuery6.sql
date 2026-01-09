USE ArtGalleryDB;
GO

IF OBJECT_ID('sp_SearchArtists', 'P') IS NOT NULL
    DROP PROCEDURE sp_SearchArtists;
GO

CREATE PROCEDURE sp_SearchArtists
    @Search NVARCHAR(100)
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
    WHERE
        Name LIKE '%' + @Search + '%'
        OR Email LIKE '%' + @Search + '%'
        OR ArtCategory LIKE '%' + @Search + '%'
    ORDER BY CreatedAt DESC;
END;
GO
