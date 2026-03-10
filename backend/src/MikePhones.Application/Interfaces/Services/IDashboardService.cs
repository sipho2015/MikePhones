using MikePhones.Application.DTOs.Dashboard;

namespace MikePhones.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken = default);
}
