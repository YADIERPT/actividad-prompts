using UTILITY.Market.Core.Entities;

namespace UTILITY.Market.Core.UseCases;

/// <summary>
/// Caso de uso para gestionar alertas de productos con bajo inventario.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Obtiene los productos cuyo stock es menor o igual al umbral especificado.
    /// </summary>
    IAsyncEnumerable<Product> GetLowStockProductsAsync(int threshold);
}
