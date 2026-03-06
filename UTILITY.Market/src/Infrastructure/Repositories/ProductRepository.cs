using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Interfaces.Data;
using UTILITY.Market.Core.Repositories;
using UTILITY.Market.Infrastructure.Mappers;
using UTILITY.Market.Infrastructure.Models.Data;

namespace UTILITY.Market.Infrastructure.Repositories;

public class ProductRepository(ISqlConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM dbo.Producto";
        
        var entities = await connection.QueryAsync<ProductoEntity>(new CommandDefinition(sql, cancellationToken: ct));
        
        foreach (var entity in entities)
        {
            yield return entity.ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "SELECT * FROM dbo.Producto WHERE ProductoID = @Id";
        var entity = await connection.QueryFirstOrDefaultAsync<ProductoEntity>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        return entity?.ToDomain();
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        var sql = "SELECT * FROM dbo.Producto WHERE 1=1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(filter.Nombre))
        {
            sql += " AND Nombre LIKE @Nombre";
            parameters.Add("Nombre", $"%{filter.Nombre}%");
        }

        if (filter.PrecioMin.HasValue)
        {
            sql += " AND Precio >= @Min";
            parameters.Add("Min", filter.PrecioMin.Value);
        }

        var entities = await connection.QueryAsync<ProductoEntity>(new CommandDefinition(sql, parameters, cancellationToken: ct));
        foreach (var entity in entities)
        {
            yield return entity.ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sql = @"
            INSERT INTO dbo.Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@Nombre, @SKU, @Marca, @Precio, @Stock);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var entity = product.ToEntity();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, entity, cancellationToken: ct));
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sql = @"
            UPDATE dbo.Producto 
            SET Nombre = @Nombre, Marca = @Marca, Precio = @Precio, Stock = @Stock
            WHERE ProductoID = @ProductoID";

        var entity = product.ToEntity();
        var rows = await connection.ExecuteAsync(new CommandDefinition(sql, entity, cancellationToken: ct));
        return rows > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "UPDATE dbo.Producto SET Stock = @Stock WHERE ProductoID = @Id";
        var rows = await connection.ExecuteAsync(new CommandDefinition(sql, new { Stock = newStock, Id = id }, cancellationToken: ct));
        return rows > 0;
    }
}