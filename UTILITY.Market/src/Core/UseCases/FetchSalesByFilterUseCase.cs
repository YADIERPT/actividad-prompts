using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Repositories;

namespace UTILITY.Market.Core.UseCases;

/// <summary>
/// Implementación del caso de uso de consulta de ventas por filtro.
/// </summary>
public class FetchSalesByFilterUseCase(ISaleRepository saleRepository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default)
    {
        // Si no se especifican fechas, usamos valores por defecto (ej. hoy)
        var start = filter.StartDate ?? DateTime.Today;
        var end = filter.EndDate ?? DateTime.Now;

        return saleRepository.GetByDateRangeAsync(start, end, ct);
    }
}
