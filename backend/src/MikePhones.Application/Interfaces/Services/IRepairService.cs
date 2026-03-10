using MikePhones.Application.DTOs.Repairs;

namespace MikePhones.Application.Interfaces.Services;

public interface IRepairService
{
    Task<RepairRequestDto> CreateAsync(CreateRepairRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepairRequestDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(int id, string status, CancellationToken cancellationToken = default);
}
