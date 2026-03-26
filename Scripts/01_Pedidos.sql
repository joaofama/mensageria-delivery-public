-- 1. Criar o Banco de Dados
USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'DeliveryHub_Pedidos')
BEGIN
    CREATE DATABASE DeliveryHub_Pedidos;
END
GO

USE DeliveryHub_Pedidos;
GO

-- 2. Criar a Tabela de Referência de Status (Normalização)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StatusPedido')
BEGIN
    CREATE TABLE StatusPedido (
        Id INT PRIMARY KEY,
        Descricao NVARCHAR(50) NOT NULL
    );

    -- Seed dos status baseados no PedidoStatus.cs
    INSERT INTO StatusPedido (Id, Descricao) VALUES 
    (1, 'Cancelado'),
    (2, 'Aguardando Pagamento'),
    (3, 'Pago'),
    (4, 'Em Preparo'),
    (5, 'Pronto'),
    (6, 'Em Transporte'),
    (7, 'Entregue');
END
GO

-- 3. Criar a Tabela de Pedidos
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pedidos')
BEGIN
    CREATE TABLE Pedidos (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        ClienteNome NVARCHAR(100) NOT NULL,
        EnderecoEntrega NVARCHAR(MAX) NOT NULL,
        MetodoPagamento INT NOT NULL,
        ValorTotal DECIMAL(18, 2) NOT NULL,
        [Status] INT NOT NULL,
        CriadoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        -- Chave Estrangeira para garantir integridade
        CONSTRAINT FK_Pedidos_StatusPedido FOREIGN KEY ([Status]) 
            REFERENCES StatusPedido(Id)
    );
END
GO

-- 4. Criar a Tabela de PedidoItens
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PedidoItens')
BEGIN
    CREATE TABLE PedidoItens (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        PedidoId UNIQUEIDENTIFIER NOT NULL,
        ProdutoId UNIQUEIDENTIFIER NOT NULL,
        NomeProduto NVARCHAR(150) NOT NULL,
        PrecoUnitario DECIMAL(18, 2) NOT NULL,
        Quantidade INT NOT NULL,
        
        CONSTRAINT FK_PedidoItens_Pedidos_PedidoId FOREIGN KEY (PedidoId) 
            REFERENCES Pedidos(Id) ON DELETE CASCADE
    );
END
GO

-- 5. Índices para Performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PedidoItens_PedidoId')
BEGIN
    CREATE INDEX IX_PedidoItens_PedidoId ON PedidoItens(PedidoId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Pedidos_Status')
BEGIN
    CREATE INDEX IX_Pedidos_Status ON Pedidos([Status]);
END
GO