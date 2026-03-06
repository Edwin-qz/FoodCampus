using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models.Data;
using System;
using System.Linq;

namespace FoodCampus.Infrastructure.Mappers;

/// <summary>
/// Static Mapper for Restaurant between Domain and Infrastructure.
/// </summary>
public static class RestaurantMapper
{
    public static Restaurant ToDomain(this RestauranteEntity entity)
    {
        var restaurant = new Restaurant(
            entity.Id,
            entity.Nombre,
            entity.Especialidad ?? string.Empty,
            TimeOnly.FromTimeSpan(entity.HorarioDeApertura),
            TimeOnly.FromTimeSpan(entity.HorarioDeCierre)
        );

        if (entity.Platillos != null)
        {
            restaurant.Menu = entity.Platillos.Select(p => p.ToDomain()).ToList();
        }

        return restaurant;
    }

    public static RestauranteEntity ToEntity(this Restaurant domain)
    {
        var entity = new RestauranteEntity(
            domain.Id,
            domain.Name,
            domain.Specialty,
            domain.OpeningTime.ToTimeSpan(),
            domain.ClosingTime.ToTimeSpan()
        );

        if (domain.Menu != null)
        {
            entity.Platillos = domain.Menu.Select(m => m.ToEntity()).ToList();
        }

        return entity;
    }

    public static MenuItem ToDomain(this PlatilloEntity entity)
    {
        return new MenuItem
        {
            Id = entity.Id,
            RestaurantId = entity.IdRestaurante,
            Name = entity.Nombre,
            Description = entity.Descripcion,
            Price = entity.Precio
        };
    }

    public static PlatilloEntity ToEntity(this MenuItem domain)
    {
        return new PlatilloEntity
        {
            Id = domain.Id,
            IdRestaurante = domain.RestaurantId,
            Nombre = domain.Name,
            Descripcion = domain.Description,
            Precio = domain.Price
        };
    }
}
