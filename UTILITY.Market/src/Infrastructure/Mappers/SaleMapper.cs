using System.Collections.Generic;
using System.Linq;
using UTILITY.Market.Core.Entities;
using UTILITY.Market.Infrastructure.Models.Data;

namespace UTILITY.Market.Infrastructure.Mappers;

/// <summary>
/// Mapper estático para la entidad Venta y sus detalles.
/// Realiza mapeo profundo (Deep Mapping).
/// </summary>
public static class SaleMapper
{
    public static Sale ToDomain(this VentaEntity entity, IEnumerable<DetalleVentaEntity> detalles, IEnumerable<Product> productos)
    {
        var domain = new Sale(entity.Folio)
        {
            VentaId = entity.VentaID,
            FechaVenta = entity.FechaVenta,
            Estatus = (VentaEstatus)entity.Estatus
        };

        foreach (var detailEntity in detalles)
        {
            var product = productos.FirstOrDefault(p => p.ProductoId == detailEntity.ProductoID);
            if (product != null)
            {
                domain.AgregarDetalle(product, detailEntity.Cantidad);
            }
        }

        return domain;
    }

    public static VentaEntity ToEntity(this Sale domain)
    {
        return new VentaEntity
        {
            VentaID = domain.VentaId,
            Folio = domain.Folio,
            FechaVenta = domain.FechaVenta,
            Estatus = (byte)domain.Estatus,
            TotalArticulos = domain.TotalArticulos,
            TotalVenta = domain.TotalVenta
        };
    }

    public static DetalleVentaEntity ToEntity(this SaleDetail domain, int ventaId, int productoId)
    {
        return new DetalleVentaEntity
        {
            VentaID = ventaId,
            ProductoID = productoId,
            PrecioUnitario = domain.PrecioUnitario,
            Cantidad = domain.Cantidad,
            TotalDetalle = domain.TotalDetalle
        };
    }
}