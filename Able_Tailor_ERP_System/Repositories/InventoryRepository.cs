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

        public List<Inventory> GetAll()
        {
            var items = new List<Inventory>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ItemId, ItemName, Quantity, Price, Category FROM Inventory", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Inventory
                        {
                            ItemId = reader.GetInt32(0),
                            ItemName = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Price = reader.GetDecimal(3),
                            Category = reader.IsDBNull(4) ? "General" : reader.GetString(4)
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
                var query = "INSERT INTO Inventory (ItemName, Category, Quantity, Price) VALUES (@ItemName, @Category, @Quantity, @Price)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", item.ItemName);
                    command.Parameters.AddWithValue("@Category", item.Category ?? "General");
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@Price", item.Price);
                    command.ExecuteNonQuery();
                }
            }
        }
        public Inventory GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ItemId, ItemName, Quantity, Price, Category FROM Inventory WHERE ItemId = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Inventory
                        {
                            ItemId = reader.GetInt32(0),
                            ItemName = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Price = reader.GetDecimal(3),
                            Category = reader.IsDBNull(4) ? "General" : reader.GetString(4)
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
                var query = "UPDATE Inventory SET ItemName = @ItemName, Category = @Category, Quantity = @Quantity, Price = @Price WHERE ItemId = @ItemId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", item.ItemName);
                    command.Parameters.AddWithValue("@Category", item.Category ?? "General");
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@Price", item.Price);
                    command.Parameters.AddWithValue("@ItemId", item.ItemId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteItem(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "DELETE FROM Inventory WHERE ItemId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
