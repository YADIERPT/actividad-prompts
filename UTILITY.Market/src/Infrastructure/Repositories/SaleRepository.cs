using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Interfaces.Data;
using UTILITY.Market.Core.Repositories;
using UTILITY.Market.Infrastructure.Mappers;
using UTILITY.Market.Infrastructure.Models.Data;

namespace UTILITY.Market.Infrastructure.Repositories;

public class SaleRepository(ISqlConnectionFactory connectionFactory) : ISaleRepository
{
    public async Task<int> AddAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenta = @"
                INSERT INTO dbo.Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@Folio, @FechaVenta, @TotalArticulos, @TotalVenta, @Estatus);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var ventaEntity = sale.ToEntity();
            var ventaId = await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(sqlVenta, ventaEntity, transaction, cancellationToken: ct));

            const string sqlDetalle = @"
                INSERT INTO dbo.DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad, @TotalDetalle);";

            foreach (var detail in sale.Detalles)
            {
                var detailEntity = detail.ToEntity(ventaId, detail.Producto.ProductoId);
                await connection.ExecuteAsync(
                    new CommandDefinition(sqlDetalle, detailEntity, transaction, cancellationToken: ct));
            }

            transaction.Commit();
            return ventaId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<Sale?> GetByFolioAsync(string folio, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        
        const string sql = @"
            SELECT * FROM dbo.Venta WHERE Folio = @Folio;
            SELECT dv.* FROM dbo.DetalleVenta dv 
            INNER JOIN dbo.Venta v ON dv.VentaID = v.VentaID 
            WHERE v.Folio = @Folio;
            SELECT p.* FROM dbo.Producto p
            WHERE p.ProductoID IN (
                SELECT dv.ProductoID FROM dbo.DetalleVenta dv 
                INNER JOIN dbo.Venta v ON dv.VentaID = v.VentaID 
                WHERE v.Folio = @Folio
            );";

        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(sql, new { Folio = folio }, cancellationToken: ct));
        
        var ventaEntity = await multi.ReadFirstOrDefaultAsync<VentaEntity>();
        if (ventaEntity == null) return null;

        var detallesEntities = (await multi.ReadAsync<DetalleVentaEntity>()).ToList();
        var productosEntities = (await multi.ReadAsync<ProductoEntity>()).ToList();
        
        var productosDomain = productosEntities.Select(p => p.ToDomain()).ToList();

        return ventaEntity.ToDomain(detallesEntities, productosDomain);
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sqlVenta = "SELECT * FROM dbo.Venta WHERE VentaID = @Id";
        var entity = await connection.QueryFirstOrDefaultAsync<VentaEntity>(new CommandDefinition(sqlVenta, new { Id = id }, cancellationToken: ct));
        
        if (entity == null) return null;
        return entity.ToDomain([], []); 
    }

    public async IAsyncEnumerable<Sale> GetByDateRangeAsync(DateTime start, DateTime end, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "SELECT * FROM dbo.Venta WHERE FechaVenta BETWEEN @Start AND @End ORDER BY FechaVenta DESC";
        
        var sales = await connection.QueryAsync<VentaEntity>(new CommandDefinition(sql, new { Start = start, End = end }, cancellationToken: ct));

        foreach (var sale in sales)
        {
            yield return sale.ToDomain([], []);
        }
    }
}