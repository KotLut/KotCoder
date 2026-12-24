CREATE TABLE IF NOT EXISTS Authors (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(Name) BETWEEN 1 AND 100 AND trim(Name, char(9,10,13,32)) <> ''),
    Description TEXT CHECK (length(Description) <= 1000),
    AvatarPictureId INTEGER REFERENCES Pictures(Id) ON DELETE SET NULL
) STRICT;

CREATE TABLE IF NOT EXISTS Albums (
    Id INTEGER PRIMARY KEY,
    AuthorId INTEGER NOT NULL REFERENCES Authors(Id) ON DELETE RESTRICT,
    Title TEXT NOT NULL CHECK (length(Title) BETWEEN 1 AND 150 AND trim(Title, char(9,10,13,32)) <> ''),
    Description TEXT CHECK (length(Description) <= 2000),
    CreatedAt TEXT NOT NULL DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ', 'now'))
) STRICT;

CREATE TABLE IF NOT EXISTS Pictures (
    Id INTEGER PRIMARY KEY,
    Title TEXT NOT NULL CHECK (length(Title) BETWEEN 1 AND 150 AND trim(Title, char(9,10,13,32)) <> ''),
    EncodedData TEXT NOT NULL CHECK (length(EncodedData) > 0),
    Color TEXT NOT NULL CHECK (length(Color) = 7 AND substr(Color, 1, 1) = '#'
        AND substr(Color, 2) NOT GLOB '*[^0-9A-Fa-f]*')
) STRICT;

CREATE TABLE IF NOT EXISTS AlbumPictures (
    AlbumId INTEGER NOT NULL REFERENCES Albums(Id) ON DELETE CASCADE,
    PictureId INTEGER NOT NULL REFERENCES Pictures(Id) ON DELETE RESTRICT,
    Caption TEXT CHECK (length(Caption) <= 500),
    Position INTEGER NOT NULL CHECK (Position > 0),
    PRIMARY KEY (AlbumId, PictureId),
    UNIQUE (AlbumId, Position)
) STRICT;

CREATE INDEX IF NOT EXISTS IX_Albums_AuthorId ON Albums(AuthorId);
CREATE INDEX IF NOT EXISTS IX_AlbumPictures_PictureId ON AlbumPictures(PictureId);
