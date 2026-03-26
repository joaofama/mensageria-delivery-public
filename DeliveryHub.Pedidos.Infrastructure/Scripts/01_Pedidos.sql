-- 1. Criar o Banco de Dados
CREATE DATABASE DeliveryHub_Pedidos;
GO

USE DeliveryHub_Pedidos;
GO

-- 2. Criar a Tabela de Pedidos (Aggregate Root)
CREATE TABLE Pedidos (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ClienteNome NVARCHAR(100) NOT NULL,
    ValorTotal DECIMAL(18, 2) NOT NULL,
    [Status] NVARCHAR(30) NOT NULL, -- Mapeado como string conforme sua configuração
    CriadoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- 3. Criar a Tabela de PedidoItens
CREATE TABLE PedidoItens (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PedidoId UNIQUEIDENTIFIER NOT NULL, -- Chave Estrangeira
    ProdutoId UNIQUEIDENTIFIER NOT NULL,
    NomeProduto NVARCHAR(150) NOT NULL,
    PrecoUnitario DECIMAL(18, 2) NOT NULL,
    Quantidade INT NOT NULL,
    
    -- Configuração da Chave Estrangeira com Cascade Delete
    -- Se o Pedido for deletado, os itens também serão
    CONSTRAINT FK_PedidoItens_Pedidos_PedidoId FOREIGN KEY (PedidoId) 
        REFERENCES Pedidos(Id) ON DELETE CASCADE
);
GO

-- 4. Criar um Índice para melhorar a busca por pedidos
CREATE INDEX IX_PedidoItens_PedidoId ON PedidoItens(PedidoId);
GO