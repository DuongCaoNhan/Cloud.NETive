using MediatR;

namespace CloudNative.FinanceService.Application.Commands.DeleteFinanceItem;

public record DeleteFinanceItemCommand(int Id) : IRequest;
