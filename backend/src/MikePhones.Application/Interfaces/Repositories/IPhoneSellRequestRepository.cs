using MikePhones.Domain.Entities;

namespace MikePhones.Application.Interfaces.Repositories;

public interface IPhoneSellRequestRepository
{
    Task AddAsync(PhoneSellRequest request, CancellationToken cancellationToken = default);
    Task<PhoneSellRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PhoneSellRequest>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(PhoneSellRequest request, CancellationToken cancellationToken = default);
    Task<int> GetNewCountAsync(CancellationToken cancellationToken = default);
}
