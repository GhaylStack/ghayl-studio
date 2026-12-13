using Mediator;

namespace GhaylStudio.Modules.Notifications.Contracts.v1.Queries;

/// <summary>Bell badge count — number of caller's unread notifications.</summary>
public sealed record GetUnreadCountQuery : IQuery<int>;
