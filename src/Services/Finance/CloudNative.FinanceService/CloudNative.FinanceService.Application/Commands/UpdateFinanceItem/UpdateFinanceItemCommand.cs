using MediatR;
using CloudNative.FinanceService.Application.DTOs;

namespace CloudNative.FinanceService.Application.Commands.UpdateFinanceItem;

public record UpdateFinanceItemCommand(
    int     Id,
    string  Name,
    string  Description,
    decimal Amount,
    string  Currency = "USD") : IRequest<FinanceItemDto>;
