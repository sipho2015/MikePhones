using MikePhones.Application.DTOs.Dashboard;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Application.DTOs.Products;

namespace MikePhones.Application.Services;

public class DashboardService(
    IOrderRepository orderRepository,
    IRepairRequestRepository repairRequestRepository,
    IPhoneSellRequestRepository phoneSellRequestRepository,
    IProductRepository productRepository) : IDashboardService
{
    public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var orderCountTask = orderRepository.GetCountAsync(cancellationToken);
        var newRepairCountTask = repairRequestRepository.GetNewCountAsync(cancellationToken);
        var newSellCountTask = phoneSellRequestRepository.GetNewCountAsync(cancellationToken);
        var revenueTask = orderRepository.GetRevenueTotalAsync(cancellationToken);
        var productsTask = productRepository.SearchAsync(new ProductFilterRequest
        {
            PageNumber = 1,
            PageSize = 1,
            SortBy = "popularity"
        }, cancellationToken);

        await Task.WhenAll(orderCountTask, newRepairCountTask, newSellCountTask, revenueTask, productsTask);

        var (_, totalProducts) = await productsTask;

        return new DashboardStatsDto
        {
            TotalProducts = totalProducts,
            TotalOrders = await orderCountTask,
            NewRepairRequests = await newRepairCountTask,
            NewSellRequests = await newSellCountTask,
            RevenueTotal = await revenueTask
        };
    }
}
