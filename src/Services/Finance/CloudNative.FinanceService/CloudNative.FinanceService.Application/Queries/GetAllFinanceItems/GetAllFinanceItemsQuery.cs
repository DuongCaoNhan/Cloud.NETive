using MediatR;
using CloudNative.FinanceService.Application.DTOs;

namespace CloudNative.FinanceService.Application.Queries.GetAllFinanceItems;

public record GetAllFinanceItemsQuery : IRequest<IReadOnlyList<FinanceItemDto>>;
