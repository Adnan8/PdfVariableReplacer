using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace PdfVariableReplacer.Services
{
    public class DashboardDataService
    {
        private readonly string _connectionString;
        private readonly string _dbPath;

        public DashboardDataService(IConfiguration configuration)
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dashboard.db");
            _connectionString = $"Data Source={_dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();
                
                var scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../Data/dashboard_init.sql");
                // For development, we might need a better way to find the script, 
                // but let's try to read it if it exists or use a embedded string.
                
                string sql;
                if (File.Exists(scriptPath))
                {
                    sql = File.ReadAllText(scriptPath);
                }
                else
                {
                    // Fallback embedded SQL if file not found in path
                    sql = @"
                        CREATE TABLE IF NOT EXISTS ChartData (Id INTEGER PRIMARY KEY AUTOINCREMENT, Category TEXT NOT NULL, Label TEXT NOT NULL, Value REAL NOT NULL);
                        CREATE TABLE IF NOT EXISTS Tickets (Id INTEGER PRIMARY KEY, Title TEXT NOT NULL, Status TEXT NOT NULL, StatusClass TEXT NOT NULL, AssignedTo TEXT NOT NULL);
                        INSERT INTO ChartData (Category, Label, Value) VALUES ('Sales', 'Completed', 15.0), ('Sales', 'In Progress', 22.0), ('Sales', 'Pending', 8.0);
                        INSERT INTO Tickets (Id, Title, Status, StatusClass, AssignedTo) VALUES (1, 'Real DB: Fix Header', 'Active', 'bg-primary', 'Alice'), (2, 'Real DB: Add Sidebar', 'Pending', 'bg-warning', 'Bob'), (3, 'Real DB: Deploy Prod', 'Completed', 'bg-success', 'Admin');
                    ";
                }
                connection.Execute(sql);
            }
        }

        private IDbConnection GetConnection() => new SqliteConnection(_connectionString);

        public async Task<List<ChartDataPoint>> GetRealChartData(string query)
        {
            try 
            {
                if (!string.IsNullOrWhiteSpace(query) && query != "{}")
                {
                    var trimmed = query.Trim();
                    
                    // JSON Handler
                    if (trimmed.StartsWith("["))
                        return JsonSerializer.Deserialize<List<ChartDataPoint>>(query) ?? new();
                    
                    // Stored Procedure / SQL Handler
                    using var db = GetConnection();
                    
                    // Mock SP: usp_GetChartData
                    if (trimmed.Equals("usp_GetChartData", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<ChartDataPoint>("SELECT Label, Value FROM ChartData WHERE Category = 'Sales'")).ToList();
                    }

                    // Raw SQL Handler
                    if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<ChartDataPoint>(query)).ToList();
                    }
                }
            }
            catch (Exception ex) 
            { 
                Console.WriteLine($"DB Error: {ex.Message}");
            }

            return new List<ChartDataPoint> { new("Error", 0) };
        }

        public async Task<List<TicketData>> GetRealTickets(string query)
        {
            try 
            {
                if (!string.IsNullOrWhiteSpace(query) && query != "{}")
                {
                    var trimmed = query.Trim();
                    
                    // JSON Handler
                    if (trimmed.StartsWith("["))
                        return JsonSerializer.Deserialize<List<TicketData>>(query) ?? new();

                    // Stored Procedure / SQL Handler
                    using var db = GetConnection();

                    // Mock SP: usp_GetRecentTickets
                    if (trimmed.Equals("usp_GetRecentTickets", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<TicketData>("SELECT * FROM Tickets")).ToList();
                    }

                    // Raw SQL Handler
                    if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<TicketData>(query)).ToList();
                    }
                }
            }
            catch (Exception ex) 
            { 
                Console.WriteLine($"DB Error: {ex.Message}");
            }

            return new List<TicketData>();
        }

        public async Task<string> GetRealText(string query)
        {
            if (!string.IsNullOrWhiteSpace(query) && query != "{}")
            {
                var trimmed = query.Trim();
                if (!trimmed.StartsWith("["))
                {
                     if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                     {
                         using var db = GetConnection();
                         return await db.ExecuteScalarAsync<string>(query) ?? "No data";
                     }
                     return query;
                }
            }
            return "Click edit to add content to this text widget.";
        }
    }

    public record ChartDataPoint(string Label, double Value);
    public record TicketData(int Id, string Title, string Status, string StatusClass, string User);
}
