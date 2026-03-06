using FoodCampus.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.Repositories;

/// <summary>
/// Interface for Restaurant Repository.
/// </summary>
public interface IRestaurantRepository
{
    /// <summary>
    /// Gets all restaurants as a stream.
    /// </summary>
    IAsyncEnumerable<Restaurant> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a restaurant by its unique identifier.
    /// </summary>
    Task<Restaurant?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new restaurant to the system.
    /// </summary>
    Task<int> AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing restaurant's information.
    /// </summary>
    Task<bool> UpdateAsync(Restaurant restaurant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a menu item (platillo) to a restaurant.
    /// </summary>
    Task<int> AddMenuItemAsync(MenuItem menuItem, CancellationToken cancellationToken = default);
}
