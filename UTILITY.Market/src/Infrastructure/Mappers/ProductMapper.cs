using UTILITY.Market.Core.Entities;
using UTILITY.Market.Infrastructure.Models.Data;

namespace UTILITY.Market.Infrastructure.Mappers;

/// <summary>
/// Mapper estático para la entidad Producto.
/// Optimizado para Native AOT.
/// </summary>
public static class ProductMapper
{
    public static Product ToDomain(this ProductoEntity entity)
    {
        return new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Marca = entity.Marca,
            Precio = entity.Precio,
            Stock = entity.Stock
        };
    }

    public static ProductoEntity ToEntity(this Product domain)
    {
        return new ProductoEntity
        {
            ProductoID = domain.ProductoId,
            Nombre = domain.Nombre,
            SKU = domain.SKU,
            Marca = domain.Marca,
            Precio = domain.Precio,
            Stock = domain.Stock
        };
    }
}