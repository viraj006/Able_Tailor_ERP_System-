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

        public List<Income> GetAll()
        {
            var items = new List<Income>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT IncomeId, Date, Source, Amount FROM Income", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Income
                        {
                            IncomeId = reader.GetInt32(0),
                            Date = reader.GetDateTime(1),
                            Source = reader.GetString(2),
                            Amount = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return items;
        }
    }
}
