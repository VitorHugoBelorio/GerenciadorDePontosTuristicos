IF DB_ID(N'GerenciadorPontosTuristicosDb') IS NULL
BEGIN
    CREATE DATABASE GerenciadorPontosTuristicosDb;
END;
GO

USE GerenciadorPontosTuristicosDb;
GO

IF OBJECT_ID(N'dbo.PontosTuristicos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PontosTuristicos
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PontosTuristicos PRIMARY KEY,
        Nome NVARCHAR(120) NOT NULL,
        Descricao NVARCHAR(100) NOT NULL,
        Cidade NVARCHAR(100) NOT NULL,
        Estado NVARCHAR(50) NOT NULL,
        Endereco NVARCHAR(200) NOT NULL,
        DataInclusao DATETIME2 NOT NULL CONSTRAINT DF_PontosTuristicos_DataInclusao DEFAULT SYSUTCDATETIME()
    );

    CREATE INDEX IX_PontosTuristicos_DataInclusao
        ON dbo.PontosTuristicos (DataInclusao DESC);
END;
GO

-- cadastro manual
INSERT INTO dbo.PontosTuristicos (Nome, Descricao, Cidade, Estado, Endereco)
VALUES (N'Elevador Lacerda', N'Ligacao historica entre a cidade alta e a cidade baixa.', N'Salvador', N'Bahia', N'Praca Cayru, s/n');
GO

