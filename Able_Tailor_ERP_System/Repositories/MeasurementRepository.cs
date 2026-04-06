using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Able_Tailor_ERP_System.Models;

namespace Able_Tailor_ERP_System.Repositories
{
    public class MeasurementRepository
    {
        private readonly string _connectionString;

        public MeasurementRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Measurement> GetAll()
        {
            var items = new List<Measurement>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT MeasurementId, CustomerId, TopLength, BottomLength, Shoulder, Chest, Waist FROM Measurements", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Measurement
                        {
                            MeasurementId = reader.GetInt32(0),
                            CustomerId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                            TopLength = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                            BottomLength = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                            Shoulder = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                            Chest = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                            Waist = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6)
                        });
                    }
                }
            }
            return items;
        }
    }
}
