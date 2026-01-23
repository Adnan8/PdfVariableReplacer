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
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace PdfVariableReplacer.Services
{
    public class DashboardDataService
    {
        private readonly string _connectionString;
        private readonly string _dbPath;
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardDataService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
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

        public async Task<List<ChartDataPoint>> GetRealChartData(string query, string dataSourceType = "JSON", string settings = "{}")
        {
            try 
            {
                if (dataSourceType == "API" && !string.IsNullOrWhiteSpace(query))
                {
                    return await FetchFromApi<List<ChartDataPoint>>(query, settings) ?? GetDefaultChart();
                }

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

        public async Task<List<TicketData>> GetRealTickets(string query, string dataSourceType = "JSON", string settings = "{}")
        {
            try 
            {
                if (dataSourceType == "API" && !string.IsNullOrWhiteSpace(query))
                {
                    return await FetchFromApi<List<TicketData>>(query, settings) ?? GetDefaultTickets();
                }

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

        public async Task<string> GetRealText(string query, string dataSourceType = "JSON", string settings = "{}")
        {
            try 
            {
                if (dataSourceType == "API" && !string.IsNullOrWhiteSpace(query))
                {
                    return await FetchFromApi<string>(query, settings) ?? "API Error or No Data";
                }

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

        public async Task<MultiChartData> GetMultiChartData(string query, string dataSourceType = "JSON", string settings = "{}")
        {
            try
            {
                if (dataSourceType == "API" && !string.IsNullOrWhiteSpace(query))
                {
                    return await FetchFromApi<MultiChartData>(query, settings) ?? GetDefaultMultiChart();
                }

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

        public async Task<StatsData> GetRealStats(string query, string dataSourceType = "JSON", string settings = "{}")
        {
            try
            {
                if (dataSourceType == "API" && !string.IsNullOrWhiteSpace(query))
                {
                    return await FetchFromApi<StatsData>(query, settings) ?? new StatsData(0, "API Error", "bi-exclamation-triangle", "#dc3545", "#dc3545", "#dc3545");
                }

                if (!string.IsNullOrWhiteSpace(query) && query != "{}")
                {
                    var trimmed = query.Trim();

                    // If it looks like JSON, try to deserialize the full StatsData object
                    if (trimmed.StartsWith("{"))
                    {
                        return JsonSerializer.Deserialize<StatsData>(query, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) 
                               ?? new StatsData(1254, "Total Visitors", "bi-people-fill", "#0d6efd", "#6c757d", "#0d6efd");
                    }

                    if (trimmed.Contains("SELECT", StringComparison.OrdinalIgnoreCase))
                    {
                        using var db = GetConnection();
                        
                        // Try to fetch full record if columns match, otherwise just the value
                        try 
                        {
                            var fullStats = await db.QueryFirstOrDefaultAsync<StatsData>(query);
                            if (fullStats != null) return fullStats;
                        }
                        catch { }

                        var val = await db.ExecuteScalarAsync<double>(query);
                        return new StatsData(val, "Query Result", "bi-database", "#6610f2", "#6c757d", "#6610f2");
                    }
                }
            }
            catch { }
            return new StatsData(1254, "Total Visitors", "bi-people-fill", "#0d6efd", "#6c757d", "#0d6efd");
        }
 
        public async Task<T> FetchFromApi<T>(string url, string settingsJson)
        {
            try
            {
                using var client = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Get, url);
 
                if (!string.IsNullOrWhiteSpace(settingsJson) && settingsJson != "{}")
                {
                    var settings = JsonSerializer.Deserialize<Dictionary<string, string>>(settingsJson);
                    if (settings != null)
                    {
                        foreach (var header in settings)
                        {
                            if (header.Key.Equals("Method", StringComparison.OrdinalIgnoreCase))
                            {
                                request.Method = new HttpMethod(header.Value);
                            }
                            else if (header.Key.Equals("Body", StringComparison.OrdinalIgnoreCase))
                            {
                                request.Content = new StringContent(header.Value, Encoding.UTF8, "application/json");
                            }
                            else
                            {
                                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                            }
                        }
                    }
                }
 
                var response = await client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Fetch Error: {ex.Message}");
            }
            return default;
        }
    }

    public record ChartDataPoint(string Label, double Value);
    public record TicketData(int Id, string Title, string Status, string StatusClass, string User);
    public record MultiChartDataset(string Label, double[] Data, string BackgroundColor = null, string BorderColor = null);
    public record MultiChartData(string[] Labels, List<MultiChartDataset> Datasets);
    public record StatsData(double Value, string Label, string Icon, string ValueColor = "#0d6efd", string LabelColor = "#6c757d", string IconColor = "#0d6efd");
}
