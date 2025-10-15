// DataAccess.cs
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

public static class DataAccess
{
    // Измени строку под свой сервер / аутентификацию
    public static string ConnectionString = @"Server=.\SQLEXPRESS;Database=DemoApp;Trusted_Connection=True;Encrypt=False";

    public static List<Product> GetAllProducts()
    {
        var list = new List<Product>();
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("SELECT Id, Name, Price FROM Products ORDER BY Id", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2)
            });
        }
        return list;
    }

    public static List<Category> GetAllCategory()
    {
        var list = new List<Category>();
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("SELECT Id, Name, Description FROM Categories ORDER BY Id", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2)
            });
        }
        return list;
    }

    public static void AddProduct(Product p)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("INSERT INTO Products (Name, Price) VALUES (@n, @pr)", conn);
        cmd.Parameters.AddWithValue("@n", p.Name);
        cmd.Parameters.AddWithValue("@pr", p.Price);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public static void AddCategory(Category c)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("INSERT INTO Categories (Name, Description) VALUES (@n, @pr)", conn);
        cmd.Parameters.AddWithValue("@n", c.Name);
        cmd.Parameters.AddWithValue("@pr", c.Description);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public static void UpdateProduct(Product p)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("UPDATE Products SET Name=@n, Price=@pr WHERE Id=@id", conn);
        cmd.Parameters.AddWithValue("@n", p.Name);
        cmd.Parameters.AddWithValue("@pr", p.Price);
        cmd.Parameters.AddWithValue("@id", p.Id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public static void DeleteProduct(int id)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("DELETE FROM Products WHERE Id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
}
