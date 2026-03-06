using UTILITY.Market.Core.Entities;

namespace UTILITY.Market.Core.Repositories;

/// <summary>
/// Contrato de persistencia para ventas y transacciones.
/// </summary>
public interface ISaleRepository
{
    Task<Sale?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Sale?> GetByFolioAsync(string folio, CancellationToken ct = default);
    IAsyncEnumerable<Sale> GetByDateRangeAsync(DateTime start, DateTime end, CancellationToken ct = default);
    
    /// <summary>
    /// Registra una venta completa con sus detalles en una transacción.
    /// </summary>
    Task<int> AddAsync(Sale sale, CancellationToken ct = default);
}