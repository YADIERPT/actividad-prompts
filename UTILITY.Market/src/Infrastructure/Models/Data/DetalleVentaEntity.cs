namespace UTILITY.Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo a la tabla dbo.DetalleVenta (Detalle de Venta)
/// </summary>
public partial class DetalleVentaEntity
{
    public int DetalleID { get; set; }
    public int VentaID { get; set; }
    public int ProductoID { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal TotalDetalle { get; set; }
}