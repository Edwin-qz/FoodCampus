using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Core.UseCases;

public interface IAddMenuItemUseCase
{
    Task<int> ExecuteAsync(MenuItem menuItem, CancellationToken cancellationToken = default);
}
