using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;
public class CategoryService : ICategoryService
{
    private const string connectionString = @"Host=localhost;Port=5432;Username=postgres;Database=storee_db;Password=18122006";

    public void CreateCategory(Category category)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "insert into categories (name, is_active) values (@name, @active)";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("name", category.Name);
        cmd.Parameters.AddWithValue("active", category.IsActive);
        cmd.ExecuteNonQuery();
    }
    public List<Category> GetAllCategories()
    {
        var categories = new List<Category>();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "select id, name, is_active from categories";
        using var cmd = new NpgsqlCommand(sql, connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(new Category {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsActive = reader.GetBoolean(2)
            });
        }
        return categories;
    }
    public Category? GetCategoryById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "select id, name, is_active from categories where id = @id";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Category {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsActive = reader.GetBoolean(2)
            };
        }
        return null;
    }
    public void UpdateCategory(Category category)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "update categories set name = @name, is_active = @active where id = @id";
        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("name", category.Name);
        cmd.Parameters.AddWithValue("active", category.IsActive);
        cmd.Parameters.AddWithValue("id", category.Id);
        cmd.ExecuteNonQuery();
    }
    public void DeleteCategory(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        
        //-------------------
        var sqlCheck = "select exists(select 1 from products where category_id = @id)";
        using var cmdCheck = new NpgsqlCommand(sqlCheck, connection);
        cmdCheck.Parameters.AddWithValue("id", id);
        
        if ((bool)cmdCheck.ExecuteScalar())
        {
            Console.WriteLine("Oshibka: Nelzya udalit kategoriyu, v kotoroy est tovari!");
            return;
        }

        //--------------------
        var sqlDelete = "delete from categories where id = @id";
        using var cmdDelete = new NpgsqlCommand(sqlDelete, connection);
        cmdDelete.Parameters.AddWithValue("id", id);
        cmdDelete.ExecuteNonQuery();
        Console.WriteLine("Kategoriya udalena!");
    }
}

