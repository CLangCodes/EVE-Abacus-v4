using Application.Abstractions.Messaging;
using Application.Users.Login.LoginWithPassword;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

internal sealed class Login : IEndpoint
{
    public sealed record Request(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/login", async (
            Request request,
            ICommandHandler<LoginWithPasswordCommand, LoginWithPasswordResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new LoginWithPasswordCommand(request.Email, request.Password);

            Result<LoginWithPasswordResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .AllowAnonymous()
        .Produces<LoginWithPasswordResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .WithTags(Tags.Users);
    }
}
