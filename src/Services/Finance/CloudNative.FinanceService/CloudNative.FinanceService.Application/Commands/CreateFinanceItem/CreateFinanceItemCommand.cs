using MediatR;
using CloudNative.FinanceService.Application.DTOs;

namespace CloudNative.FinanceService.Application.Commands.CreateFinanceItem;

public record CreateFinanceItemCommand(
    string  Name,
    string  Description,
    decimal Amount,
    string  Currency = "USD") : IRequest<FinanceItemDto>;
