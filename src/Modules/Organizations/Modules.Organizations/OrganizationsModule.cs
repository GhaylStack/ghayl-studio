using GhaylStudio.Modules.Reporting.Contracts;
using GhaylStudio.Modules.Organizations.Reporting;
using GhaylStudio.Modules.Organizations.Features.v1.RevokeScopeGrant;
using GhaylStudio.Modules.Organizations.Features.v1.AddScopeGrant;
using GhaylStudio.Modules.Organizations.Features.v1.EndMembership;
using GhaylStudio.Modules.Organizations.Features.v1.AddMembership;
using GhaylStudio.Modules.Organizations.Features.v1.SetUnitActivity;
using GhaylStudio.Modules.Organizations.Features.v1.MoveUnit;
using GhaylStudio.Modules.Organizations.Features.v1.UpdateUnit;
using GhaylStudio.Modules.Organizations.Features.v1.CreateUnit;
using GhaylStudio.Modules.Organizations.Features.v1.SaveUnitType;
using GhaylStudio.Modules.Organizations.Features.v1.GetUnitHistory;
using GhaylStudio.Modules.Organizations.Features.v1.GetScopeGrants;
using GhaylStudio.Modules.Organizations.Features.v1.GetMemberships;
using GhaylStudio.Modules.Organizations.Features.v1.GetUnit;
using GhaylStudio.Modules.Organizations.Features.v1.GetUnitTree;
using GhaylStudio.Modules.Organizations.Features.v1.SearchUnits;
using GhaylStudio.Modules.Organizations.Features.v1.ListUnitTypes;
using GhaylStudio.Modules.Organizations.Features.v1.GetOrganizationCapabilities;
using Asp.Versioning;
using GhaylStudio.Framework.Persistence;
using GhaylStudio.Framework.Shared.Constants;
using GhaylStudio.Framework.Web.Modules;
using GhaylStudio.Modules.Organizations.Authorization;
using GhaylStudio.Modules.Organizations.Contracts;
using GhaylStudio.Modules.Organizations.Contracts.Authorization;
using GhaylStudio.Modules.Organizations.Data;
using GhaylStudio.Modules.Organizations.Features;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

[assembly: GhaylModule(typeof(GhaylStudio.Modules.Organizations.OrganizationsModule), 900)]

namespace GhaylStudio.Modules.Organizations;

public sealed class OrganizationsModule : IModule
{
    public void ConfigureServices(IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.AddScoped<IReportDirectoryScope, DirectoryScope>();
        PermissionConstants.Register(OrganizationsPermissions.All);
        builder.Services.AddHeroDbContext<OrganizationsDbContext>();
        builder.Services.AddScoped<IDbInitializer, OrganizationsDbInitializer>();
        builder.Services.AddScoped<OrganizationAccess>();
        builder.Services.AddScoped<IOrganizationAccess>(sp => sp.GetRequiredService<OrganizationAccess>());
        builder.Services.AddScoped<IOrganizationDuty>(sp => sp.GetRequiredService<OrganizationAccess>());
        builder.Services.AddScoped<IOrganizationParticipants>(sp => sp.GetRequiredService<OrganizationAccess>());
        builder.Services.AddScoped<OrganizationWriter>();
        builder.Services.AddHealthChecks().AddDbContextCheck<OrganizationsDbContext>("db:organizations");
    }

    public void ConfigureMiddleware(IApplicationBuilder app) { }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        var versionSet = endpoints.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).ReportApiVersions().Build();
        var group = endpoints.MapGroup("api/v{version:apiVersion}/organizations")
            .WithTags("Organizations").WithApiVersionSet(versionSet).RequireAuthorization();

        group.MapGetOrganizationCapabilitiesEndpoint();
        group.MapListUnitTypesEndpoint();
        group.MapSearchUnitsEndpoint();
        group.MapGetUnitTreeEndpoint();
        group.MapGetUnitEndpoint();
        group.MapGetMembershipsEndpoint();
        group.MapGetScopeGrantsEndpoint();
        group.MapGetUnitHistoryEndpoint();
        group.MapSetUnitTypeEndpoint();
        group.MapCreateUnitEndpoint();
        group.MapUpdateUnitEndpoint();
        group.MapSetUnitParentEndpoint();
        group.MapSetUnitActivityEndpoint();
        group.MapAddMembershipEndpoint();
        group.MapEndMembershipEndpoint();
        group.MapAddScopeGrantEndpoint();
        group.MapRevokeScopeGrantEndpoint();
    }
}
