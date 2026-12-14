using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public static class StudioConnectors
{
    private const int MaxBytes = 32768;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 4
    };

    public static bool AllowedEndpoint(Uri? endpoint, IPAddress? address)
    {
        if (endpoint == null || !endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.Port != 443 || endpoint.HostNameType != UriHostNameType.Dns ||
            endpoint.UserInfo.Length != 0 || endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0 ||
            endpoint.IsLoopback || address?.AddressFamily != AddressFamily.InterNetwork) return false;
        var ip = address.GetAddressBytes();
        return ip[0] is > 0 and < 224 and not 10 and not 127 &&
            !(ip[0] == 100 && ip[1] is >= 64 and <= 127) &&
            !(ip[0] == 169 && ip[1] == 254) &&
            !(ip[0] == 172 && ip[1] is >= 16 and <= 31) &&
            !(ip[0] == 192 && ip[1] is 0 or 88 or 168) &&
            !(ip[0] == 198 && ip[1] is 18 or 19 or 51) &&
            !(ip[0] == 203 && ip[1] == 0) &&
            !(ip[0] == 168 && ip[1] == 63 && ip[2] == 129 && ip[3] == 16); // Platform virtual service address.
    }

    public static bool ValidOptions(IReadOnlyList<StudioChoice> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var field = new StudioField("Option", "خيار", "choice", null, "source", true, options);
        var command = new CreateIntakeCommand(Guid.NewGuid(), Guid.NewGuid(), "Lookup", null, [field]);
        return new CreateIntakeCommandValidator().Validate(command).IsValid;
    }

    internal static async Task<IReadOnlyList<StudioChoice>> ReadAsync(IConfiguration config, IConfigurationSection source,
        string tenant, Guid unit, CancellationToken ct)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(6));
        try
        {
            var result = source["Kind"] == "Postgres"
                ? await SqlAsync(config, source, tenant, unit, deadline.Token).ConfigureAwait(false)
                : await HttpAsync(source, deadline.Token).ConfigureAwait(false);
            if (ValidOptions(result)) return result;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Provider errors may contain connection details or returned values.
        }
        throw WorkflowWriter.Conflict();
    }

    private static async Task<List<StudioChoice>> SqlAsync(IConfiguration config, IConfigurationSection source,
        string tenant, Guid unit, CancellationToken ct)
    {
        var name = source["ConnectionName"];
        if (!StudioBundles.Identifier(name)) throw WorkflowWriter.Missing();
        var connection = new NpgsqlConnectionStringBuilder(config.GetConnectionString(name!) ?? throw WorkflowWriter.Missing())
        {
            Timeout = 4, CommandTimeout = 4, Pooling = false, Enlist = false, IncludeErrorDetail = false
        };
        if (connection.SslMode != SslMode.VerifyFull && connection.Host is not ("localhost" or "127.0.0.1" or "::1"))
            throw WorkflowWriter.Conflict();
        await using var db = new NpgsqlConnection(connection.ConnectionString);
        await db.OpenAsync(ct).ConfigureAwait(false);
        await using var tx = await db.BeginTransactionAsync(ct).ConfigureAwait(false);
        await using var command = db.CreateCommand();
        command.Transaction = tx;
        command.CommandText = "SET TRANSACTION READ ONLY";
        await command.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        command.CommandText = """
            SELECT left(code,65), left(label_en,61), left(label_ar,61)
            FROM studio_lookup.options
            WHERE tenant_id = $1 AND unit_id = $2
            ORDER BY code LIMIT 21
            """;
        command.Parameters.AddWithValue(tenant);
        command.Parameters.AddWithValue(unit);
        await using var reader = await command.ExecuteReaderAsync(ct).ConfigureAwait(false);
        List<StudioChoice> rows = [];
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            rows.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2)));
        return rows;
    }

    public static IReadOnlyList<StudioChoice> DecodeCatalog(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length > MaxBytes) throw WorkflowWriter.Conflict();
        var rows = JsonSerializer.Deserialize<List<StudioChoice>>(bytes, Json);
        return rows != null && ValidOptions(rows) ? rows : throw WorkflowWriter.Conflict();
    }

    private static async Task<IReadOnlyList<StudioChoice>> HttpAsync(IConfigurationSection source, CancellationToken ct)
    {
        if (!Uri.TryCreate(source["Endpoint"], UriKind.Absolute, out var uri) ||
            !IPAddress.TryParse(source["Address"], out var address) || !AllowedEndpoint(uri, address))
            throw WorkflowWriter.Missing();
        using var handler = new SocketsHttpHandler
        {
            UseProxy = false, AllowAutoRedirect = false, UseCookies = false, MaxResponseHeadersLength = 8,
            ActivityHeadersPropagator = null,
            ConnectCallback = async (_, token) =>
            {
                var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    await socket.ConnectAsync(address, 443, token).ConfigureAwait(false);
                    return new NetworkStream(socket, ownsSocket: true);
                }
                catch { socket.Dispose(); throw; }
            }
        };
        using var client = new HttpClient(handler) { MaxResponseContentBufferSize = MaxBytes };
        using var response = await client.GetAsync(uri, ct).ConfigureAwait(false);
        if (response.StatusCode != HttpStatusCode.OK || response.Content.Headers.ContentType?.MediaType != "application/json")
            throw WorkflowWriter.Conflict();
        var bytes = await response.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
        return DecodeCatalog(bytes);
    }
}
