using Asp.Versioning;
using GhaylStudio.Framework.Eventing;
using GhaylStudio.Framework.Persistence;
using GhaylStudio.Framework.Shared.Constants;
using GhaylStudio.Framework.Web.Modules;
using GhaylStudio.Modules.Catalog.Authorization;
using GhaylStudio.Modules.Catalog.Contracts.Authorization;
using GhaylStudio.Modules.Catalog.Data;
using GhaylStudio.Modules.Files.Contracts;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.CreateBrand;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.DeleteBrand;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.GetBrandById;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.ListTrashedBrands;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.RestoreBrand;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.SearchBrands;
using GhaylStudio.Modules.Catalog.Features.v1.Brands.UpdateBrand;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.CreateCategory;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.DeleteCategory;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.GetCategoryById;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.GetCategoryTree;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.ListTrashedCategories;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.RestoreCategory;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.SearchCategories;
using GhaylStudio.Modules.Catalog.Features.v1.Categories.UpdateCategory;
using GhaylStudio.Modules.Catalog.Features.v1.Products.AddProductImage;
using GhaylStudio.Modules.Catalog.Features.v1.Products.AdjustProductStock;
using GhaylStudio.Modules.Catalog.Features.v1.Products.ChangeProductPrice;
using GhaylStudio.Modules.Catalog.Features.v1.Products.CreateProduct;
using GhaylStudio.Modules.Catalog.Features.v1.Products.DeleteProduct;
using GhaylStudio.Modules.Catalog.Features.v1.Products.GetProductById;
using GhaylStudio.Modules.Catalog.Features.v1.Products.ListTrashedProducts;
using GhaylStudio.Modules.Catalog.Features.v1.Products.RemoveProductImage;
using GhaylStudio.Modules.Catalog.Features.v1.Products.ReorderProductImages;
using GhaylStudio.Modules.Catalog.Features.v1.Products.RestoreProduct;
using GhaylStudio.Modules.Catalog.Features.v1.Products.SearchProducts;
using GhaylStudio.Modules.Catalog.Features.v1.Products.SetProductThumbnail;
using GhaylStudio.Modules.Catalog.Features.v1.Products.UpdateProduct;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

[assembly: GhaylModule(typeof(GhaylStudio.Modules.Catalog.CatalogModule), 600)]

namespace GhaylStudio.Modules.Catalog;

public sealed class CatalogModule : IModule
{
    public void ConfigureServices(IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        PermissionConstants.Register(CatalogPermissions.All);

        builder.Services.AddHeroDbContext<CatalogDbContext>();
        builder.Services.AddScoped<IDbInitializer, CatalogDbInitializer>();

        // OwnerType=Product policy for Files module attachments (product images).
        builder.Services.AddScoped<IFileAccessPolicy, ProductFileAccessPolicy>();

        // Keeps persisted product-image URLs pointing at their FileAsset when Files moves its object.
        builder.Services.AddIntegrationEventHandlers(typeof(CatalogModule).Assembly);

        builder.Services.AddHealthChecks()
            .AddDbContextCheck<CatalogDbContext>(
                name: "db:catalog",
                failureStatus: HealthStatus.Unhealthy);
    }

    public void ConfigureMiddleware(IApplicationBuilder app)
    {
        // No custom middleware needed
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var versionSet = endpoints.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1))
            .ReportApiVersions()
            .Build();

        var group = endpoints
            .MapGroup("api/v{version:apiVersion}/catalog")
            .WithTags("Catalog")
            .WithApiVersionSet(versionSet)
            .RequireAuthorization();

        // Trash routes registered first so the literal `/trash` segment wins
        // over the catch-all `/{id:guid}`.
        group.MapListTrashedBrandsEndpoint();
        group.MapRestoreBrandEndpoint();
        group.MapCreateBrandEndpoint();
        group.MapUpdateBrandEndpoint();
        group.MapDeleteBrandEndpoint();
        group.MapGetBrandByIdEndpoint();
        group.MapSearchBrandsEndpoint();

        // Category /tree and /trash must be registered before /{categoryId:guid}
        // so the literal routes win.
        group.MapGetCategoryTreeEndpoint();
        group.MapListTrashedCategoriesEndpoint();
        group.MapRestoreCategoryEndpoint();
        group.MapCreateCategoryEndpoint();
        group.MapUpdateCategoryEndpoint();
        group.MapDeleteCategoryEndpoint();
        group.MapGetCategoryByIdEndpoint();
        group.MapSearchCategoriesEndpoint();

        group.MapListTrashedProductsEndpoint();
        group.MapRestoreProductEndpoint();
        group.MapCreateProductEndpoint();
        group.MapUpdateProductEndpoint();
        group.MapDeleteProductEndpoint();
        group.MapChangeProductPriceEndpoint();
        group.MapAdjustProductStockEndpoint();

        // Product images — collection sub-resource under /products/{id}/images.
        group.MapAddProductImageEndpoint();
        group.MapRemoveProductImageEndpoint();
        group.MapSetProductThumbnailEndpoint();
        group.MapReorderProductImagesEndpoint();

        group.MapGetProductByIdEndpoint();
        group.MapSearchProductsEndpoint();
    }
}
