using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Repositories;

namespace UTILITY.Market.Core.UseCases;

/// <summary>
/// Implementación del caso de uso para alertas de inventario crítico.
/// </summary>
public class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    public async IAsyncEnumerable<Product> GetLowStockProductsAsync(int threshold)
    {
        await foreach (var product in productRepository.GetAllAsync())
        {
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
