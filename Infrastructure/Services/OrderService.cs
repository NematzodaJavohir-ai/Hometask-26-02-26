using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    private const string connectionString = @"
    Host=localhost;Port=5432;Username=postgres;Database=storee_db;Password=18122006";
    public void CreateOrder(int userId, int productId, int quantity)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            //---------------------------------
            var sqlChekUser = "select exists (select 1 from users where id = @id)";
            using var commandUser = new NpgsqlCommand(sqlChekUser, connection, transaction);
            commandUser.Parameters.AddWithValue("@id", userId);
            bool userExists = (bool)commandUser.ExecuteScalar();
            if (!userExists) throw new Exception("Polzovatel ne nayden");

            //---------------------------------
            var sqlProduct = @"select price, quantity from products where id = @pId for update";
            using var commandProduct = new NpgsqlCommand(sqlProduct, connection, transaction);
            commandProduct.Parameters.AddWithValue("@pId", productId);

            decimal price = 0;
            int stockquantity = 0;

            using (var reader = commandProduct.ExecuteReader())
            {
                if (!reader.Read()) throw new Exception("Tovar ne nayden");
                price = reader.GetDecimal(0);
                stockquantity = reader.GetInt32(1);
            }

            //---------------------------------
            if (stockquantity < quantity) throw new Exception("Nedastatochno tovara na sklade");
            decimal totalAmount = price * quantity;

            //---------------------------------
            var sqlupdateStock = @"update products set quantity = quantity - @qty where id = @pId";
            using var cmdUpdate = new NpgsqlCommand(sqlupdateStock, connection, transaction);
            cmdUpdate.Parameters.AddWithValue("@qty", quantity);
            cmdUpdate.Parameters.AddWithValue("@pId", productId);
            cmdUpdate.ExecuteNonQuery();

            //---------------------------------
            var sqlOrder = @"insert into orders(user_id, total_amount, status, created_at)
                         values(@uId, @tAmount, 0, NOW()) returning id";
            using var cmdOrder = new NpgsqlCommand(sqlOrder, connection, transaction);
            cmdOrder.Parameters.AddWithValue("uId", userId);
            cmdOrder.Parameters.AddWithValue("tAmount", totalAmount);
            int newOrderId = (int)cmdOrder.ExecuteScalar();

            //---------------------------------
            var sqlItem = @"INSERT INTO orderItems (product_id, order_id, quantity, amount) 
                        VALUES (@pId, @oId, @qty, @amt)";
            using var cmdItem = new NpgsqlCommand(sqlItem, connection, transaction);
            cmdItem.Parameters.AddWithValue("@pId", productId);
            cmdItem.Parameters.AddWithValue("@oId", newOrderId);
            cmdItem.Parameters.AddWithValue("@qty", quantity);
            cmdItem.Parameters.AddWithValue("@amt", totalAmount);
            cmdItem.ExecuteNonQuery();

            //---------------------------------
            transaction.Commit();
            Console.WriteLine($"Zakaz №{newOrderId} DObavlen!");
        }
        catch (NpgsqlException ex)
        {
            transaction.Rollback();
            Console.WriteLine("Oshibka Bazi Postgres: " + ex.Message);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine("Oshibka sistemi: " + ex.Message);
        }
    }


    public void DeleteOrder(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "DELETE FROM orders WHERE id = @id";
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);
        try
        {
            int res = command.ExecuteNonQuery();

            if (res > 0)
            {
                Console.WriteLine("Zakaz udalen (pozitsii udaleny avtomatom)");
            }
            else
            {
                Console.WriteLine("Zakaz ne nayden");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Oshibka pri udalenii: " + ex.Message);
        }
    }
    public List<Order> GetAllOrders()
    {
        var orders = new List<Order>();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT o.id, o.user_id, o.total_amount, o.status, o.created_at, o.delivered_at 
                FROM orders o 
                ORDER BY o.created_at DESC";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                TotalAmount = reader.GetDecimal(2),
                Status = reader.GetString(3),
                CreatedAt = reader.GetDateTime(4),
                DeliveredAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
            });
        }
        return orders;
    }

    public Order? GetOrderById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

    var sql = "SELECT id, user_id, total_amount, status, created_at, delivered_at FROM orders WHERE id = @id";
    using var command = new NpgsqlCommand(sql, connection);
    command.Parameters.AddWithValue("id", id);

    using var reader = command.ExecuteReader();
    if (reader.Read())
    {
        return new Order
        {
            Id = reader.GetInt32(0),
            UserId = reader.GetInt32(1),
            TotalAmount = reader.GetDecimal(2),
            Status = reader.GetString(3),
            CreatedAt = reader.GetDateTime(4),
            DeliveredAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
        };
    }
    return null;
    }

    public void UpdateOrder(Order order)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"UPDATE orders 
                SET status = @status, delivered_at = @delivered 
                WHERE id = @id";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("status", order.Status);

        command.Parameters.AddWithValue("delivered", (object?)order.DeliveredAt ?? DBNull.Value);
        command.Parameters.AddWithValue("id", order.Id);

        int res = command.ExecuteNonQuery();
        if (res > 0) Console.WriteLine("Zakaz obnovlen!");
    }

}