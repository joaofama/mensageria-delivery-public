USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'DeliveryHub_Logistica')
BEGIN
    CREATE DATABASE DeliveryHub_Logistica;
END
GO

USE DeliveryHub_Logistica;
GO

-- 1. Tabelas de Referência (Lookups)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StatusEntregador')
BEGIN
    CREATE TABLE StatusEntregador (Id INT PRIMARY KEY, Descricao NVARCHAR(50));
    INSERT INTO StatusEntregador VALUES (0, 'Offline'), (1, 'Disponível'), (2, 'Ocupado');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StatusEntrega')
BEGIN
    CREATE TABLE StatusEntrega (Id INT PRIMARY KEY, Descricao NVARCHAR(50));
    INSERT INTO StatusEntrega VALUES 
    (0, 'Entrega Criada'), 
    (1, 'Aguardando Retirada'), 
    (2, 'Saiu para Entrega'), 
    (3, 'Entregue');
END
GO

-- 2. Tabela de Entregadores
IF NOT EXISTS(SELECT * FROM sys.tables WHERE name = 'Entregadores')
BEGIN
    CREATE TABLE Entregadores (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Nome NVARCHAR(100) NOT NULL,
        Cpf NVARCHAR(14) NOT NULL,
        Veiculo NVARCHAR(50) NOT NULL,
        [Status] INT NOT NULL, -- FK para StatusEntregador
        Latitude DECIMAL(9,6) NULL,
        Longitude DECIMAL(9,6) NULL,
        Ativo BIT NOT NULL DEFAULT 1,

        CONSTRAINT FK_Entregadores_Status FOREIGN KEY ([Status]) REFERENCES StatusEntregador(Id)
    );
END
GO

-- 3. Tabela de Entregas
IF NOT EXISTS(SELECT * FROM sys.tables WHERE name = 'Entregas')
BEGIN
    CREATE TABLE Entregas (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PedidoId UNIQUEIDENTIFIER NOT NULL, 
        EntregadorId UNIQUEIDENTIFIER NULL,
        [Status] INT NOT NULL, -- FK para StatusEntrega
        EnderecoDestino NVARCHAR(MAX) NOT NULL, 
        ValorFrete DECIMAL(18, 2) NOT NULL DEFAULT 0,
        CriadoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        SaiuParaEntregaEm DATETIME2 NULL,
        EntregueEm DATETIME2 NULL,

        CONSTRAINT FK_Entregas_Entregadores FOREIGN KEY (EntregadorId) REFERENCES Entregadores(Id),
        CONSTRAINT FK_Entregas_Status FOREIGN KEY ([Status]) REFERENCES StatusEntrega(Id)
    );
END
GO

-- 4. Seed Data (Atualizado)
IF NOT EXISTS (SELECT TOP 1 1 FROM Entregadores)
BEGIN
    INSERT INTO Entregadores (Id, Nome, Cpf, Veiculo, Status)
    VALUES 
    (NEWID(), 'Carlos Motoboy', '111.111.111-11', 'Moto Honda CG', 1), 
    (NEWID(), 'Ana Ciclista', '222.222.222-22', 'Bicicleta Elétrica', 1),
    (NEWID(), 'Roberto Express', '333.333.333-33', 'Moto Yamaha', 2);
END
GO