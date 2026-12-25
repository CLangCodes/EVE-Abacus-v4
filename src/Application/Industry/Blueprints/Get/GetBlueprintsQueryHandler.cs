using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Industry.Blueprints.Get;

internal sealed class GetBlueprintsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetBlueprintsQuery, List<BlueprintResponse>>
{
    public async Task<Result<List<BlueprintResponse>>> Handle(GetBlueprintsQuery query, CancellationToken cancellationToken)
    {
        List<BlueprintResponse> Blueprints = await context.Blueprints
            .Select(BlueprintItem => new BlueprintResponse
            {
                BlueprintTypeId = BlueprintItem.TypeId,
                BlueprintName = BlueprintItem.TypeName
            })
            .ToListAsync(cancellationToken);

        return Blueprints;
    }
}
