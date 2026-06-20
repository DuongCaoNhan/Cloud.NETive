using MediatR;
using CloudNative.FinanceService.Application.DTOs;
using CloudNative.FinanceService.Domain.Exceptions;
using CloudNative.FinanceService.Domain.Repositories;
using CloudNative.FinanceService.Domain.ValueObjects;

namespace CloudNative.FinanceService.Application.Commands.UpdateFinanceItem;

public sealed class UpdateFinanceItemCommandHandler(IFinanceRepository repository)
    : IRequestHandler<UpdateFinanceItemCommand, FinanceItemDto>
{
    public async Task<FinanceItemDto> Handle(UpdateFinanceItemCommand request, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new FinanceDomainException($"FinanceItem {request.Id} not found.");

        item.UpdateDetails(request.Name, request.Description);
        item.UpdateAmount(Money.Create(request.Amount, request.Currency));

        await repository.UpdateAsync(item, ct);
        return item.ToDto();
    }
}
