using System.Collections.Generic;
using System.Threading.Tasks;

namespace PdfVariableReplacer.Services
{
    public class DashboardDataService
    {
        public Task<List<ChartDataPoint>> GetRealChartData(string query)
        {
            // In a real app, this would execute the 'query' against a database or fetch JSON
            // For now, we simulate real values
            var data = new List<ChartDataPoint>
            {
                new("Development", 25),
                new("Testing", 15),
                new("Deployment", 10),
                new("Monitoring", 5)
            };
            return Task.FromResult(data);
        }

        public Task<List<TicketData>> GetRealTickets(string query)
        {
            var tickets = new List<TicketData>
            {
                new(201, "Database Migration", "Completed", "bg-success", "Admin"),
                new(202, "API Integration", "In Progress", "bg-warning", "Dev"),
                new(203, "UI Security Audit", "Pending", "bg-danger", "SecOps"),
                new(204, "Load Testing", "Active", "bg-primary", "Tester")
            };
            return Task.FromResult(tickets);
        }

        public Task<string> GetRealText(string query)
        {
            return Task.FromResult("<h3>Production Status</h3><p>All systems operational. Last sync: " + DateTime.Now.ToString("T") + "</p>");
        }
    }

    public record ChartDataPoint(string Label, double Value);
    public record TicketData(int Id, string Title, string Status, string StatusClass, string User);
}
