namespace AirTaskerClone_API.DTOs;

public record CreateProductDto(
    string ProductName,
    int CategoryId,
    decimal Price,
    int Stock
);

public record UpdateProductDto(
    string ProductName,
    int CategoryId,
    decimal Price,
    int Stock
);

public record ProductResponseDto(
    int ProductId,
    string ProductName,
    int CategoryId,
    string CategoryName,
    decimal Price,
    int Stock,
    DateTime CreatedDate,
    string CreatedBy,
    DateTime? ModifiedDate,
    string? ModifiedBy
);

public record RestockDto(
    int Quantity
);

public record ProductSalesReportDto(
    int ProductId,
    string ProductName,
    int TotalSold,
    decimal Revenue
);