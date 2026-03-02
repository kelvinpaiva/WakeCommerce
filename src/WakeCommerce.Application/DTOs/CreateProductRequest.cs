namespace WakeCommerce.Application.DTOs;

public record CreateProductRequest(string Name, int Stock, decimal Value);
