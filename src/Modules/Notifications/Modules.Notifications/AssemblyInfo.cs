using System.Runtime.CompilerServices;
using GhaylStudio.Framework.Web.Modules;

[assembly: GhaylModule(typeof(GhaylStudio.Modules.Notifications.NotificationsModule), 750)]
[assembly: InternalsVisibleTo("Notifications.Tests")]
[assembly: InternalsVisibleTo("Integration.Tests")]
