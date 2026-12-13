using GhaylStudio.Modules.Identity.Contracts.Services;
using GhaylStudio.Framework.Eventing.Abstractions;
using GhaylStudio.Framework.Web.Realtime;
using GhaylStudio.Modules.Notifications.Data;
using GhaylStudio.Modules.Notifications.Domain;
using GhaylStudio.Modules.Workflows.Contracts.Events;
using Microsoft.AspNetCore.SignalR;

namespace GhaylStudio.Modules.Notifications.IntegrationEventHandlers;

public sealed class WorkflowNotificationEventHandler(NotificationsDbContext db, IHubContext<AppHub> hub, IMobileNotificationDelivery? push = null)
    : IIntegrationEventHandler<WorkflowNotificationEvent>
{
    public async Task HandleAsync(WorkflowNotificationEvent @event, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(@event);
        var item = Notification.Create(@event.RecipientId.ToString(), "workflow.decision", "Workflow request updated",
            @event.Action, $"/workflows/requests/{@event.RequestId}", @event.Source,
            new { @event.RequestId, @event.Action, @event.Revision }, @event.Id);
        await NotificationDelivery.DeliverAsync(db, hub, @event.TenantId, item, ct, push).ConfigureAwait(false);
    }
}
