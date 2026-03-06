namespace UTILITY.Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo a la tabla dbo.Venta
/// </summary>
public partial class VentaEntity
{
    public int VentaID { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime FechaVenta { get; set; }
    public int TotalArticulos { get; set; }
    public decimal TotalVenta { get; set; }
    public byte Estatus { get; set; }
}