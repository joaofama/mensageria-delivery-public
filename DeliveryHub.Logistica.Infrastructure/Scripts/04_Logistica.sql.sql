-- 1. Criação do Banco de Dados
CREATE DATABASE DeliveryHub_Logistica;
GO

USE DeliveryHub_Logistica;
GO

-- 2. Tabela de Entregadores (Os parceiros disponíveis)
IF NOT EXISTS(SELECT * FROM sys.tables WHERE name = 'Entregadores')
BEGIN
    CREATE TABLE Entregadores (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Nome NVARCHAR(100) NOT NULL,
        Cpf NVARCHAR(14) NOT NULL,
        Veiculo NVARCHAR(50) NOT NULL, -- Ex: Moto, Bike, Carro
        Status INT NOT NULL, -- 0: Offline, 1: Disponivel, 2: Ocupado
        Latitude DECIMAL(9,6) NULL, -- Para futuro mapa em tempo real no React
        Longitude DECIMAL(9,6) NULL,
        Ativo BIT NOT NULL DEFAULT 1
    );
END
GO

-- 3. Tabela de Entregas (O ciclo de vida do envio)
IF NOT EXISTS(SELECT * FROM sys.tables WHERE name = 'Entregas')
BEGIN
    CREATE TABLE Entregas (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PedidoId UNIQUEIDENTIFIER NOT NULL, -- ID vindo do microserviço de Pedidos/Cozinha
        EntregadorId UNIQUEIDENTIFIER NULL, -- Pode ser NULL até alguém aceitar
        
        Status INT NOT NULL, -- 0: Criada, 1: AguardandoEntregador, 2: Aaminho, 3: Entregue
        
        EnderecoDestino NVARCHAR(255) NOT NULL,
        ValorFrete DECIMAL(18, 2) NOT NULL DEFAULT 0,
        
        CriadoEm DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        SaiuParaEntregaEm DATETIME2 NULL,
        EntregueEm DATETIME2 NULL,

        CONSTRAINT FK_Entregas_Entregadores FOREIGN KEY (EntregadorId) REFERENCES Entregadores(Id)
    );
END
GO

-- 4. Seed Data (Inserindo Entregadores Fake para teste)
-- Isso é vital para que você consiga testar o fluxo completo sem travar na falta de entregador.
IF NOT EXISTS (SELECT TOP 1 1 FROM Entregadores)
BEGIN
    INSERT INTO Entregadores (Id, Nome, Cpf, Veiculo, Status, Latitude, Longitude)
    VALUES 
    (NEWID(), 'Carlos Motoboy', '111.111.111-11', 'Moto Honda CG', 1, -23.550520, -46.633308), -- Status 1 = Disponível
    (NEWID(), 'Ana Ciclista', '222.222.222-22', 'Bicicleta Elétrica', 1, -23.559616, -46.658752),
    (NEWID(), 'Roberto Express', '333.333.333-33', 'Moto Yamaha', 2, -23.5489, -46.6388); -- Status 2 = Ocupado
END
GO