using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Repositories;

namespace UTILITY.Market.Core.UseCases;

public interface IProductUseCase
{
    IAsyncEnumerable<Product> ListAllAsync(CancellationToken ct = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> RegisterProductAsync(Product product, CancellationToken ct = default);
    Task<bool> UpdateInventoryAsync(int productId, int quantity, CancellationToken ct = default);
}

public class ProductUseCase(IProductRepository repository) : IProductUseCase
{
    public IAsyncEnumerable<Product> ListAllAsync(CancellationToken ct = default) 
        => repository.GetAllAsync(ct);

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
        => repository.GetByIdAsync(id, ct);

    public async Task<int> RegisterProductAsync(Product product, CancellationToken ct = default)
    {
        // Regla de Negocio: Validar que el SKU no sea nulo
        if (string.IsNullOrWhiteSpace(product.SKU))
            throw new ArgumentException("El SKU es obligatorio.");

        return await repository.AddAsync(product, ct);
    }

    public async Task<bool> UpdateInventoryAsync(int productId, int quantity, CancellationToken ct = default)
    {
        var product = await repository.GetByIdAsync(productId, ct);
        if (product == null) return false;

        product.Stock = quantity; // La entidad valida que no sea negativo
        return await repository.UpdateAsync(product, ct);
    }
}