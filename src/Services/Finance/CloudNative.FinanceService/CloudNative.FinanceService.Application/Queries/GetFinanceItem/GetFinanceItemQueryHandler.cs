using MediatR;
using CloudNative.FinanceService.Application.DTOs;
using CloudNative.FinanceService.Domain.Repositories;

namespace CloudNative.FinanceService.Application.Queries.GetFinanceItem;

public sealed class GetFinanceItemQueryHandler(IFinanceRepository repository)
    : IRequestHandler<GetFinanceItemQuery, FinanceItemDto?>
{
    public async Task<FinanceItemDto?> Handle(GetFinanceItemQuery request, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(request.Id, ct);
        return item?.ToDto();
    }
}
