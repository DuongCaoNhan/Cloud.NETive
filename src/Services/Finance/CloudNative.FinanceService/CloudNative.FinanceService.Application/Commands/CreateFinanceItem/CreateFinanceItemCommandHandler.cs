using MediatR;
using CloudNative.FinanceService.Application.DTOs;
using CloudNative.FinanceService.Domain.Entities;
using CloudNative.FinanceService.Domain.Repositories;
using CloudNative.FinanceService.Domain.ValueObjects;

namespace CloudNative.FinanceService.Application.Commands.CreateFinanceItem;

public sealed class CreateFinanceItemCommandHandler(IFinanceRepository repository)
    : IRequestHandler<CreateFinanceItemCommand, FinanceItemDto>
{
    public async Task<FinanceItemDto> Handle(CreateFinanceItemCommand request, CancellationToken ct)
    {
        var money = Money.Create(request.Amount, request.Currency);
        var item  = FinanceItem.Create(request.Name, request.Description, money);

        await repository.AddAsync(item, ct);

        item.ClearDomainEvents(); // events dispatched; clear before returning
        return item.ToDto();
    }
}
