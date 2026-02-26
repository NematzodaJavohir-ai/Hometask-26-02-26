using System;
using System.Linq.Expressions;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class UserService : IUserService
{
    private const string connectionString = @"
    Host=localhost;Port=5432;Username=postgres;Database=storee_db;Password=18122006";
    public void CreateUser(User user)
    {
        using var connection = new NpgsqlConnection(connectionString);
        try
        {
            connection.Open();
            var sql = @"Insert into users(fullname,email,phone,address)
            values(@fullname,@email,@phone,@address) ";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@fullname", user.Fullname);
            command.Parameters.AddWithValue("@email", user.Email);
            command.Parameters.AddWithValue("@phone", user.Phone);
            command.Parameters.AddWithValue("@address", user.Address);
            command.ExecuteNonQuery();
            Console.WriteLine("Ползователь успешно добавлен !!");
        }
        catch (PostgresException ex)
        {
            var messege = ex.Message.ToLower();
            if (ex.SqlState == "23505")
            {
                if (ex.ConstraintName != null && ex.ConstraintName.Contains("email"))
                {
                    Console.WriteLine("Ошибка: Пользователь с таким Email уже существует!");
                }

                else if (ex.ConstraintName != null && ex.ConstraintName.Contains("phone"))
                {
                    Console.WriteLine("Ошибка: Этот номер телефона уже зарегистрирован!");
                }
                else
                {
                    Console.WriteLine("Ошибка: Данные дублируются (такая запись уже есть в базе)!");
                }
            }
            else
            {
                Console.WriteLine("Ошибка базы данных: " + ex.Message);
            }
        }
       catch(Exception ex)
        {
            Console.WriteLine("Общая ошибка программы: " + ex.Message);
        }
        
    }

public int DeleteUser(int id)
{
    using var connection = new NpgsqlConnection(connectionString);

     connection.Open();
     var sql = @"delete from users 
                  where id = @id and  not exists(
                  select 1 from orders  where user_id =@id) ";

        using var command = new NpgsqlCommand(sql,connection); 
        command.Parameters.AddWithValue("@id",id);
        int rowsAffected =command.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            Console.WriteLine("Polzovatel uspeshno udalyon -u nego nebilo zakazov-");
        }
        else
        {
            Console.WriteLine("Oshibka:Takogo polzovatelya ne sushestvuet ili u nego est zakaz");
        } 

        return(rowsAffected);   
}

public List<User> GetAllUsers()
{
    var usersList = new List<User>();
    using var connection = new NpgsqlConnection(connectionString);
    connection.Open();
    var sql = @"Select * from users";
    using var command = new NpgsqlCommand(sql,connection);
    using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            usersList.Add(new User
            {
                Id = reader.GetInt32(0),
                Fullname=reader.GetString(1),
                Email=reader.GetString(2),
                Phone=reader.IsDBNull(3) ? null : reader.GetString(3),
                Address=reader.IsDBNull(4)? null :reader.GetString(4)
            });
        }
        return usersList;
}
public User? GetUserById(int id)
{
    using var connection = new NpgsqlConnection(connectionString);
    connection.Open();
    var sql = @"Select * from users where id = @id";
    using var command = new NpgsqlCommand(sql,connection);
    command.Parameters.AddWithValue("@id",id);
    using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Fullname=reader.GetString(1),
                Email=reader.GetString(2),
                Phone=reader.IsDBNull(3) ? null : reader.GetString(3),
                Address=reader.IsDBNull(4)? null :reader.GetString(4)
            };
        }
        return null;
}

public void UpdateUser(User user)
{
    using var connection = new NpgsqlConnection(connectionString);
    try
    {
        connection.Open();
     var sql = @"update users
     set fullname = @fullname,email =@email,phone=@phone,address = @address where id = @id";
    using var command = new NpgsqlCommand(sql,connection);
    command.Parameters.AddWithValue("@id",user.Id);
    command.Parameters.AddWithValue("@fullname",user.Fullname);
    command.Parameters.AddWithValue("@email",user.Email);
   command.Parameters.AddWithValue("@phone", (object?)user.Phone ?? DBNull.Value);
 command.Parameters.AddWithValue("@address", (object?)user.Address ?? DBNull.Value);

    var rowsAffected = command.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Polzovatel uspeshno obnavlen");
        }
        else
        {
            Console.WriteLine("oshibka polzovatel s takim id ne nayden");
        }
        
    }
    catch (PostgresException ex)
    {
        var messege = ex.Message.ToLower();
        if(ex.SqlState == "23505")
            {
                if(ex.ConstraintName!=null && ex.ConstraintName.Contains("phone"))
                {
                    Console.WriteLine("Oshibka :Takoy nomer telefona uzhe zaregistrirovan");
                }
                 else if(ex.ConstraintName!=null && ex.ConstraintName.Contains("email"))
                {
                    Console.WriteLine("Oshibka :Takoy email uzhe zaregistrirovan v baze");
                }
                else
                {
                    Console.WriteLine("Oshinla baza dannix"+ex.Message);
                }
            }
        
    }
}
}
