CREATE DATABASE DeliveryHub_Cozinha;
GO
USE DeliveryHub_Cozinha;
GO

CREATE TABLE PedidosCozinha (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PedidoId UNIQUEIDENTIFIER NOT NULL,
    Status INT NOT NULL, 
    RecebidoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IniciadoEm DATETIME2 NULL,
    FinalizadoEm DATETIME2 NULL,
    NomeCliente NVARCHAR(255) NOT NULL,      -- Alterado para NOT NULL
    EnderecoEntrega NVARCHAR(MAX) NOT NULL,    -- Alterado para NOT NULL
    CONSTRAINT UC_PedidoId UNIQUE (PedidoId)
);

CREATE TABLE ItensPedidoCozinha (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PedidoCozinhaId UNIQUEIDENTIFIER NOT NULL,
    Nome NVARCHAR(200) NOT NULL,
    Quantidade INT NOT NULL CHECK (Quantidade > 0),
    CONSTRAINT FK_Itens_PedidoCozinha FOREIGN KEY (PedidoCozinhaId) 
        REFERENCES PedidosCozinha(Id) ON DELETE CASCADE
);
CREATE INDEX IX_PedidosCozinha_Status ON PedidosCozinha(Status) INCLUDE (RecebidoEm);
GO