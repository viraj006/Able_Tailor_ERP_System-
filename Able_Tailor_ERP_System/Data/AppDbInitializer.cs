using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Able_Tailor_ERP_System.Data
{
    public class AppDbInitializer
    {
        private readonly string _masterConnectionString;
        private readonly string _dbConnectionString;
        private readonly string _databaseName = "TM-data";

        public AppDbInitializer(IConfiguration configuration)
        {
            _dbConnectionString = configuration.GetConnectionString("DefaultConnection");
            // To create the database, we must connect to the server (master) instead of the non-existent database itself.
            _masterConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=master;Trusted_Connection=True;";
        }

        public void Initialize()
        {
            EnsureDatabaseCreated();
            EnsureTablesCreated();
        }

        private void EnsureDatabaseCreated()
        {
            using (var connection = new SqlConnection(_masterConnectionString))
            {
                connection.Open();
                var checkDbCmd = new SqlCommand($"SELECT COUNT(*) FROM sys.databases WHERE name = '{_databaseName}'", connection);
                int dbCount = (int)checkDbCmd.ExecuteScalar();

                if (dbCount == 0)
                {
                    var createDbCmd = new SqlCommand($"CREATE DATABASE [{_databaseName}]", connection);
                    createDbCmd.ExecuteNonQuery();
                    Console.WriteLine($"Database {_databaseName} created successfully.");
                }
            }
        }

        private void EnsureTablesCreated()
        {
            using (var connection = new SqlConnection(_dbConnectionString))
            {
                connection.Open();

                var createUsersTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
                    CREATE TABLE Users (
                        UserId INT PRIMARY KEY IDENTITY(1,1),
                        FullName NVARCHAR(150) NOT NULL,
                        Email NVARCHAR(150) NOT NULL UNIQUE,
                        PasswordHash NVARCHAR(500) NOT NULL,
                        Role NVARCHAR(50) DEFAULT 'User'
                    )";

                var createCustomersTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Customers' and xtype='U')
                    CREATE TABLE Customers (
                        CustomerId INT PRIMARY KEY IDENTITY(1,1),
                        CustomerName NVARCHAR(150) NOT NULL,
                        ContactNo NVARCHAR(20) NOT NULL,
                        Address NVARCHAR(250)
                    )";

                var createMeasurementsTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Measurements' and xtype='U')
                    CREATE TABLE Measurements (
                        MeasurementId INT PRIMARY KEY IDENTITY(1,1),
                        CustomerId INT FOREIGN KEY REFERENCES Customers(CustomerId),
                        TopLength DECIMAL(5,2),
                        BottomLength DECIMAL(5,2),
                        Shoulder DECIMAL(5,2),
                        Chest DECIMAL(5,2),
                        Waist DECIMAL(5,2)
                    )";

                var createOrdersTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' and xtype='U')
                    CREATE TABLE Orders (
                        OrderId INT PRIMARY KEY IDENTITY(1,1),
                        CustomerId INT FOREIGN KEY REFERENCES Customers(CustomerId),
                        OrderDate DATETIME DEFAULT GETDATE(),
                        DeliveryDate DATETIME,
                        TotalAmount DECIMAL(18,2),
                        AdvanceAmount DECIMAL(18,2) DEFAULT 0,
                        Status NVARCHAR(50) DEFAULT 'Pending'
                    )";

                var createInventoryTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Inventory' and xtype='U')
                    CREATE TABLE Inventory (
                        ItemId INT PRIMARY KEY IDENTITY(1,1),
                        ItemName NVARCHAR(150) NOT NULL,
                        Quantity INT DEFAULT 0,
                        Price DECIMAL(18,2) NOT NULL,
                        Category NVARCHAR(100) DEFAULT 'General'
                    )
                    ELSE
                    BEGIN
                        IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Inventory') AND name = 'Category')
                        BEGIN
                            ALTER TABLE Inventory ADD Category NVARCHAR(100) DEFAULT 'General'
                        END
                    END";

                var createIncomeTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Income' and xtype='U')
                    CREATE TABLE Income (
                        IncomeId INT PRIMARY KEY IDENTITY(1,1),
                        Date DATETIME DEFAULT GETDATE(),
                        Source NVARCHAR(150),
                        Amount DECIMAL(18,2)
                    )";

                ExecuteCommand(connection, createUsersTable);
                ExecuteCommand(connection, createCustomersTable);
                ExecuteCommand(connection, createMeasurementsTable);
                ExecuteCommand(connection, createOrdersTable);
                ExecuteCommand(connection, createInventoryTable);
                ExecuteCommand(connection, createIncomeTable);
            }
        }

        private void ExecuteCommand(SqlConnection connection, string commandText)
        {
            using (var command = new SqlCommand(commandText, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
