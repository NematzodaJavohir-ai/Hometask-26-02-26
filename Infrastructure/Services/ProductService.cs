using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class ProductService:IProductService
{
    private const string connectionString = @"Host=localhost;Port=5432;Username=postgres;Database=storee_db;Password=18122006";

    public void CreateProduct(Product product)
    {
        if (product.Price <= 0 || product.Quantity < 0)
        {
            Console.WriteLine("Oshibka: Tsena dolzhna bit > 0 i kolichestvo >= 0");
            return;
        }

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"INSERT INTO products (category_id, name, description, price, quantity) 
                    VALUES (@catId, @name, @desc, @price, @qty)";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("catId", product.CategoryId);
        cmd.Parameters.AddWithValue("name", product.Name);
        cmd.Parameters.AddWithValue("desc", product.Description);
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("qty", product.Quantity);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Tovar uspeshno sozdan!");
    }
    public List<Product> GetAllProducts()
    {
        var products = new List<Product>();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = "SELECT id, category_id, name, description, price, quantity FROM products";
        using var cmd = new NpgsqlCommand(sql, connection);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product {
                Id = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Description = reader.GetString(3),
                Price = reader.GetDecimal(4),
                Quantity = reader.GetInt32(5)
            });
        }
        return products;
    }
    public Product? GetProductById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = "SELECT id, category_id, name, description, price, quantity FROM products WHERE id = @id";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Product {
                Id = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Description = reader.GetString(3),
                Price = reader.GetDecimal(4),
                Quantity = reader.GetInt32(5)
            };
        }
        return null;
    }
    public void UpdateProduct(Product product)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"UPDATE products SET category_id=@catId, name=@name, 
                    description=@desc, price=@price, quantity=@qty WHERE id=@id";
        
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("catId", product.CategoryId);
        cmd.Parameters.AddWithValue("name", product.Name);
        cmd.Parameters.AddWithValue("desc", product.Description);
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("qty", product.Quantity);
        cmd.Parameters.AddWithValue("id", product.Id);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Tovar obnovlen!");
    }
    public void DeleteProduct(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sqlCheck = "SELECT EXISTS(SELECT 1 FROM orderItems WHERE product_id = @id)";
        using var cmdCheck = new NpgsqlCommand(sqlCheck, connection);
        cmdCheck.Parameters.AddWithValue("id", id);

        if ((bool)cmdCheck.ExecuteScalar())
        {
            Console.WriteLine("Oshibka: Nelzya udalit tovar, kotoriy est v zakazax!");
            return;
        }

        var sqlDelete = "DELETE FROM products WHERE id = @id";
        using var cmdDelete = new NpgsqlCommand(sqlDelete, connection);
        cmdDelete.Parameters.AddWithValue("id", id);
        
        cmdDelete.ExecuteNonQuery();
        Console.WriteLine("Tovar udalen!");
    }
}

