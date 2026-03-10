using MikePhones.Application.DTOs.Repairs;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;

namespace MikePhones.Application.Services;

public class RepairService(
    IRepairRequestRepository repairRepository,
    INotificationRepository notificationRepository) : IRepairService
{
    public async Task<RepairRequestDto> CreateAsync(CreateRepairRequestDto request, CancellationToken cancellationToken = default)
    {
        var repairRequest = new RepairRequest
        {
            CustomerName = request.CustomerName.Trim(),
            CustomerPhone = request.CustomerPhone.Trim(),
            CustomerEmail = request.CustomerEmail.Trim(),
            PhoneBrand = request.PhoneBrand.Trim(),
            PhoneModel = request.PhoneModel.Trim(),
            RepairService = request.RepairService.Trim(),
            IssueDescription = request.IssueDescription.Trim(),
            PreferredDateUtc = request.PreferredDateUtc
        };

        await repairRepository.AddAsync(repairRequest, cancellationToken);

        await notificationRepository.AddAsync(new AdminNotification
        {
            Title = "New Repair Request",
            Message = $"{repairRequest.CustomerName} requested {repairRequest.RepairService} for {repairRequest.PhoneBrand} {repairRequest.PhoneModel}.",
            Type = "Repair",
            ReferenceId = repairRequest.Id
        }, cancellationToken);

        return Map(repairRequest);
    }

    public async Task<IReadOnlyList<RepairRequestDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var requests = await repairRepository.GetAllAsync(cancellationToken);
        return requests.Select(Map).ToList();
    }

    public async Task<bool> UpdateStatusAsync(int id, string status, CancellationToken cancellationToken = default)
    {
        var request = await repairRepository.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return false;
        }

        if (!Enum.TryParse<RequestStatus>(status, true, out var parsedStatus))
        {
            throw new InvalidOperationException("Unsupported request status.");
        }

        request.Status = parsedStatus;
        request.UpdatedAtUtc = DateTime.UtcNow;
        await repairRepository.UpdateAsync(request, cancellationToken);
        return true;
    }

    private static RepairRequestDto Map(RepairRequest request) =>
        new()
        {
            Id = request.Id,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            CustomerEmail = request.CustomerEmail,
            PhoneBrand = request.PhoneBrand,
            PhoneModel = request.PhoneModel,
            RepairService = request.RepairService,
            IssueDescription = request.IssueDescription,
            Status = request.Status.ToString(),
            PreferredDateUtc = request.PreferredDateUtc,
            CreatedAtUtc = request.CreatedAtUtc
        };
}
