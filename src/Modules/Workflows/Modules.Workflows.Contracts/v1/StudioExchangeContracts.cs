using System.Text.Json.Serialization;

namespace GhaylStudio.Modules.Workflows.Contracts.v1;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record StudioBundle(string Payload, string Signature);

public sealed record StudioRelease(int Format, string Environment, string Tenant, Guid UnitId, Guid FormId,
    Guid CollectionId, int Edition, string Subject, IReadOnlyList<StudioField> Fields);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record StudioPromotion(Guid VersionId, StudioBundle Bundle);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record StudioLookup(Guid VersionId, string Source);

public sealed record StudioSource(string Id, string Kind);
