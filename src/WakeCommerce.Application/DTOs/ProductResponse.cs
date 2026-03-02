namespace WakeCommerce.Application.DTOs;

public record ProductResponse(
    int Id,
    string Name,
    int Stock,
    decimal Value,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
