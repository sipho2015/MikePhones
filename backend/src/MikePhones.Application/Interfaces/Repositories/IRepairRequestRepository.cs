using MikePhones.Domain.Entities;

namespace MikePhones.Application.Interfaces.Repositories;

public interface IRepairRequestRepository
{
    Task AddAsync(RepairRequest request, CancellationToken cancellationToken = default);
    Task<RepairRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairRequest>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(RepairRequest request, CancellationToken cancellationToken = default);
    Task<int> GetNewCountAsync(CancellationToken cancellationToken = default);
}
