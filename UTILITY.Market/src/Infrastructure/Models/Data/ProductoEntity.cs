namespace UTILITY.Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo a la tabla dbo.Producto
/// </summary>
public partial class ProductoEntity
{
    public int ProductoID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}