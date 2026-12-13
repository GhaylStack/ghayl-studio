using GhaylStudio.Framework.Core;
using GhaylStudio.Modules.Identity.Domain;
using GhaylStudio.Framework.Storage;
using Xunit;

namespace Identity.Tests;

public sealed class StoredNameTests
{
    [Fact]
    public void IdentityNamesRemainStableForExistingRecords()
    {
        Assert.Equal("FshUser", StoredNameAttribute.For(typeof(GhaylUser)));
        Assert.Equal("FshRole", StoredNameAttribute.For(typeof(GhaylRole)));
        Assert.Equal("FshRoleClaim", StoredNameAttribute.For(typeof(GhaylRoleClaim)));
        Assert.Equal("fshuser", StorageUploadKeys.FolderFor<GhaylUser>());
        Assert.Equal(nameof(StoredNameTests), StoredNameAttribute.For(typeof(StoredNameTests)));
    }
}
