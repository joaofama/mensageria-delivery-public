namespace DeliveryHub.Web.BFF.Integrations.Responses;

public record PedidoResponse(
    Guid Id,
    string ClienteNome,
    decimal ValorTotal,
    int StatusId,        
    string StatusNome,  
    DateTime CriadoEm
);