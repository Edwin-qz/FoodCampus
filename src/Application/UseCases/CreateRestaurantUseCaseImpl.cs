using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Application.UseCases;

/// <summary>
/// Implementation of ICreateRestaurantUseCase.
/// </summary>
public class CreateRestaurantUseCaseImpl(IRestaurantRepository repository) : ICreateRestaurantUseCase
{
    private readonly IRestaurantRepository _repository = repository;

    /// <inheritdoc />
    public async Task<int> ExecuteAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        return await _repository.AddAsync(restaurant, cancellationToken);
    }
}
