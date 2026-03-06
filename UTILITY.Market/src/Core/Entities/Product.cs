namespace UTILITY.Market.Core.Entities;

/// <summary>
/// Representa un producto en el dominio del sistema.
/// </summary>
public class Product(int productoId, string nombre, string sku)
{
    public int ProductoId { get; } = productoId;
    public string Nombre { get; set; } = nombre;
    public string SKU { get; } = sku;
    public string Marca { get; set; } = string.Empty;

    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El precio no puede ser negativo") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El stock no puede ser negativo") : value;
    }
}