using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Able_Tailor_ERP_System.Models;

namespace Able_Tailor_ERP_System.Repositories
{
    public class IncomeRepository
    {
        private readonly string _connectionString;

        public IncomeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Income> GetAll(int userId)
        {
            var items = new List<Income>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT IncomeId, UserId, Date, Source, Amount FROM Income WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Income
                        {
                            IncomeId = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            Date = reader.GetDateTime(2),
                            Source = reader.GetString(3),
                            Amount = reader.GetDecimal(4)
                        });
                    }
                }
            }
            return items;
        }
        public decimal GetTotalIncomeSum(int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM Income WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        public decimal GetSumInRange(DateTime start, DateTime end, int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ISNULL(SUM(Amount),0) FROM Income WHERE Date >= @Start AND Date <= @End AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Start", start);
                command.Parameters.AddWithValue("@End", end);
                command.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }
    }
}
