using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Repositories;

namespace UTILITY.Market.Core.UseCases;

public interface ISaleUseCase
{
    Task<int> ProcessSaleAsync(Sale sale, CancellationToken ct = default);
    IAsyncEnumerable<Sale> GetHistoryAsync(DateTime start, DateTime end, CancellationToken ct = default);
}

public class SaleUseCase(ISaleRepository saleRepository, IProductRepository productRepository) : ISaleUseCase
{
    public async Task<int> ProcessSaleAsync(Sale sale, CancellationToken ct = default)
    {
        if (sale.Detalles.Count == 0)
            throw new InvalidOperationException("No se puede procesar una venta sin artículos.");

        // Regla de Negocio: Validar Stock antes de vender
        foreach (var detail in sale.Detalles)
        {
            var product = await productRepository.GetByIdAsync(detail.Producto.ProductoId, ct);
            if (product == null || product.Stock < detail.Cantidad)
            {
                throw new InvalidOperationException($"Stock insuficiente para el producto: {detail.Producto.Nombre}");
            }

            // Descontar Stock
            await productRepository.UpdateStockAsync(product.ProductoId, product.Stock - detail.Cantidad, ct);
        }

        return await saleRepository.AddAsync(sale, ct);
    }

    public IAsyncEnumerable<Sale> GetHistoryAsync(DateTime start, DateTime end, CancellationToken ct = default)
        => saleRepository.GetByDateRangeAsync(start, end, ct);
}