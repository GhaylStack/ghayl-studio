using GhaylStudio.Framework.Shared.Persistence;
using GhaylStudio.Modules.Catalog.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Catalog.Contracts.v1.Categories;

public sealed record ListTrashedCategoriesQuery(int PageNumber = 1, int PageSize = 20)
    : IQuery<PagedResponse<CategoryDto>>;
