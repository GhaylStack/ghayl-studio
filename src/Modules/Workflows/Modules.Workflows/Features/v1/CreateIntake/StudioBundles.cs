using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using GhaylStudio.Modules.Workflows.Contracts.v1;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public static class StudioBundles
{
    private static readonly JsonSerializerOptions Strict = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 10
    };

    internal static bool Identifier(string? value) => value is { Length: > 0 and <= 64 } &&
        value.All(x => char.IsAsciiLetterOrDigit(x) || x is '-' or '_');

    private static bool Portable(StudioRelease release) => release.Format == 1 && release.Edition > 0 &&
        release.FormId != Guid.Empty && release.CollectionId != Guid.Empty && release.UnitId != Guid.Empty &&
        Identifier(release.Environment) && !string.IsNullOrWhiteSpace(release.Tenant) &&
        release.Fields is { Count: >= 1 and <= 12 } &&
        release.Fields.All(f => f is { RelatedCollection: null, Value: null } && f.Kind != "reference") &&
        new CreateIntakeCommandValidator().Validate(new CreateIntakeCommand(release.UnitId, release.FormId, release.Subject, null, release.Fields)).IsValid;

    public static StudioBundle Sign(StudioRelease release, string privateKey)
    {
        ArgumentNullException.ThrowIfNull(release);
        if (!Portable(release)) throw WorkflowWriter.Conflict();
        using var key = ECDsa.Create();
        var bytes = Convert.FromBase64String(privateKey);
        try
        {
            key.ImportPkcs8PrivateKey(bytes, out int read);
            if (read != bytes.Length || key.KeySize != 256) throw WorkflowWriter.Conflict();
            var payload = JsonSerializer.SerializeToUtf8Bytes(release, Strict);
            if (payload.Length > 128 * 1024) throw WorkflowWriter.Conflict();
            return new(Convert.ToBase64String(payload), Convert.ToBase64String(key.SignData(payload, HashAlgorithmName.SHA256)));
        }
        finally { CryptographicOperations.ZeroMemory(bytes); }
    }

    public static StudioRelease Verify(StudioBundle bundle, string publicKey, string environment, string tenant, Guid unit)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        if (bundle.Payload is not { Length: > 0 and <= 174764 } || bundle.Signature is not { Length: 88 })
            throw WorkflowWriter.Conflict();
        using var key = ECDsa.Create();
        var bytes = Convert.FromBase64String(publicKey);
        key.ImportSubjectPublicKeyInfo(bytes, out int read);
        var payload = Convert.FromBase64String(bundle.Payload);
        if (read != bytes.Length || key.KeySize != 256 || payload.Length > 128 * 1024 ||
            !key.VerifyData(payload, Convert.FromBase64String(bundle.Signature), HashAlgorithmName.SHA256))
            throw WorkflowWriter.Conflict();
        var result = JsonSerializer.Deserialize<StudioRelease>(payload, Strict);
        if (result == null || result.Tenant != tenant || result.UnitId != unit || result.Environment != environment ||
            !Portable(result)) throw WorkflowWriter.Conflict();
        return result;
    }
}
