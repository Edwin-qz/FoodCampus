using FoodCampus.Core.Repositories;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Mappers;
using FoodCampus.Infrastructure.Models.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace FoodCampus.Infrastructure.Repositories;

public class OrderRepository(string connectionString) : IOrderRepository
{
    public async IAsyncEnumerable<Order> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT [Id Pedido], [Id Usuario], [FechaHora], [Costo de Envio] FROM dbo.Pedido";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapToOrderEntity(reader);
            yield return entity.ToDomain();
        }
    }

    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sqlOrder = "SELECT [Id Pedido], [Id Usuario], [FechaHora], [Costo de Envio] FROM dbo.Pedido WHERE [Id Pedido] = @Id";
        using var cmdOrder = new SqlCommand(sqlOrder, connection);
        cmdOrder.Parameters.AddWithValue("@Id", id);

        using var readerOrder = await cmdOrder.ExecuteReaderAsync(cancellationToken);
        if (!await readerOrder.ReadAsync(cancellationToken)) return null;

        var order = MapToOrderEntity(readerOrder).ToDomain();
        await readerOrder.CloseAsync();

        // Load Details
        const string sqlDetails = "SELECT [Id Detalle], [Id Pedido], [Id Platillo], [Cantidad], [Subtotal] FROM dbo.[Detalle de Pedido] WHERE [Id Pedido] = @OrderId";
        using var cmdDetails = new SqlCommand(sqlDetails, connection);
        cmdDetails.Parameters.AddWithValue("@OrderId", id);

        using var readerDetails = await cmdDetails.ExecuteReaderAsync(cancellationToken);
        while (await readerDetails.ReadAsync(cancellationToken))
        {
            var detailEntity = MapToDetailEntity(readerDetails);
            order.Details.Add(detailEntity.ToDomain());
        }

        return order;
    }

    public async Task<int> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlOrder = @"
                INSERT INTO dbo.Pedido ([Id Usuario], [FechaHora], [Costo de Envio])
                VALUES (@UserId, @Date, @Shipping);
                SELECT SCOPE_IDENTITY();";

            using var cmdOrder = new SqlCommand(sqlOrder, connection, transaction);
            cmdOrder.Parameters.AddWithValue("@UserId", order.UserId);
            cmdOrder.Parameters.AddWithValue("@Date", order.OrderDate);
            cmdOrder.Parameters.AddWithValue("@Shipping", order.ShippingCost);

            var orderId = Convert.ToInt32(await cmdOrder.ExecuteScalarAsync(cancellationToken));

            const string sqlDetail = @"
                INSERT INTO dbo.[Detalle de Pedido] ([Id Pedido], [Id Platillo], [Cantidad], [Subtotal])
                VALUES (@OrderId, @DishId, @Qty, @Subtotal);";

            foreach (var detail in order.Details)
            {
                using var cmdDetail = new SqlCommand(sqlDetail, connection, transaction);
                cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                cmdDetail.Parameters.AddWithValue("@DishId", detail.DishId);
                cmdDetail.Parameters.AddWithValue("@Qty", detail.Quantity);
                cmdDetail.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return orderId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            UPDATE dbo.Pedido 
            SET [Id Usuario] = @UserId, 
                [FechaHora] = @Date, 
                [Costo de Envio] = @Shipping
            WHERE [Id Pedido] = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", order.Id);
        command.Parameters.AddWithValue("@UserId", order.UserId);
        command.Parameters.AddWithValue("@Date", order.OrderDate);
        command.Parameters.AddWithValue("@Shipping", order.ShippingCost);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        return affected > 0;
    }

    private static PedidoEntity MapToOrderEntity(SqlDataReader reader)
    {
        return new PedidoEntity(
            reader.GetInt32("Id Pedido"),
            reader.GetInt32("Id Usuario"),
            reader.GetDateTime("FechaHora"),
            reader.GetDecimal("Costo de Envio")
        );
    }

    private static DetallePedidoEntity MapToDetailEntity(SqlDataReader reader)
    {
        return new DetallePedidoEntity(
            reader.GetInt32("Id Detalle"),
            reader.GetInt32("Id Pedido"),
            reader.GetInt32("Id Platillo"),
            reader.GetInt32("Cantidad"),
            reader.GetDecimal("Subtotal")
        );
    }
}
