using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Application.UseCases;

public class GetOrderByIdUseCaseImpl(IOrderRepository repository) : IGetOrderByIdUseCase
{
    public Task<Order?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        return repository.GetByIdAsync(id, cancellationToken);
    }
}
