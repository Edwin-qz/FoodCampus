using FoodCampus.Core.Repositories;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Mappers;
using FoodCampus.Infrastructure.Models.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Infrastructure.Repositories;

public class RestaurantRepository(string connectionString) : IRestaurantRepository
{
    public async IAsyncEnumerable<Restaurant> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        // Fetch all restaurants
        var restaurants = new List<RestauranteEntity>();
        const string sqlRestaurants = "SELECT [Id], [Nombre], [Especialidad], [Horario de Apertura], [Horario de Cierre] FROM dbo.Restaurante";
        using (var command = new SqlCommand(sqlRestaurants, connection))
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                restaurants.Add(MapToEntity(reader));
            }
        }

        // Fetch all platillos
        var platillos = new List<PlatilloEntity>();
        const string sqlPlatillos = "SELECT [Id], [IdRestaurante], [Nombre], [Descripcion], [Precio] FROM dbo.Platillo";
        using (var command = new SqlCommand(sqlPlatillos, connection))
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                platillos.Add(new PlatilloEntity
                {
                    Id = reader.GetInt32("Id"),
                    IdRestaurante = reader.GetInt32("IdRestaurante"),
                    Nombre = reader.GetString("Nombre"),
                    Descripcion = reader.IsDBNull("Descripcion") ? string.Empty : reader.GetString("Descripcion"),
                    Precio = reader.GetDecimal("Precio")
                });
            }
        }

        // Group platillos by restaurant
        var platilloLookup = platillos.ToLookup(p => p.IdRestaurante);

        foreach (var restaurantEntity in restaurants)
        {
            restaurantEntity.Platillos = platilloLookup[restaurantEntity.Id].ToList();
            yield return restaurantEntity.ToDomain();
        }
    }

    public async Task<Restaurant?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        RestauranteEntity? restaurantEntity = null;
        const string sqlRestaurant = "SELECT [Id], [Nombre], [Especialidad], [Horario de Apertura], [Horario de Cierre] FROM dbo.Restaurante WHERE [Id] = @Id";
        using (var command = new SqlCommand(sqlRestaurant, connection))
        {
            command.Parameters.AddWithValue("@Id", id);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                restaurantEntity = MapToEntity(reader);
            }
        }

        if (restaurantEntity == null) return null;

        // Fetch platillos for this restaurant
        const string sqlPlatillos = "SELECT [Id], [IdRestaurante], [Nombre], [Descripcion], [Precio] FROM dbo.Platillo WHERE [IdRestaurante] = @IdRestaurante";
        using (var command = new SqlCommand(sqlPlatillos, connection))
        {
            command.Parameters.AddWithValue("@IdRestaurante", id);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                restaurantEntity.Platillos.Add(new PlatilloEntity
                {
                    Id = reader.GetInt32("Id"),
                    IdRestaurante = reader.GetInt32("IdRestaurante"),
                    Nombre = reader.GetString("Nombre"),
                    Descripcion = reader.IsDBNull("Descripcion") ? string.Empty : reader.GetString("Descripcion"),
                    Precio = reader.GetDecimal("Precio")
                });
            }
        }

        return restaurantEntity.ToDomain();
    }

    public async Task<int> AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO dbo.Restaurante ([Nombre], [Especialidad], [Horario de Apertura], [Horario de Cierre])
            VALUES (@Nombre, @Especialidad, @Apertura, @Cierre);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Nombre", restaurant.Name);
        command.Parameters.AddWithValue("@Especialidad", restaurant.Specialty);
        command.Parameters.AddWithValue("@Apertura", restaurant.OpeningTime.ToTimeSpan());
        command.Parameters.AddWithValue("@Cierre", restaurant.ClosingTime.ToTimeSpan());

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            UPDATE dbo.Restaurante 
            SET [Nombre] = @Nombre, 
                [Especialidad] = @Especialidad, 
                [Horario de Apertura] = @Apertura, 
                [Horario de Cierre] = @Cierre
            WHERE [Id] = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", restaurant.Id);
        command.Parameters.AddWithValue("@Nombre", restaurant.Name);
        command.Parameters.AddWithValue("@Especialidad", restaurant.Specialty);
        command.Parameters.AddWithValue("@Apertura", restaurant.OpeningTime.ToTimeSpan());
        command.Parameters.AddWithValue("@Cierre", restaurant.ClosingTime.ToTimeSpan());

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        return affected > 0;
    }

    public async Task<int> AddMenuItemAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO dbo.Platillo ([IdRestaurante], [Nombre], [Descripcion], [Precio])
            VALUES (@IdRestaurante, @Nombre, @Descripcion, @Precio);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdRestaurante", menuItem.RestaurantId);
        command.Parameters.AddWithValue("@Nombre", menuItem.Name);
        command.Parameters.AddWithValue("@Descripcion", menuItem.Description);
        command.Parameters.AddWithValue("@Precio", menuItem.Price);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    private static RestauranteEntity MapToEntity(SqlDataReader reader)
    {
        return new RestauranteEntity(
            reader.GetInt32("Id"),
            reader.GetString("Nombre"),
            reader.IsDBNull("Especialidad") ? null : reader.GetString("Especialidad"),
            reader.GetFieldValue<TimeSpan>("Horario de Apertura"),
            reader.GetFieldValue<TimeSpan>("Horario de Cierre")
        );
    }
}
