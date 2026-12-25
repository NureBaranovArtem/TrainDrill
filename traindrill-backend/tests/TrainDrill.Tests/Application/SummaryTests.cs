using Microsoft.Extensions.Logging.Abstractions;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Summaries;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Tests.Application;

public sealed class SummaryTests
{
    private static readonly DrillResult Good = new(true, 2, 2, 100, 1500, 1000, 2000, 3000, 2000, 4000);
    private static readonly DrillResult Bad = new(false, 2, 0, 0, null, null, null, null, null, null);

    private static SummaryFacts Facts(PreviousDrillFacts? previous = null)
    {
        return new SummaryFacts(
            DrillType.Shelter,
            TestData.Now,
            180,
            80,
            new DrillResult(false, 4, 2, 50, 1500, 1000, 2000, 3000, 2000, 4000),
            2,
            [new GroupFacts("Корпус А", Good), new GroupFacts("Корпус Б", Bad)],
            previous);
    }

    private static Task<SummaryResponse> GenerateAsync(Func<string?> llm)
    {
        var generator = new SummaryGenerator(
            new FakeQueries(),
            new FakeLlm(llm),
            NullLogger<SummaryGenerator>.Instance);
        return generator.GenerateAsync(Guid.NewGuid(), TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Generate_LlmAnswers_UsesItsText()
    {
        Assert.Equal(new SummaryResponse("Текст", true), await GenerateAsync(() => " Текст\n"));
    }

    [Fact]
    public async Task Generate_LlmFailsOrIsNotSet_UsesTemplate()
    {
        var expected = new SummaryResponse(SummaryTemplate.Write(Facts()), false);

        Assert.Equal(expected, await GenerateAsync(() => null));
        Assert.Equal(expected, await GenerateAsync(() => throw new HttpRequestException()));
        Assert.Equal(expected, await GenerateAsync(() => throw new TaskCanceledException()));
    }

    [Fact]
    public void Template_CoversGroupsTimesAndRecommendations()
    {
        var text = SummaryTemplate.Write(Facts());

        Assert.Contains("не пройдено", text);
        Assert.Contains("середній – 1,5 с", text);
        Assert.Contains("Найкращий результат у групи «Корпус А» (100 %), найгірший – у групи «Корпус Б» (0 %)", text);
        Assert.Contains("повторне навчання для груп: «Корпус Б»", text);
        Assert.Contains("порівняння недоступне", text);
    }

    [Fact]
    public void Template_EqualGroups_NamesNoWorstGroup()
    {
        var facts = Facts() with { Groups = [new GroupFacts("Корпус А", Good), new GroupFacts("Корпус Б", Good)] };

        var text = SummaryTemplate.Write(facts);

        Assert.Contains("у всіх групах однакова: 100 %", text);
        Assert.DoesNotContain("найгірший", text);
    }

    [Fact]
    public void Template_WithPreviousDrill_Compares()
    {
        var text = SummaryTemplate.Write(Facts(new PreviousDrillFacts(DrillType.Shelter, TestData.Now, Good)));

        Assert.Contains("частка підтверджень становила 100 %, тепер – 50 %", text);
    }

    private sealed class FakeQueries : ISummaryQueries
    {
        public Task<SummaryFacts> GetFactsAsync(Guid drillId, CancellationToken ct)
        {
            return Task.FromResult(Facts());
        }
    }

    private sealed class FakeLlm(Func<string?> answer) : ILlmClient
    {
        public Task<string?> GenerateAsync(string instructions, string input, CancellationToken ct)
        {
            return Task.FromResult(answer());
        }
    }
}
