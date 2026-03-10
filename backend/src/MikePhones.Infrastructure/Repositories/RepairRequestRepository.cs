using Microsoft.EntityFrameworkCore;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;
using MikePhones.Infrastructure.Data;

namespace MikePhones.Infrastructure.Repositories;

public class RepairRequestRepository(AppDbContext context) : IRepairRequestRepository
{
    public async Task AddAsync(RepairRequest request, CancellationToken cancellationToken = default)
    {
        await context.RepairRequests.AddAsync(request, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<RepairRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.RepairRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<RepairRequest>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.RepairRequests
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task UpdateAsync(RepairRequest request, CancellationToken cancellationToken = default)
    {
        context.RepairRequests.Update(request);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetNewCountAsync(CancellationToken cancellationToken = default) =>
        await context.RepairRequests.CountAsync(x => x.Status == RequestStatus.New, cancellationToken);
}
