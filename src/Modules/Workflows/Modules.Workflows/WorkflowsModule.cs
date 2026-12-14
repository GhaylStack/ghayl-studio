using Asp.Versioning;
using GhaylStudio.Framework.Persistence;
using GhaylStudio.Framework.Shared.Constants;
using GhaylStudio.Framework.Web.Modules;
using GhaylStudio.Modules.Files.Contracts;
using GhaylStudio.Modules.Organizations.Contracts;
using GhaylStudio.Modules.Workflows.Contracts;
using GhaylStudio.Modules.Workflows.Data;
using GhaylStudio.Modules.Workflows.Features;
using GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;
using GhaylStudio.Modules.Workflows.Features.v1.SaveWorkflowVersion;
using GhaylStudio.Modules.Workflows.Features.v1.ActivateWorkflowVersion;
using GhaylStudio.Modules.Workflows.Features.v1.CreateWorkflowRequest;
using GhaylStudio.Modules.Workflows.Features.v1.ActOnWorkflow;
using GhaylStudio.Modules.Workflows.Features.v1.GrantWorkflowDelegation;
using GhaylStudio.Modules.Workflows.Features.v1.RevokeWorkflowDelegation;
using GhaylStudio.Modules.Workflows.Features.v1.AttachWorkflowFile;
using GhaylStudio.Modules.Workflows.Features.v1.ListWorkflowDefinitions;
using GhaylStudio.Modules.Workflows.Features.v1.ListMyWorkflowRequests;
using GhaylStudio.Modules.Workflows.Features.v1.ListWorkflowUnits;
using GhaylStudio.Modules.Workflows.Features.v1.ListWorkflowTasks;
using GhaylStudio.Modules.Workflows.Features.v1.GetWorkflowRequest;
using GhaylStudio.Modules.Workflows.Features.v1.ListWorkflowDelegations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

[assembly: GhaylModule(typeof(GhaylStudio.Modules.Workflows.WorkflowsModule), 910)]

namespace GhaylStudio.Modules.Workflows;

public sealed class WorkflowsModule : IModule
{
    public void ConfigureServices(IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        PermissionConstants.Register(WorkflowPermissions.All);
        builder.Services.AddSingleton<IOrganizationScopePermissions, WorkflowScopePermissions>();
        builder.Services.AddScoped<IFileAccessPolicy, WorkflowFilePolicy>();
        builder.Services.AddHeroDbContext<WorkflowsDbContext>();
        builder.Services.AddScoped<IDbInitializer, WorkflowsDbInitializer>();
        builder.Services.AddScoped<WorkflowAccess>();
        builder.Services.AddScoped<WorkflowWriter>();
        builder.Services.AddHealthChecks().AddDbContextCheck<WorkflowsDbContext>("db:workflows");
    }

    public void ConfigureMiddleware(IApplicationBuilder app) { }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        var versions = endpoints.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).ReportApiVersions().Build();
        var group = endpoints.MapGroup("api/v{version:apiVersion}/workflows")
            .WithTags("Workflows").WithApiVersionSet(versions).RequireAuthorization();
        group.MapCreateWorkflowVersionEndpoint();
        group.MapSetActiveWorkflowVersionEndpoint();
        group.MapCreateWorkflowRequestEndpoint();
        group.MapSetWorkflowDecisionEndpoint();
        group.MapCreateWorkflowDelegationEndpoint();
        group.MapDeleteWorkflowDelegationEndpoint();
        group.MapAddWorkflowFileEndpoint();
        group.MapListWorkflowDefinitionsEndpoint();
        group.MapListMyWorkflowRequestsEndpoint();
        group.MapListWorkflowTasksEndpoint();
        group.MapListWorkflowUnitsEndpoint();
        group.MapGetWorkflowRequestEndpoint();
        group.MapListWorkflowDelegationsEndpoint();
        group.MapCreateIntakeEndpoint();
        group.MapListIntakesEndpoint();
        group.MapFindStudioRegisterEndpoint();
        group.MapStudioExchange();
    }
}

internal sealed class WorkflowScopePermissions : IOrganizationScopePermissions
{
    public IReadOnlyCollection<string> Permissions { get; } = WorkflowPermissions.All.Select(p => p.Name).ToArray();
}
