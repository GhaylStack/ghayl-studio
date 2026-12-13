using GhaylStudio.Modules.Workflows.Contracts.v1;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public static class CreateIntakeEndpoint
{
    // The transactional submission key compares content and rechecks scope on every retry.
    // Header-only response replay would skip both checks when a draft changes.
    internal static RouteHandlerBuilder MapCreateIntakeEndpoint(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapPost("/studio", async (CreateIntakeCommand command, IMediator mediator, CancellationToken ct) =>
            Results.Ok(await mediator.Send(command, ct).ConfigureAwait(false)))
            .WithName("CreateIntake");
}

public static class ListIntakesEndpoint
{
    internal static RouteHandlerBuilder MapListIntakesEndpoint(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/studio", async (Guid? requestId, bool? published, bool? register, Guid? before, bool? baseline, IMediator mediator, CancellationToken ct) =>
            Results.Ok(await mediator.Send(new ListIntakesQuery(requestId, published == true, register == true, before, baseline == true), ct).ConfigureAwait(false)))
            .WithName("ListIntakes");
}
