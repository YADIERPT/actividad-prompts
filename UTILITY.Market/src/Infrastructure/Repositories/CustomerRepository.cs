using System.Data;
using Microsoft.Data.SqlClient;
using UTILITY.Market.Core.Entities;
using UTILITY.Market.Core.Interfaces.Data;
using UTILITY.Market.Core.Repositories;

namespace UTILITY.Market.Infrastructure.Repositories;

/// <summary>
/// Implementación de persistencia para Clientes usando SqlDataReader (AOT Friendly).
/// </summary>
public class CustomerRepository(ISqlConnectionFactory connectionFactory) : ICustomerRepository
{
    public async Task<Customer?> GetByEmailAsync(string email)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string query = "SELECT CustomerId, FullName, Email, IsActive FROM dbo.Cliente WHERE Email = @Email";
        
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Email", email);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Customer(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetBoolean(3)
            );
        }

        return null;
    }

    public async Task<int> AddAsync(Customer customer)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync();
        const string query = @"
            INSERT INTO dbo.Cliente (FullName, Email, IsActive) 
            VALUES (@FullName, @Email, @IsActive);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@IsActive", customer.IsActive);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }
}
