using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Able_Tailor_ERP_System.Models;

namespace Able_Tailor_ERP_System.Repositories
{
    public class OrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Order> GetAll()
        {
            var orders = new List<Order>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT OrderId, CustomerId, OrderDate, DeliveryDate, TotalAmount, AdvanceAmount, Status FROM Orders", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderId = reader.GetInt32(0),
                            CustomerId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                            OrderDate = reader.GetDateTime(2),
                            DeliveryDate = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3),
                            TotalAmount = reader.GetDecimal(4),
                            AdvanceAmount = reader.GetDecimal(5),
                            Status = reader.GetString(6)
                        });
                    }
                }
            }
            return orders;
        }
    }
}
