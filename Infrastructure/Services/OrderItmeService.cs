namespace Infrastructure.Services;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

public class OrderItemService : IOrderItemService
{
    private const string connectionString = @"Host=localhost;Port=5432;Username=postgres;Database=storee_db;Password=18122006";

    public void CreateOrderItems(OrderItem orderItem)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"insert into orderItems (product_id, order_id, quantity, amount) 
                    values (@pId, @oId, @qty, @amt)";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("pId", orderItem.ProductId);
        cmd.Parameters.AddWithValue("oId", orderItem.OrderId);
        cmd.Parameters.AddWithValue("qty", orderItem.Quantity);
        cmd.Parameters.AddWithValue("amt", orderItem.Amount);
        cmd.ExecuteNonQuery();
    }

    public List<OrderItem> GetAllOrderItems()
    {
        var items = new List<OrderItem>();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "select id, product_id, order_id, quantity, amount from orderItems";
        using var cmd = new NpgsqlCommand(sql, connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new OrderItem {
                Id = reader.GetInt32(0),
                ProductId = reader.GetInt32(1),
                OrderId = reader.GetInt32(2),
                Quantity = reader.GetInt32(3),
                Amount = reader.GetDecimal(4)
            });
        }
        return items;
    }

    public OrderItem? GetOrderItemById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "select id, product_id, order_id, quantity, amount from orderItems where id = @id";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new OrderItem {
                Id = reader.GetInt32(0),
                ProductId = reader.GetInt32(1),
                OrderId = reader.GetInt32(2),
                Quantity = reader.GetInt32(3),
                Amount = reader.GetDecimal(4)
            };
        }
        return null;
    }

    public void UpdateOrderItem(OrderItem orderItem)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"update orderItems set product_id=@pId, order_id=@oId, 
                    quantity=@qty, amount=@amt where id=@id";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("pId", orderItem.ProductId);
        cmd.Parameters.AddWithValue("oId", orderItem.OrderId);
        cmd.Parameters.AddWithValue("qty", orderItem.Quantity);
        cmd.Parameters.AddWithValue("amt", orderItem.Amount);
        cmd.Parameters.AddWithValue("id", orderItem.Id);
        cmd.ExecuteNonQuery();
    }

    public void DeleteOrderItem(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "delete from orderItems where id = @id";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }
}