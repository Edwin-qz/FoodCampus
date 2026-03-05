using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Application.UseCases;

/// <summary>
/// Implementation of ICreateOrderUseCase.
/// </summary>
public class CreateOrderUseCaseImpl(IOrderRepository repository) : ICreateOrderUseCase
{
    private readonly IOrderRepository _repository = repository;

    /// <inheritdoc />
    public async Task<int> ExecuteAsync(Order order, CancellationToken cancellationToken = default)
    {
        return await _repository.AddAsync(order, cancellationToken);
    }
}
