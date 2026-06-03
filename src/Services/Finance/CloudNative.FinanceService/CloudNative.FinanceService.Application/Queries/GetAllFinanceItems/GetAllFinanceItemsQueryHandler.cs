using MediatR;
using CloudNative.FinanceService.Application.DTOs;
using CloudNative.FinanceService.Domain.Repositories;

namespace CloudNative.FinanceService.Application.Queries.GetAllFinanceItems;

public sealed class GetAllFinanceItemsQueryHandler(IFinanceRepository repository)
    : IRequestHandler<GetAllFinanceItemsQuery, IReadOnlyList<FinanceItemDto>>
{
    public async Task<IReadOnlyList<FinanceItemDto>> Handle(GetAllFinanceItemsQuery request, CancellationToken ct)
    {
        var items = await repository.ListAllAsync(ct);
        return items.Select(x => x.ToDto()).ToList();
    }
}
