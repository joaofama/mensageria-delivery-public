CREATE DATABASE DeliveryHub_Pagamentos;
GO
USE DeliveryHub_Pagamentos;
GO

CREATE TABLE Pagamentos (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PedidoId UNIQUEIDENTIFIER NOT NULL,
    Valor DECIMAL(18, 2) NOT NULL,
    [Status] NVARCHAR(30) NOT NULL,
    MetodoPagamento NVARCHAR(50),
    CriadoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    AtualizadoEm DATETIME2 NULL,
    [NomeCliente] NVARCHAR(255) NOT NULL,      -- Alterado para NOT NULL
    [EnderecoEntrega] NVARCHAR(MAX) NOT NULL    -- Alterado para NOT NULL
);

CREATE TABLE PagamentoItems (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PagamentoId UNIQUEIDENTIFIER NOT NULL,
    Nome NVARCHAR(200) NOT NULL,
    Quantidade INT NOT NULL,
    PrecoUnitario DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_PagamentoItems_Pagamentos FOREIGN KEY (PagamentoId) 
        REFERENCES Pagamentos(Id) ON DELETE CASCADE
);
CREATE INDEX IX_Pagamentos_PedidoId ON Pagamentos (PedidoId);
GO