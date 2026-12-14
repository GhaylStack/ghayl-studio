using System.Text.Json;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;
using Shouldly;
using Xunit;

namespace Workflows.Tests;

public sealed class StudioRegisterTests
{
    private static async IAsyncEnumerable<(Guid, string, string)> Records()
    {
        await Task.Yield();
        for (int i = 0; i < 126; i++)
        {
            StudioField[] fields =
            [
                new("Equipment", "المعدات", "text", i < 100 ? $"Code-{i}" : $"Batch-{i}"),
                new("Condition", "الحالة", "choice", "ok", "state", Choices:
                    [new("ok", "Ready", "جاهز"), new("bad", "Broken", "تالف")]),
                new("Confidential", "داخلي", "text", "private-sample", HideFromRegister: true)
            ];
            yield return (Guid.Empty, "Inspection", JsonSerializer.Serialize(fields));
        }
    }

    [Theory]
    [InlineData("Equipment", "Batch-", 26)]
    [InlineData("Equipment", "Inspection", 0)]
    [InlineData("Equipment", "Equipment", 0)]
    [InlineData("state", "Batch-", 0)]
    [InlineData("state", "جاهز", 126)]
    [InlineData("state", "READY", 126)]
    [InlineData("state", "Broken", 0)]
    [InlineData("state", "", 126)]
    [InlineData("Confidential", "private-sample", 0)]
    [InlineData("Confidential", "", 0)]
    [InlineData("missing", "", 0)]
    public async Task Column_search_counts_only_matching_public_values_before_paging(string key, string term, int expected)
    {
        var result = await StudioRegisterPage.ReadAsync(Records(), term, 2, key, TestContext.Current.CancellationToken);
        result.Total.ShouldBe(expected);
        result.Rows.Count.ShouldBe(Math.Clamp(expected - 25, 0, 25));
        result.Rows.SelectMany(r => r).ShouldNotContain(f => f.HideFromRegister);
    }

    [Fact]
    public async Task Filters_before_paging_across_the_original_limit_and_keeps_exact_totals()
    {
        var first = await StudioRegisterPage.ReadAsync(Records(), " bAtCh- ", 1, TestContext.Current.CancellationToken);
        first.Total.ShouldBe(26);
        first.Rows.Count.ShouldBe(first.PageSize);
        first.Rows[0][0].Value.ShouldBe("Batch-100");
        first.Rows[^1][0].Value.ShouldBe("Batch-124");
        var second = await StudioRegisterPage.ReadAsync(Records(), "Batch-", 2, TestContext.Current.CancellationToken);
        second.Total.ShouldBe(26);
        second.Rows.Single()[0].Value.ShouldBe("Batch-125");
        var beyond = await StudioRegisterPage.ReadAsync(Records(), "batch-", int.MaxValue, TestContext.Current.CancellationToken);
        beyond.Total.ShouldBe(26);
        beyond.Rows.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("private-sample", 0)]
    [InlineData("Confidential", 0)]
    [InlineData("داخلي", 0)]
    [InlineData("Broken", 0)]
    [InlineData("تالف", 0)]
    [InlineData("جاهز", 126)]
    [InlineData("READY", 126)]
    [InlineData("المعدات", 126)]
    [InlineData("inspection", 126)]
    [InlineData("", 126)]
    public async Task Only_visible_fields_and_selected_choices_affect_totals(string term, int expected)
    {
        var result = await StudioRegisterPage.ReadAsync(Records(), term, 1, TestContext.Current.CancellationToken);
        result.Total.ShouldBe(expected);
        result.Rows.SelectMany(r => r).ShouldNotContain(f => f.HideFromRegister);
    }
}
