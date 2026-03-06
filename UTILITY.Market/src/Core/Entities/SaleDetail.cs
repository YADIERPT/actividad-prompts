namespace UTILITY.Market.Core.Entities;

/// <summary>
/// Representa el detalle individual de una venta.
/// </summary>
public class SaleDetail(Product producto, int cantidad)
{
    public Product Producto { get; } = producto ?? throw new ArgumentNullException(nameof(producto));
    public int Cantidad { get; set; } = cantidad > 0 ? cantidad : throw new ArgumentException("La cantidad debe ser mayor a cero");
    
    // El precio se captura del producto en el momento de la creación
    public decimal PrecioUnitario { get; init; } = producto.Precio;

    public decimal TotalDetalle => PrecioUnitario * Cantidad;
}