using MediatR;
using CloudNative.FinanceService.Application.DTOs;

namespace CloudNative.FinanceService.Application.Queries.GetFinanceItem;

public record GetFinanceItemQuery(int Id) : IRequest<FinanceItemDto?>;
