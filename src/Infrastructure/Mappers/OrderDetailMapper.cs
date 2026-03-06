using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models.Data;

namespace FoodCampus.Infrastructure.Mappers;

/// <summary>
/// Static Mapper for OrderDetail between Domain and Infrastructure.
/// </summary>
public static class OrderDetailMapper
{
    public static OrderDetail ToDomain(this DetallePedidoEntity entity)
    {
        return new OrderDetail(
            entity.IdDetalle,
            entity.IdPedido,
            entity.IdPlatillo,
            entity.NombrePlatillo,
            entity.Cantidad,
            entity.Subtotal
        );
    }

    public static DetallePedidoEntity ToEntity(this OrderDetail domain)
    {
        return new DetallePedidoEntity(
            domain.Id,
            domain.OrderId,
            domain.DishId,
            domain.DishName,
            domain.Quantity,
            domain.Subtotal
        );
    }
}
