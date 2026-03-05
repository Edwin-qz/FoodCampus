using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models.Data;
using System;

namespace FoodCampus.Infrastructure.Mappers;

/// <summary>
/// Static Mapper for Restaurant between Domain and Infrastructure.
/// </summary>
public static class RestaurantMapper
{
    public static Restaurant ToDomain(this RestauranteEntity entity)
    {
        return new Restaurant(
            entity.Id,
            entity.Nombre,
            entity.Especialidad ?? string.Empty,
            TimeOnly.FromTimeSpan(entity.HorarioDeApertura),
            TimeOnly.FromTimeSpan(entity.HorarioDeCierre)
        );
    }

    public static RestauranteEntity ToEntity(this Restaurant domain)
    {
        return new RestauranteEntity(
            domain.Id,
            domain.Name,
            domain.Specialty,
            domain.OpeningTime.ToTimeSpan(),
            domain.ClosingTime.ToTimeSpan()
        );
    }
}
