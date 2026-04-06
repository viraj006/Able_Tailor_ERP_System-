using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Able_Tailor_ERP_System.Models;

namespace Able_Tailor_ERP_System.Repositories
{
    public class CustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Customer> GetAll()
        {
            var customers = new List<Customer>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT CustomerId, CustomerName, ContactNo, Address FROM Customers", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new Customer
                        {
                            CustomerId = reader.GetInt32(0),
                            CustomerName = reader.GetString(1),
                            ContactNo = reader.GetString(2),
                            Address = reader.IsDBNull(3) ? null : reader.GetString(3)
                        });
                    }
                }
            }
            return customers;
        }

        public void Add(Customer customer)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Customers (CustomerName, ContactNo, Address) VALUES (@Name, @Contact, @Address)", connection);
                command.Parameters.AddWithValue("@Name", customer.CustomerName);
                command.Parameters.AddWithValue("@Contact", customer.ContactNo);
                command.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }
    }
}
