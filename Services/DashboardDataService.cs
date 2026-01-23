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
                
                string sql;
                if (File.Exists(scriptPath))
                {
                    sql = File.ReadAllText(scriptPath);
                }
                else
                {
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
                    
                    if (trimmed.StartsWith("["))
                        return JsonSerializer.Deserialize<List<ChartDataPoint>>(query) ?? GetDefaultChart();
                    
                    using var db = GetConnection();
                    
                    if (trimmed.Equals("usp_GetChartData", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<ChartDataPoint>("SELECT Label, Value FROM ChartData WHERE Category = 'Sales'")).ToList();
                    }

                    if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<ChartDataPoint>(query)).ToList();
                    }
                }
            }
            catch { }

            return GetDefaultChart();
        }

        private List<ChartDataPoint> GetDefaultChart() => new List<ChartDataPoint>
        {
            new("Completed", 12),
            new("In Progress", 19),
            new("Pending", 3)
        };

        public async Task<List<TicketData>> GetRealTickets(string query)
        {
            try 
            {
                if (!string.IsNullOrWhiteSpace(query) && query != "{}")
                {
                    var trimmed = query.Trim();
                    
                    if (trimmed.StartsWith("["))
                        return JsonSerializer.Deserialize<List<TicketData>>(query) ?? GetDefaultTickets();

                    using var db = GetConnection();

                    if (trimmed.Equals("usp_GetRecentTickets", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<TicketData>("SELECT * FROM Tickets")).ToList();
                    }

                    if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                    {
                        return (await db.QueryAsync<TicketData>(query)).ToList();
                    }
                }
            }
            catch { }

            return GetDefaultTickets();
        }

        private List<TicketData> GetDefaultTickets() => new List<TicketData>
        {
            new(101, "Fix navigation bug", "In Progress", "bg-warning text-dark", "Alice"),
            new(102, "Implement dashboard", "Active", "bg-primary text-white", "Bob"),
            new(103, "Update dependencies", "Resolved", "bg-success text-white", "Charlie"),
            new(104, "Code review: PR 45", "Pending", "bg-secondary text-white", "Alice")
        };

        public async Task<string> GetRealText(string query)
        {
            try 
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
            }
            catch { }
            return "Click edit to add content to this text widget.";
        }

        public async Task<MultiChartData> GetMultiChartData(string query)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(query) && query != "{}")
                {
                    var trimmed = query.Trim();
                    if (trimmed.StartsWith("{"))
                        return JsonSerializer.Deserialize<MultiChartData>(query) ?? GetDefaultMultiChart();
                }
            }
            catch { }
            return GetDefaultMultiChart();
        }

        private MultiChartData GetDefaultMultiChart() => new MultiChartData(
            new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun" },
            new List<MultiChartDataset>
            {
                new MultiChartDataset("This Year", new double[] { 65, 59, 80, 81, 56, 55 }),
                new MultiChartDataset("Last Year", new double[] { 28, 48, 40, 19, 86, 27 })
            }
        );

        public async Task<StatsData> GetRealStats(string query)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(query) && query != "{}")
                {
                    var trimmed = query.Trim();
                    if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                    {
                        using var db = GetConnection();
                        var val = await db.ExecuteScalarAsync<double>(query);
                        return new StatsData(val, "Query Result", "bi-database");
                    }
                }
            }
            catch { }
            return new StatsData(1254, "Total Visitors", "bi-people-fill");
        }
    }

    public record ChartDataPoint(string Label, double Value);
    public record TicketData(int Id, string Title, string Status, string StatusClass, string User);
    public record MultiChartDataset(string Label, double[] Data, string BackgroundColor = null, string BorderColor = null);
    public record MultiChartData(string[] Labels, List<MultiChartDataset> Datasets);
    public record StatsData(double Value, string Label, string Icon);
}
