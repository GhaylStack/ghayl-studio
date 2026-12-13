using GhaylStudio.Modules.Identity.Contracts.DTOs;
using Mediator;

namespace GhaylStudio.Modules.Identity.Contracts.v1.Impersonation.EndImpersonation;

public sealed record EndImpersonationCommand() : ICommand<TokenResponse>;
