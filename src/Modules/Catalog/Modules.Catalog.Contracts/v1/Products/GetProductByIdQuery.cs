using GhaylStudio.Modules.Catalog.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Catalog.Contracts.v1.Products;

public sealed record GetProductByIdQuery(Guid ProductId) : IQuery<ProductDto>;
