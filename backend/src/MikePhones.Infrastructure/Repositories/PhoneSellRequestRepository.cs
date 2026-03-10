using Microsoft.EntityFrameworkCore;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;
using MikePhones.Infrastructure.Data;

namespace MikePhones.Infrastructure.Repositories;

public class PhoneSellRequestRepository(AppDbContext context) : IPhoneSellRequestRepository
{
    public async Task AddAsync(PhoneSellRequest request, CancellationToken cancellationToken = default)
    {
        await context.PhoneSellRequests.AddAsync(request, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PhoneSellRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.PhoneSellRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PhoneSellRequest>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.PhoneSellRequests
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task UpdateAsync(PhoneSellRequest request, CancellationToken cancellationToken = default)
    {
        context.PhoneSellRequests.Update(request);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetNewCountAsync(CancellationToken cancellationToken = default) =>
        await context.PhoneSellRequests.CountAsync(x => x.Status == RequestStatus.New, cancellationToken);
}
