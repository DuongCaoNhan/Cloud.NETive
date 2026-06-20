using CloudNative.FinanceService.Domain.Entities;

namespace CloudNative.FinanceService.Application.DTOs;

/// <summary>Data Transfer Object — the only type the API layer ever sees.</summary>
public record FinanceItemDto(
    int      Id,
    string   Name,
    string   Description,
    decimal  Amount,
    string   Currency,
    string   Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>Mapping extension — keeps mapping logic in Application, away from Domain and API.</summary>
public static class FinanceItemMappings
{
    public static FinanceItemDto ToDto(this FinanceItem item) => new(
        item.Id,
        item.Name,
        item.Description,
        item.Amount.Amount,
        item.Amount.Currency,
        item.Status.ToString(),
        item.CreatedAt,
        item.UpdatedAt);
}
