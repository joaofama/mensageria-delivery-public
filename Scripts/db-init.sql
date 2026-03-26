PRINT 'Iniciando criação do banco: DeliveryHub_Pedidos';
:r /tmp/scripts/01_Pedidos.sql
GO

PRINT 'Iniciando criação do banco: DeliveryHub_Pagamentos';
:r /tmp/scripts/02_Pagamentos.sql
GO

PRINT 'Iniciando criação do banco: DeliveryHub_Cozinha';
:r /tmp/scripts/03_Cozinha.sql
GO

PRINT 'Iniciando criação do banco: DeliveryHub_Logistica';
:r /tmp/scripts/04_Logistica.sql
GO

PRINT 'Todos os bancos e tabelas foram criados com sucesso!';