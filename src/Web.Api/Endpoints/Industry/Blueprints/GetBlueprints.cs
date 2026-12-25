using Application.Abstractions.Messaging;
using Application.Industry.Blueprints;
using Application.Industry.Blueprints.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Industry.Blueprints;

internal sealed class GetBlueprints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("blueprints", async (
            Guid userId,
            IQueryHandler<GetBlueprintsQuery, List<BlueprintResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetBlueprintsQuery();

            Result<List<BlueprintResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Blueprints)
        .Produces<List<BlueprintResponse>>();
    }
}
