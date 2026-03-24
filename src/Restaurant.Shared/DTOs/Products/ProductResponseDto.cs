namespace Restaurant.Shared.DTOs.Products;

public record ProductResponseDto(
    uint Id, 
    string Code, 
    string Name, 
    int Stock, 
    decimal Price, 
    uint CategoryId, 
    string CategoryName
);
