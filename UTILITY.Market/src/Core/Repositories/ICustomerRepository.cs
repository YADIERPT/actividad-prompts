using UTILITY.Market.Core.Entities;

namespace UTILITY.Market.Core.Repositories;

/// <summary>
/// Contrato para la persistencia de clientes.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Busca un cliente por su dirección de correo electrónico.
    /// </summary>
    Task<Customer?> GetByEmailAsync(string email);

    /// <summary>
    /// Registra un nuevo cliente en el sistema.
    /// </summary>
    Task<int> AddAsync(Customer customer);
}
