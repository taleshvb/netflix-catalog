CREATE TABLE CatalogoNetflix (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    Genero NVARCHAR(100),
    Ano INT,
    Classificacao INT,
    Disponivel BIT,
    UrlCapa NVARCHAR(500)
);
