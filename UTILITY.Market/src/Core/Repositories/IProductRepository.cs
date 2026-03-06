using UTILITY.Market.Core.Entities;

namespace UTILITY.Market.Core.Repositories;

public record ProductFilter(string? Nombre = null, string? Marca = null, decimal? PrecioMin = null, decimal? PrecioMax = null);

/// <summary>
/// Contrato de persistencia para productos.
/// </summary>
public interface IProductRepository
{
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken ct = default);
    Task<int> AddAsync(Product product, CancellationToken ct = default);
    Task<bool> UpdateAsync(Product product, CancellationToken ct = default);
    Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken ct = default);
}