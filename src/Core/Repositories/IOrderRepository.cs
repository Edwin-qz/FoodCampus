using FoodCampus.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.Repositories;

/// <summary>
/// Interface for Order (Pedido) Repository.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Gets all orders as a stream.
    /// </summary>
    IAsyncEnumerable<Order> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an order by its unique identifier, including details.
    /// </summary>
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new order with its details.
    /// </summary>
    Task<int> AddAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing order.
    /// </summary>
    Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken = default);
}
