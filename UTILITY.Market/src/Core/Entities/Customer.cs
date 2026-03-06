using System.Text.RegularExpressions;

namespace UTILITY.Market.Core.Entities;

/// <summary>
/// Representa un cliente en el sistema.
/// </summary>
public class Customer(int customerId, string fullName, string email, bool isActive = true)
{
    public int CustomerId { get; } = customerId;
    public string FullName { get; set; } = fullName;
    public bool IsActive { get; set; } = isActive;

    public string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("El formato del email no es válido.");
            }
            field = value;
        }
    } = email;
}
