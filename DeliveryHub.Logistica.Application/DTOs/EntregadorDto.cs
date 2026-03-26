namespace DeliveryHub.Logistica.Application.DTOs;

public record EntregadorDto(
    Guid Id,
    string Nome,
    string Veiculo,
    decimal? Latitude,
    decimal? Longitude
);