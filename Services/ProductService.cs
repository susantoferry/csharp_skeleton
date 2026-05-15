using AirTaskerClone_API.DTOs;
using AirTaskerClone_API.Interfaces;
using AirTaskerClone_API.Const;

namespace AirTaskerClone_API.Services;
    
public class ProductService
{
    private readonly IDapperService _dapper;

    public ProductService(IDapperService dapper) => _dapper = dapper;

    // Reads

    public Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        => _dapper.QueryAsync<ProductResponseDto>(
            "SELECT Id, Name, Category, Price, Stock, CreatedAt FROM Products ORDER BY Id");


    public Task<ProductResponseDto?> GetProductByIdAsync(int id)
        => _dapper.QueryFirstOrDefaultAsync<ProductResponseDto>(
            "SELECT Id, Name, Category, Price, Stock, CreatedAt FROM Products WHERE Id = @Id",
            new { Id = id });

    public Task<IEnumerable<ProductResponseDto>> GetByCategoryAsync(int categoryId)
        => _dapper.QueryAsync<ProductResponseDto>(
            "SELECT Id, Name, Category, Price, Stock, CreatedAt FROM Products WHERE Category = @Category",
            new { CategoryId = categoryId });

    public Task<IEnumerable<ProductResponseDto>> SearchProductAsync(string keyword)
        => _dapper.QueryAsync<ProductResponseDto>(
            "SELECT Id, Name, Category, Price, Stock, CreatedAt FROM Products WHERE Name LIKE @kw",
            new { kw = $"%{keyword}%" });

    // ── Stored procs ─────────────────────────────────────────────────────

    public Task<IEnumerable<ProductResponseDto>> GetLowStockAsync(int threshold)
        => _dapper.StoredProcAsync<ProductResponseDto>(
            "sp_GetLowStockProducts", new { Threshold = threshold });

    public Task<IEnumerable<ProductSalesReportDto>> GetSalesReportAsync(int topN)
        => _dapper.StoredProcAsync<ProductSalesReportDto>(
            "sp_GetSalesReport", new { TopN = topN });

    // ── Writes ───────────────────────────────────────────────────────────

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto)
    {
        var id = await _dapper.ExecuteScalarAsync<int>(
            """
            INSERT INTO Products (Name, Category, Price, Stock, CreatedAt)
            VALUES (@Name, @Category, @Price, @Stock, GETUTCDATE());
            SELECT SCOPE_IDENTITY();
            """,
            new { dto.ProductName, dto.CategoryId, dto.Price, dto.Stock });

        return (await GetProductByIdAsync(id))!;
    }

    public async Task<ProductResponseDto?> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var rows = await _dapper.ExecuteAsync(
            """
            UPDATE Products
               SET Name = @Name, Category = @Category,
                   Price = @Price, Stock = @Stock
             WHERE Id = @Id
            """,
            new { dto.ProductName, dto.CategoryId, dto.Price, dto.Stock, Id = id });

        return rows == 0 ? null : await GetProductByIdAsync(id);
    }

    public async Task<bool> DeleteProductAsync(int id)
        => await _dapper.ExecuteAsync(
               "DELETE FROM Products WHERE Id = @Id", new { Id = id }) > 0;

    public Task RestockProductAsync(int id, int qty)
        => _dapper.StoredProcAsync<object>(StoredProcedures.Product.sp_RestockProduct, new 
        { 
            ProductId = id, 
            Quantity = qty 
        });
}