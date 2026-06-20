using MediatR;
using CloudNative.FinanceService.Domain.Exceptions;
using CloudNative.FinanceService.Domain.Repositories;

namespace CloudNative.FinanceService.Application.Commands.DeleteFinanceItem;

public sealed class DeleteFinanceItemCommandHandler(IFinanceRepository repository)
    : IRequestHandler<DeleteFinanceItemCommand>
{
    public async Task Handle(DeleteFinanceItemCommand request, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new FinanceDomainException($"FinanceItem {request.Id} not found.");

        await repository.DeleteAsync(item, ct);
    }
}
