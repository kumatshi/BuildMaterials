using Npgsql;
using BuildMaterials.Models;

namespace BuildMaterials.Services;

public static class OrderRepository
{
    public static async Task<List<OrderEntity>> GetAllOrdersAsync()
    {
        const string sql = """
            SELECT o.id, o.order_number, o.order_date, o.delivery_date,
                   COALESCE(pp.address, ''), o.client_full_name, COALESCE(o.pickup_code, ''), o.status,
                   o.pickup_point_id
            FROM orders o
            LEFT JOIN pickup_points pp ON pp.id = o.pickup_point_id
            ORDER BY o.order_number
            """;

        var orders = new List<OrderEntity>();
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            orders.Add(new OrderEntity
            {
                Id = reader.GetInt32(0),
                Number = reader.GetInt32(1),
                CreatedDate = reader.GetDateTime(2),
                PickupDeadline = reader.GetDateTime(3),
                PickupAddressText = reader.GetString(4),
                CustomerName = reader.GetString(5),
                AccessCode = reader.GetString(6),
                OrderStatus = reader.GetString(7),
                PickupLocationId = reader.IsDBNull(8) ? null : reader.GetInt32(8)
            });
        }

        foreach (var order in orders)
        {
            order.OrderLines = await GetOrderLinesAsync(order.Id);
            order.ItemsSummary = string.Join(", ",
                order.OrderLines.Select(line => $"{line.ProductCode} x{line.Quantity}"));
        }

        return orders;
    }

    public static async Task<List<PickupLocation>> GetAllPickupLocationsAsync()
    {
        var locations = new List<PickupLocation>();
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("SELECT id, address FROM pickup_points ORDER BY id", connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            locations.Add(new PickupLocation { Id = reader.GetInt32(0), FullAddress = reader.GetString(1) });
        return locations;
    }

    public static async Task SaveOrderAsync(OrderEntity order)
    {
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            if (order.Id == 0)
            {
                const string insertSql = """
                    INSERT INTO orders (order_number, order_date, delivery_date, pickup_point_id,
                        client_full_name, pickup_code, status)
                    VALUES (@num, @created, @deadline, @location, @customer, @code, @status)
                    RETURNING id
                    """;
                await using var command = new NpgsqlCommand(insertSql, connection, transaction);
                AddOrderParameters(command, order);
                order.Id = Convert.ToInt32(await command.ExecuteScalarAsync());
            }
            else
            {
                const string updateSql = """
                    UPDATE orders SET order_number=@num, order_date=@created, delivery_date=@deadline,
                        pickup_point_id=@location, client_full_name=@customer, pickup_code=@code, status=@status
                    WHERE id=@id
                    """;
                await using var command = new NpgsqlCommand(updateSql, connection, transaction);
                command.Parameters.AddWithValue("id", order.Id);
                AddOrderParameters(command, order);
                await command.ExecuteNonQueryAsync();

                await using var deleteCmd = new NpgsqlCommand("DELETE FROM order_items WHERE order_id=@id", connection, transaction);
                deleteCmd.Parameters.AddWithValue("id", order.Id);
                await deleteCmd.ExecuteNonQueryAsync();
            }

            foreach (var line in order.OrderLines)
            {
                await using var lineCmd = new NpgsqlCommand(
                    "INSERT INTO order_items (order_id, product_id, quantity) VALUES (@oid, @pid, @qty)",
                    connection, transaction);
                lineCmd.Parameters.AddWithValue("oid", order.Id);
                lineCmd.Parameters.AddWithValue("pid", line.ProductRefId);
                lineCmd.Parameters.AddWithValue("qty", line.Quantity);
                await lineCmd.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public static async Task DeleteOrderAsync(int id)
    {
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("DELETE FROM orders WHERE id=@id", connection);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync();
    }

    private static void AddOrderParameters(NpgsqlCommand command, OrderEntity order)
    {
        command.Parameters.AddWithValue("num", order.Number);
        command.Parameters.AddWithValue("created", order.CreatedDate.Date);
        command.Parameters.AddWithValue("deadline", order.PickupDeadline.Date);
        command.Parameters.AddWithValue("location", (object?)order.PickupLocationId ?? DBNull.Value);
        command.Parameters.AddWithValue("customer", order.CustomerName);
        command.Parameters.AddWithValue("code", order.AccessCode);
        command.Parameters.AddWithValue("status", order.OrderStatus);
    }

    private static async Task<List<OrderLine>> GetOrderLinesAsync(int orderId)
    {
        const string sql = """
            SELECT oi.id, oi.product_id, p.article, p.name, oi.quantity
            FROM order_items oi
            JOIN products p ON p.id = oi.product_id
            WHERE oi.order_id = @id
            """;

        var lines = new List<OrderLine>();
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", orderId);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lines.Add(new OrderLine
            {
                Id = reader.GetInt32(0),
                ParentOrderId = orderId,
                ProductRefId = reader.GetInt32(1),
                ProductCode = reader.GetString(2),
                ProductTitle = reader.GetString(3),
                Quantity = reader.GetInt32(4)
            });
        }
        return lines;
    }
}