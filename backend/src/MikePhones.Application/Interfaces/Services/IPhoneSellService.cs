using MikePhones.Application.DTOs.SellPhones;

namespace MikePhones.Application.Interfaces.Services;

public interface IPhoneSellService
{
    Task<PhoneSellRequestDto> CreateAsync(CreatePhoneSellRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PhoneSellRequestDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(int id, string status, CancellationToken cancellationToken = default);
}
