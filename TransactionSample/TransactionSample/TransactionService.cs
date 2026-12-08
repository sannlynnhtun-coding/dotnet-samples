using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Threading.Tasks;

namespace TransactionSample;

public static class TransactionService
{
    public static async Task AdoNetTransactionAsync(string connectionString)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var cmd1 = new SqlCommand(
                "INSERT INTO Orders (CustomerId, OrderDate) VALUES (@CustomerId, @OrderDate); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                connection, (SqlTransaction)transaction);

            cmd1.Parameters.AddWithValue("@CustomerId", 1);
            cmd1.Parameters.AddWithValue("@OrderDate", DateTime.UtcNow);

            var orderId = (int)(await cmd1.ExecuteScalarAsync() ?? 0);

            await using var cmd2 = new SqlCommand(
                "INSERT INTO OrderDetails (OrderId, ProductId, Quantity) VALUES (@OrderId, @ProductId, @Quantity)",
                connection, (SqlTransaction)transaction);

            cmd2.Parameters.AddWithValue("@OrderId", orderId);
            cmd2.Parameters.AddWithValue("@ProductId", 101);
            cmd2.Parameters.AddWithValue("@Quantity", 2);

            await cmd2.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public static async Task DapperTransactionAsync(string connectionString)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            var orderId = await connection.QuerySingleAsync<int>(
                @"INSERT INTO Orders (CustomerId, OrderDate) 
                  VALUES (@CustomerId, @OrderDate);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new { CustomerId = 1, OrderDate = DateTime.UtcNow },
                transaction);

            await connection.ExecuteAsync(
                @"INSERT INTO OrderDetails (OrderId, ProductId, Quantity) 
                  VALUES (@OrderId, @ProductId, @Quantity)",
                new { OrderId = orderId, ProductId = 101, Quantity = 2 },
                transaction);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public static async Task EfCoreTransactionAsync(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var context = new AppDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                CustomerId = 1,
                OrderDate = DateTime.UtcNow
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();

            context.OrderDetails.Add(new OrderDetail
            {
                OrderId = order.Id,
                ProductId = 101,
                Quantity = 2
            });
            await context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
