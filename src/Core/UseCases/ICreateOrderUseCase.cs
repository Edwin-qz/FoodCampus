using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

/// <summary>
/// Use Case Interface for Creating a New Order.
/// </summary>
public interface ICreateOrderUseCase
{
    /// <summary>
    /// Executes the order creation logic.
    /// </summary>
    /// <param name="order">The order to be created.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ID of the newly created order.</returns>
    Task<int> ExecuteAsync(Order order, CancellationToken cancellationToken = default);
}
