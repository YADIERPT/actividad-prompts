namespace UTILITY.Market.Core.Repositories;

/// <summary>
/// Filtro para consultar ventas en un periodo determinado.
/// </summary>
public record SaleFilter(DateTime? StartDate = null, DateTime? EndDate = null);
