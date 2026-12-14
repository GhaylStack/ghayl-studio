using GhaylStudio.Framework.Core.Context;
using GhaylStudio.Framework.Core.Exceptions;
using GhaylStudio.Framework.Storage.Services;
using GhaylStudio.Modules.Files.Contracts;
using GhaylStudio.Modules.Files.Contracts.v1.DTOs;
using GhaylStudio.Modules.Files.Contracts.v1.Queries;
using GhaylStudio.Modules.Files.Data;
using GhaylStudio.Modules.Files.Domain;
using GhaylStudio.Modules.Files.Features.v1.Internal;
using GhaylStudio.Modules.Files.Localization;
using GhaylStudio.Modules.Files.Services;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace GhaylStudio.Modules.Files.Features.v1.GetFileMetadata;

public sealed class GetFileMetadataQueryHandler(
    FilesDbContext db,
    FileAccessPolicyRegistry policies,
    ICurrentUser currentUser,
    IStorageService storage)
    : IQueryHandler<GetFileMetadataQuery, FileAssetDto>
{
    public async ValueTask<FileAssetDto> Handle(GetFileMetadataQuery q, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(q);

        var f = await db.FileAssets.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == q.FileAssetId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException("file not found").Localized<FilesResources>("Files.FileNotFound");

        var userId = currentUser.GetUserId().ToString();
        // don't leak existence on missing policy
        var policy = policies.Resolve(f.OwnerType)
            ?? throw new NotFoundException("file not found").Localized<FilesResources>("Files.FileNotFound");

        var ctx = new FileAccessContext(f.Id, f.OwnerType, f.OwnerId, f.CreatedByUserId, (int)f.Visibility);
        if (!await policy.CanReadAsync(ctx, userId, cancellationToken).ConfigureAwait(false))
        {
            throw new NotFoundException("file not found").Localized<FilesResources>("Files.FileNotFound");
        }

        // Public files get a durable URL safe to persist long-term, while private files mint a
        // short-lived presigned GET on demand via the auth-gated url endpoint.
        var publicUrl = f.Visibility == Visibility.Public
            ? storage.BuildPublicUrl(f.StorageKey)
            : null;

        return FileAssetMapper.ToDto(f, publicUrl);
    }
}
