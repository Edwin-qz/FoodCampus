using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

public interface IGetOrderByIdUseCase
{
    Task<Order?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
