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

        public List<Measurement> GetAll(int userId)
        {
            var items = new List<Measurement>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand(@"SELECT 
                    MeasurementId, UserId, CustomerId, ShirtLength, SleeveLength, Shoulder, Chest, Waist, Neck, 
                    PantLength, PantWaist, Hip, Thigh, Knee, Bottom FROM Measurements WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Measurement
                        {
                            MeasurementId = reader.GetInt32(0),
                            UserId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                            CustomerId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                            ShirtLength = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                            SleeveLength = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                            Shoulder = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                            Chest = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6),
                            Waist = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                            Neck = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                            PantLength = reader.IsDBNull(9) ? 0 : reader.GetDecimal(9),
                            PantWaist = reader.IsDBNull(10) ? 0 : reader.GetDecimal(10),
                            Hip = reader.IsDBNull(11) ? 0 : reader.GetDecimal(11),
                            Thigh = reader.IsDBNull(12) ? 0 : reader.GetDecimal(12),
                            Knee = reader.IsDBNull(13) ? 0 : reader.GetDecimal(13),
                            Bottom = reader.IsDBNull(14) ? 0 : reader.GetDecimal(14)
                        });
                    }
                }
            }
            return items;
        }

        public void Add(Measurement m)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO Measurements (
                    UserId, CustomerId, ShirtLength, SleeveLength, Shoulder, Chest, Waist, Neck, 
                    PantLength, PantWaist, Hip, Thigh, Knee, Bottom
                ) VALUES (
                    @UserId, @CustomerId, @ShirtLength, @SleeveLength, @Shoulder, @Chest, @Waist, @Neck, 
                    @PantLength, @PantWaist, @Hip, @Thigh, @Knee, @Bottom
                )";
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", m.UserId);
                command.Parameters.AddWithValue("@CustomerId", m.CustomerId);
                command.Parameters.AddWithValue("@ShirtLength", m.ShirtLength);
                command.Parameters.AddWithValue("@SleeveLength", m.SleeveLength);
                command.Parameters.AddWithValue("@Shoulder", m.Shoulder);
                command.Parameters.AddWithValue("@Chest", m.Chest);
                command.Parameters.AddWithValue("@Waist", m.Waist);
                command.Parameters.AddWithValue("@Neck", m.Neck);
                command.Parameters.AddWithValue("@PantLength", m.PantLength);
                command.Parameters.AddWithValue("@PantWaist", m.PantWaist);
                command.Parameters.AddWithValue("@Hip", m.Hip);
                command.Parameters.AddWithValue("@Thigh", m.Thigh);
                command.Parameters.AddWithValue("@Knee", m.Knee);
                command.Parameters.AddWithValue("@Bottom", m.Bottom);
                command.ExecuteNonQuery();
            }
        }
    }
}
