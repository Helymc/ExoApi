CREATE DATABASE ExoApi
GO

USE ExoApi
GO

CREATE TABLE Projetos (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(150) NOT NULL,
    Descricao VARCHAR(500),
    Status VARCHAR(50) NOT NULL,
    DataInicio DATETIME2,
    Tecnologias VARCHAR(200)
)
GO

INSERT INTO Projetos (Titulo, Descricao, Status, DataInicio, Tecnologias)
VALUES ('Projeto A', 'Sistema de controle de estoque', 'Em andamento', '2026-11-01', 'C#, SQL Server')
GO

INSERT INTO Projetos (Titulo, Descricao, Status, DataInicio, Tecnologias)
VALUES ('Projeto B', 'Aplicativo mobile de agendamentos', 'Concluido', '2026-08-15', 'React Native, .NET')
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL,
    Tipo VARCHAR(20) NOT NULL
)
GO

-- Administrador: pode cadastrar, alterar e EXCLUIR
INSERT INTO Usuarios (Email, Senha, Tipo) VALUES ('admin@exoapi.com', 'admin123', 'Administrador')
GO

-- Comum: pode cadastrar e alterar, mas NAO pode excluir (recebe 403)
INSERT INTO Usuarios (Email, Senha, Tipo) VALUES ('comum@exoapi.com', 'comum123', 'Comum')
GO

SELECT * FROM Projetos
GO
SELECT * FROM Usuarios
GO
