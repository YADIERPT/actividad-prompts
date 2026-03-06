using System.Collections.ObjectModel;

namespace UTILITY.Market.Core.Entities;

/// <summary>
/// Representa una transacción de venta completa.
/// </summary>
public class Sale(string folio)
{
    public int VentaId { get; set; }
    public string Folio { get; } = folio;
    public DateTime FechaVenta { get; init; } = DateTime.Now;
    public VentaEstatus Estatus { get; set; } = VentaEstatus.Pendiente;

    private readonly List<SaleDetail> _detalles = [];
    public ReadOnlyCollection<SaleDetail> Detalles => _detalles.AsReadOnly();

    public int TotalArticulos => _detalles.Sum(d => d.Cantidad);
    public decimal TotalVenta => _detalles.Sum(d => d.TotalDetalle);

    public void AgregarDetalle(Product producto, int cantidad)
    {
        _detalles.Add(new SaleDetail(producto, cantidad));
    }
}