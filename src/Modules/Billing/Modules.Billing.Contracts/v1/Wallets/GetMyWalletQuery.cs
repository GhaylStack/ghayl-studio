using GhaylStudio.Modules.Billing.Contracts.Dtos;
using Mediator;

namespace GhaylStudio.Modules.Billing.Contracts.v1.Wallets;

public sealed record GetMyWalletQuery : IQuery<WalletDto>;
