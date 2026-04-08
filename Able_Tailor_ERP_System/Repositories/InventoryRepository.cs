using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Able_Tailor_ERP_System.Models;

namespace Able_Tailor_ERP_System.Repositories
{
    public class InventoryRepository
    {
        private readonly string _connectionString;

        public InventoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Inventory> GetAll(int userId)
        {
            var items = new List<Inventory>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ItemId, UserId, ItemName, Quantity, Price, Category FROM Inventory WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Inventory
                        {
                            ItemId = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            ItemName = reader.GetString(2),
                            Quantity = reader.GetInt32(3),
                            Price = reader.GetDecimal(4),
                            Category = reader.IsDBNull(5) ? "General" : reader.GetString(5)
                        });
                    }
                }
            }
            return items;
        }

        public void AddItem(Inventory item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "INSERT INTO Inventory (UserId, ItemName, Category, Quantity, Price) VALUES (@UserId, @ItemName, @Category, @Quantity, @Price)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", item.UserId);
                    command.Parameters.AddWithValue("@ItemName", item.ItemName);
                    command.Parameters.AddWithValue("@Category", item.Category ?? "General");
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@Price", item.Price);
                    command.ExecuteNonQuery();
                }
            }
        }
        public Inventory GetById(int id, int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ItemId, UserId, ItemName, Quantity, Price, Category FROM Inventory WHERE ItemId = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Inventory
                        {
                            ItemId = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            ItemName = reader.GetString(2),
                            Quantity = reader.GetInt32(3),
                            Price = reader.GetDecimal(4),
                            Category = reader.IsDBNull(5) ? "General" : reader.GetString(5)
                        };
                    }
                }
            }
            return null;
        }

        public void UpdateItem(Inventory item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "UPDATE Inventory SET ItemName = @ItemName, Category = @Category, Quantity = @Quantity, Price = @Price WHERE ItemId = @ItemId AND UserId = @UserId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", item.ItemName);
                    command.Parameters.AddWithValue("@Category", item.Category ?? "General");
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@Price", item.Price);
                    command.Parameters.AddWithValue("@ItemId", item.ItemId);
                    command.Parameters.AddWithValue("@UserId", item.UserId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteItem(int id, int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "DELETE FROM Inventory WHERE ItemId = @Id AND UserId = @UserId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
