using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Application.UseCases;

public class AddMenuItemUseCaseImpl(IRestaurantRepository repository) : IAddMenuItemUseCase
{
    public async Task<int> ExecuteAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        return await repository.AddMenuItemAsync(menuItem, cancellationToken);
    }
}
