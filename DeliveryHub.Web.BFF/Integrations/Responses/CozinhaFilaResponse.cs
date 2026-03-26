namespace DeliveryHub.Web.BFF.Integrations.Responses
{
    // DTO para o item individual
    public record CozinhaItemResponse(string Nome, int Quantidade);

    // DTO principal da fila
    public record CozinhaFilaResponse(
        Guid PedidoId,
        string Cliente,
        string Endereco, // Adicionado para caso o cozinheiro precise ver o destino
        string Status,
        DateTime RecebidoEm,
        List<CozinhaItemResponse> Itens // Agora com detalhes
    );
}