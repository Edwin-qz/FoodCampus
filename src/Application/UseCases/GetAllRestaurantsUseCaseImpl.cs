using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Application.UseCases;

public class GetAllRestaurantsUseCaseImpl(IRestaurantRepository repository) : IGetAllRestaurantsUseCase
{
    public IAsyncEnumerable<Restaurant> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(cancellationToken);
    }
}
