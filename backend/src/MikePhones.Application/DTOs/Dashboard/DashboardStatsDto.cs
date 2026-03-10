namespace MikePhones.Application.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalProducts { get; set; }
    public int TotalOrders { get; set; }
    public int NewRepairRequests { get; set; }
    public int NewSellRequests { get; set; }
    public decimal RevenueTotal { get; set; }
}
