using GhaylStudio.Modules.Billing.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Billing.Contracts.v1.Invoices;

public sealed record GetInvoiceByIdQuery(Guid InvoiceId) : IQuery<InvoiceDto>;
