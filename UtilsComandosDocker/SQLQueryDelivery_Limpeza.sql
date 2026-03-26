-- 1. Limpar Pedidos e Cozinha
USE DeliveryHub_Pedidos; DELETE FROM PedidoItens; DELETE FROM Pedidos;
USE DeliveryHub_Cozinha; DELETE FROM ItensPedidoCozinha; DELETE FROM PedidosCozinha;

-- 2. Limpar Pagamentos
USE DeliveryHub_Pagamentos; DELETE FROM PagamentoItems; DELETE FROM Pagamentos;

-- 3. Resetar Logística
USE DeliveryHub_Logistica;
DELETE FROM Entregas; -- Apaga as entregas antigas
UPDATE Entregadores SET Status = 1; -- 1: Disponível (Volta todo mundo para a fila)