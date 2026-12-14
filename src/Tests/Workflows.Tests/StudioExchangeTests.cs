using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using GhaylStudio.Framework.Core.Exceptions;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;
using Shouldly;
using Xunit;

namespace Workflows.Tests;

public sealed class StudioExchangeTests
{
    [Fact]
    public void Signature_pins_exact_payload_trusted_environment_tenant_unit_and_version()
    {
        using var owner = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        using var other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var secret = Convert.ToBase64String(owner.ExportPkcs8PrivateKey());
        var pin = Convert.ToBase64String(owner.ExportSubjectPublicKeyInfo());
        var unit = Guid.NewGuid();
        var field = new StudioField("Room", "القاعة", "text", null, "room");
        var release = new StudioRelease(1, "dev", "acme", unit, Guid.NewGuid(), Guid.NewGuid(), 3, "Design", [field]);
        var bundle = StudioBundles.Sign(release, secret);
        var verified = StudioBundles.Verify(bundle, pin, "dev", "acme", unit);
        verified.Fields.Single().ShouldBe(field);
        verified.Edition.ShouldBe(3);
        var payload = Convert.FromBase64String(bundle.Payload);
        payload[4] ^= 1;
        var altered = bundle with { Payload = Convert.ToBase64String(payload) };
        Should.Throw<CustomException>(() => StudioBundles.Verify(altered, pin, "dev", "acme", unit));
        Should.Throw<CustomException>(() => StudioBundles.Verify(bundle, pin, "dev", "acme", Guid.NewGuid()));
        Should.Throw<CustomException>(() => StudioBundles.Verify(bundle, pin, "dev", "globex", unit));
        Should.Throw<CustomException>(() => StudioBundles.Verify(bundle, pin, "prod", "acme", unit));
        Should.Throw<CustomException>(() => StudioBundles.Verify(bundle,
            Convert.ToBase64String(other.ExportSubjectPublicKeyInfo()), "dev", "acme", unit));
        Should.Throw<CustomException>(() => StudioBundles.Sign(release with { Format = 2 }, secret));
        Should.Throw<CustomException>(() => StudioBundles.Sign(release with { Fields = [field with { Value = "entry" }] }, secret));
        Should.Throw<CustomException>(() => StudioBundles.Sign(release with
        {
            Fields = [field with { Kind = "reference", RelatedCollection = Guid.NewGuid() }]
        }, secret));
    }

    [Fact]
    public void Https_catalog_decodes_bilingual_keys_and_rejects_unexpected_properties_offline()
    {
        var options = StudioConnectors.DecodeCatalog("""
            [{"key":"r1","english":"Room one","arabic":"القاعة الأولى"},
             {"key":"r2","english":"Room two","arabic":"القاعة الثانية"}]
            """u8);
        options.Count.ShouldBe(2);
        options[1].Arabic.ShouldBe("القاعة الثانية");
        Should.Throw<JsonException>(() => StudioConnectors.DecodeCatalog("""[{"unknown":true}]"""u8));
        Should.Throw<CustomException>(() => StudioConnectors.DecodeCatalog(new byte[32769]));
    }

    [Fact]
    public void Approved_lookup_contract_is_bounded_and_pinned_without_network_traffic()
    {
        var a = new StudioChoice("A", "North", "شمال");
        var b = new StudioChoice("B", "South", "جنوب");
        StudioConnectors.ValidOptions([a, b]).ShouldBeTrue();
        StudioConnectors.ValidOptions([a, b with { Key = "a" }]).ShouldBeFalse();
        StudioConnectors.ValidOptions([a, b with { Key = "SQL;" }]).ShouldBeFalse();
        StudioConnectors.ValidOptions([a, b with { Arabic = "" }]).ShouldBeFalse();
        StudioConnectors.ValidOptions(Enumerable.Range(0, 21).Select(i => new StudioChoice($"k{i}", $"North{i}", $"شمال{i}")).ToArray()).ShouldBeFalse();
        var uri = new Uri("https://catalog.example.test/choices");
        var publicPin = new IPAddress(new byte[] { 93, 184, 216, 34 });
        StudioConnectors.AllowedEndpoint(uri, publicPin).ShouldBeTrue();
        StudioConnectors.AllowedEndpoint(uri, IPAddress.Loopback).ShouldBeFalse();
        StudioConnectors.AllowedEndpoint(uri, IPAddress.IPv6Loopback).ShouldBeFalse();
        StudioConnectors.AllowedEndpoint(uri, new IPAddress(new byte[] { 169, 254, 169, 254 })).ShouldBeFalse();
        StudioConnectors.AllowedEndpoint(uri, new IPAddress(new byte[] { 10, 1, 1, 1 })).ShouldBeFalse();
        StudioConnectors.AllowedEndpoint(new Uri(uri, "?q=test"), publicPin).ShouldBeFalse();
        StudioConnectors.AllowedEndpoint(new Uri("http://catalog.example.test/choices"), publicPin).ShouldBeFalse();
        StudioConnectors.AllowedEndpoint(new Uri("https://catalog.example.test:8443/choices"), publicPin).ShouldBeFalse();
    }
}
