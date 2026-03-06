using System.Data;

namespace UTILITY.Market.Core.Interfaces.Data;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface ISqlConnectionFactory
{
    /// <summary>
    /// Crea y abre una nueva conexión de forma asíncrona.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default);
}