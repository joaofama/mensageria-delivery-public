-- 1. Criar o Banco de Dados
USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'DeliveryHub_Cozinha')
BEGIN
    CREATE DATABASE DeliveryHub_Cozinha;
END
GO

USE DeliveryHub_Cozinha;
GO

-- 2. Tabela de Referência de Status (Lookup)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StatusCozinha')
BEGIN
    CREATE TABLE StatusCozinha (
        Id INT PRIMARY KEY,
        Descricao NVARCHAR(50) NOT NULL
    );

    INSERT INTO StatusCozinha (Id, Descricao) VALUES 
    (0, 'Recebido'),
    (1, 'Em Preparação'),
    (2, 'Pronto'),
    (3, 'Cancelado');
END
GO

-- 3. Tabela de Pedidos da Cozinha
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PedidosCozinha')
BEGIN
    CREATE TABLE PedidosCozinha (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        PedidoId UNIQUEIDENTIFIER NOT NULL,
        [Status] INT NOT NULL, -- FK para StatusCozinha
        RecebidoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        IniciadoEm DATETIME2 NULL,
        FinalizadoEm DATETIME2 NULL,
        NomeCliente NVARCHAR(255) NOT NULL,
        EnderecoEntrega NVARCHAR(MAX) NOT NULL,
        
        CONSTRAINT UC_PedidoId UNIQUE (PedidoId),
        CONSTRAINT FK_PedidosCozinha_Status FOREIGN KEY ([Status]) 
            REFERENCES StatusCozinha(Id)
    );
END
GO

-- 4. Tabela de Itens do Pedido (O que deve ser cozinhado)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ItensPedidoCozinha')
BEGIN
    CREATE TABLE ItensPedidoCozinha (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        PedidoCozinhaId UNIQUEIDENTIFIER NOT NULL,
        Nome NVARCHAR(200) NOT NULL,
        Quantidade INT NOT NULL CHECK (Quantidade > 0),
        
        CONSTRAINT FK_Itens_PedidoCozinha FOREIGN KEY (PedidoCozinhaId) 
            REFERENCES PedidosCozinha(Id) ON DELETE CASCADE
    );
END
GO

-- 5. Índice para performance do Dashboard da Cozinha
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PedidosCozinha_Status')
BEGIN
    CREATE INDEX IX_PedidosCozinha_Status 
    ON PedidosCozinha([Status]) 
    INCLUDE (RecebidoEm, NomeCliente);
END
GO