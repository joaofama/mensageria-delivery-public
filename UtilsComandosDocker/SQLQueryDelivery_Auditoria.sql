DECLARE @PedidoId UNIQUEIDENTIFIER = 'cb9d5bcb-bc93-4b3c-a816-5842f52b5b28';

-- 1. PEDIDOS (O Gatilho Inicial)
SELECT 
    '1. PEDIDO' as Etapa, 
    ClienteNome, 
    [Status], 
    ValorTotal, 
    FORMAT(CriadoEm, 'HH:mm:ss') as HoraCriacao
FROM [DeliveryHub_Pedidos].[dbo].[Pedidos] 
WHERE Id = @PedidoId;

-- 2. PAGAMENTOS (A Aprovação)
-- Incluímos Nome e Endereço para validar a propagação que fizemos
SELECT 
    '2. PAGAMENTO' as Etapa, 
    [Status], 
    Valor, 
    MetodoPagamento, 
    NomeCliente,
    EnderecoEntrega
FROM [DeliveryHub_Pagamentos].[dbo].[Pagamentos] 
WHERE PedidoId = @PedidoId;

-- 3. COZINHA (O Preparo)
-- Adicionado Status (0:Recebido, 2:Pronto) e tempos de preparo
SELECT 
    '3. COZINHA' as Etapa, 
    CASE [Status] 
        WHEN 0 THEN '0-Recebido' 
        WHEN 1 THEN '1-Em Preparo' -- <--- ADICIONE ESTA LINHA
        WHEN 2 THEN '2-Pronto' 
        ELSE CAST([Status] as VARCHAR) END as StatusNome,
    FORMAT(RecebidoEm, 'HH:mm:ss') as Recebido,
    FORMAT(FinalizadoEm, 'HH:mm:ss') as Finalizado,
    DATEDIFF(MINUTE, RecebidoEm, FinalizadoEm) as MinutosPreparo
FROM [DeliveryHub_Cozinha].[dbo].[PedidosCozinha] 
WHERE PedidoId = @PedidoId;

-- 4. LOGÍSTICA (A Entrega Final)
-- Agora com o Nome do Motoboy, Veículo e os novos Status (0 a 3)
SELECT 
    '4. LOGÍSTICA' as Etapa, 
    CASE E.[Status] 
        WHEN 0 THEN '0-Criada' 
        WHEN 1 THEN '1-Aguardando' 
        WHEN 2 THEN '2-ACaminho' 
        WHEN 3 THEN '3-Entregue' END as StatusEntrega,
    Ent.Nome as Motoboy,
    Ent.Veiculo,
    E.EnderecoDestino,
    FORMAT(E.CriadoEm, 'HH:mm:ss') as HoraCriacaoEntrega,
    FORMAT(E.SaiuParaEntregaEm, 'HH:mm:ss') as Saida,
    FORMAT(E.EntregueEm, 'HH:mm:ss') as Chegada
FROM [DeliveryHub_Logistica].[dbo].[Entregas] E
LEFT JOIN [DeliveryHub_Logistica].[dbo].[Entregadores] Ent ON E.EntregadorId = Ent.Id
WHERE E.PedidoId = @PedidoId;