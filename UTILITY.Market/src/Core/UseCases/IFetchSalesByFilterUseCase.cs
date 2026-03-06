using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Repositories;

namespace UTILITY.Market.Core.UseCases;

/// <summary>
/// Caso de uso para realizar búsquedas avanzadas de ventas.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Obtiene una lista de ventas que cumplen con los criterios de filtro especificados.
    /// </summary>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default);
}
