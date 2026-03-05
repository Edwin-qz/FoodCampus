using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Use Case Interface for Creating a New Restaurant.
/// </summary>
public interface ICreateRestaurantUseCase
{
    /// <summary>
    /// Executes the restaurant creation logic.
    /// </summary>
    /// <param name="restaurant">The restaurant to be created.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ID of the newly created restaurant.</returns>
    Task<int> ExecuteAsync(Restaurant restaurant, CancellationToken cancellationToken = default);
}
