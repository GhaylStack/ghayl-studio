using System.Runtime.CompilerServices;
using GhaylStudio.Framework.Web.Modules;

[assembly: GhaylModule(typeof(GhaylStudio.Modules.Chat.ChatModule), 800)]
[assembly: InternalsVisibleTo("Chat.Tests")]
[assembly: InternalsVisibleTo("Integration.Tests")]
