using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using UTILITY.Market.Core.Interfaces.Data;

namespace UTILITY.Market.Infrastructure.Data;

public class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no se encuentra en la configuración.");

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}