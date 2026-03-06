using FoodCampus.Domain.Entities;
using System.Collections.Generic;
using System.Threading;

namespace FoodCampus.Core.UseCases;

public interface IGetAllOrdersUseCase
{
    IAsyncEnumerable<Order> ExecuteAsync(CancellationToken cancellationToken = default);
}
