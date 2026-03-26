-- 1. Criar o Banco de Dados
USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'DeliveryHub_Pagamentos')
BEGIN
    CREATE DATABASE DeliveryHub_Pagamentos;
END
GO

USE DeliveryHub_Pagamentos;
GO

-- 2. Tabela de Referência de Status (Lookup)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StatusPagamento')
BEGIN
    CREATE TABLE StatusPagamento (
        Id INT PRIMARY KEY,
        Descricao NVARCHAR(50) NOT NULL
    );

    INSERT INTO StatusPagamento (Id, Descricao) VALUES 
    (0, 'Pendente'),
    (1, 'Aprovado'),
    (2, 'Recusado'),
    (3, 'Estornado');
END
GO

-- 3. Tabela de Pagamentos (ATUALIZADA)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pagamentos')
BEGIN
    CREATE TABLE Pagamentos (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        PedidoId UNIQUEIDENTIFIER NOT NULL,
        Valor DECIMAL(18, 2) NOT NULL,
        [Status] INT NOT NULL, -- FK para StatusPagamento
        MetodoPagamento INT NOT NULL, 
        
        -- Datas de Auditoria
        CriadoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        AtualizadoEm DATETIME2 NULL,
        
        -- NOVA COLUNA: Data exata da aprovação para o Dashboard
        ProcessadoEm DATETIME2 NULL, 

        NomeCliente NVARCHAR(255) NOT NULL,
        EnderecoEntrega NVARCHAR(MAX) NOT NULL,

        CONSTRAINT FK_Pagamentos_StatusPagamento FOREIGN KEY ([Status]) 
            REFERENCES StatusPagamento(Id)
    );
END
ELSE
BEGIN
    -- Se a tabela já existe, adiciona a coluna se ela faltar (Migração Manual)
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Pagamentos') AND name = 'ProcessadoEm')
    BEGIN
        ALTER TABLE Pagamentos ADD ProcessadoEm DATETIME2 NULL;
    END
END
GO

-- 4. Tabela de Itens do Pagamento
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PagamentoItems')
BEGIN
    CREATE TABLE PagamentoItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        PagamentoId UNIQUEIDENTIFIER NOT NULL,
        Nome NVARCHAR(200) NOT NULL,
        Quantidade INT NOT NULL,
        PrecoUnitario DECIMAL(18,2) NOT NULL,
        
        CONSTRAINT FK_PagamentoItems_Pagamentos FOREIGN KEY (PagamentoId) 
            REFERENCES Pagamentos(Id) ON DELETE CASCADE
    );
END
GO

-- 5. Índices de Performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Pagamentos_PedidoId')
BEGIN
    CREATE INDEX IX_Pagamentos_PedidoId ON Pagamentos(PedidoId);
END
GO