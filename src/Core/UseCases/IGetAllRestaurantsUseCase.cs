using FoodCampus.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Core.UseCases;

public interface IGetAllRestaurantsUseCase
{
    IAsyncEnumerable<Restaurant> ExecuteAsync(CancellationToken cancellationToken = default);
}
