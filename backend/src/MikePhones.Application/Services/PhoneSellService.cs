using System.Text.Json;
using MikePhones.Application.DTOs.SellPhones;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;

namespace MikePhones.Application.Services;

public class PhoneSellService(
    IPhoneSellRequestRepository sellRequestRepository,
    INotificationRepository notificationRepository) : IPhoneSellService
{
    public async Task<PhoneSellRequestDto> CreateAsync(CreatePhoneSellRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<PhoneCondition>(request.Condition, true, out var condition))
        {
            throw new InvalidOperationException("Unsupported phone condition.");
        }

        var sellRequest = new PhoneSellRequest
        {
            CustomerName = request.CustomerName.Trim(),
            CustomerPhone = request.CustomerPhone.Trim(),
            CustomerEmail = request.CustomerEmail.Trim(),
            PhoneBrand = request.PhoneBrand.Trim(),
            PhoneModel = request.PhoneModel.Trim(),
            StorageSize = request.StorageSize.Trim(),
            Condition = condition,
            ExpectedPrice = request.ExpectedPrice,
            AdditionalNotes = request.AdditionalNotes.Trim(),
            ImageUrlsJson = JsonSerializer.Serialize(request.ImageUrls.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList())
        };

        await sellRequestRepository.AddAsync(sellRequest, cancellationToken);

        await notificationRepository.AddAsync(new AdminNotification
        {
            Title = "New Phone Sell Request",
            Message = $"{sellRequest.CustomerName} wants to sell a {sellRequest.PhoneBrand} {sellRequest.PhoneModel}.",
            Type = "SellPhone",
            ReferenceId = sellRequest.Id
        }, cancellationToken);

        return Map(sellRequest);
    }

    public async Task<IReadOnlyList<PhoneSellRequestDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var requests = await sellRequestRepository.GetAllAsync(cancellationToken);
        return requests.Select(Map).ToList();
    }

    public async Task<bool> UpdateStatusAsync(int id, string status, CancellationToken cancellationToken = default)
    {
        var request = await sellRequestRepository.GetByIdAsync(id, cancellationToken);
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
        await sellRequestRepository.UpdateAsync(request, cancellationToken);
        return true;
    }

    private static PhoneSellRequestDto Map(PhoneSellRequest request) =>
        new()
        {
            Id = request.Id,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            CustomerEmail = request.CustomerEmail,
            PhoneBrand = request.PhoneBrand,
            PhoneModel = request.PhoneModel,
            StorageSize = request.StorageSize,
            Condition = request.Condition.ToString(),
            ExpectedPrice = request.ExpectedPrice,
            ImageUrls = SafeParseUrls(request.ImageUrlsJson),
            AdditionalNotes = request.AdditionalNotes,
            Status = request.Status.ToString(),
            CreatedAtUtc = request.CreatedAtUtc
        };

    private static List<string> SafeParseUrls(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }
}
