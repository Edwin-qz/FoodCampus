using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models.Data;
using System.Linq;

namespace FoodCampus.Infrastructure.Mappers;

/// <summary>
/// Static Mapper for Order between Domain and Infrastructure.
/// </summary>
public static class OrderMapper
{
    public static Order ToDomain(this PedidoEntity entity)
    {
        return new Order(
            entity.IdPedido,
            entity.IdUsuario,
            entity.FechaHora,
            entity.CostoDeEnvio
        );
    }

    public static PedidoEntity ToEntity(this Order domain)
    {
        return new PedidoEntity(
            domain.Id,
            domain.UserId,
            domain.OrderDate,
            domain.ShippingCost
        );
    }
}
