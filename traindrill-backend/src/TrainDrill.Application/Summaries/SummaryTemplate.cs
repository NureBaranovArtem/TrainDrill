using System.Globalization;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Application.Summaries;

public static class SummaryTemplate
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");

    public static string Write(SummaryFacts facts)
    {
        var sentences = new List<string>();
        AddOverallResult(sentences, facts);
        AddGroups(sentences, facts.Groups);
        AddComparison(sentences, facts);
        AddRecommendations(sentences, facts);
        return string.Join(' ', sentences);
    }

    private static void AddOverallResult(List<string> sentences, SummaryFacts facts)
    {
        var result = facts.Result;
        var outcome = result.Passed ? "пройдено успішно" : "не пройдено";
        sentences.Add($"Навчання «{Name(facts.Type)}» від {Date(facts.StartedAt)} {outcome}.");
        sentences.Add(
            $"Підтверджено сповіщувачів: {result.Confirmed} із {result.Total} ({Percent(result.ConfirmedPercent)}) " +
            $"за порогу {facts.ThresholdPercent} % для кожної групи.");

        sentences.Add(result.AvgDeliveryMs is null
            ? "Жоден сповіщувач не повідомив про доставку команди."
            : "Час доставки: " + Timing(result.AvgDeliveryMs, result.MinDeliveryMs, result.MaxDeliveryMs));
        if (result.AvgReactionMs is not null)
        {
            sentences.Add("Час реакції: " + Timing(result.AvgReactionMs, result.MinReactionMs, result.MaxReactionMs));
        }
    }

    private static void AddGroups(List<string> sentences, IReadOnlyList<GroupFacts> groups)
    {
        if (groups.Count < 2)
        {
            return;
        }

        var ranked = groups
            .OrderByDescending(g => g.Result.ConfirmedPercent)
            .ThenBy(g => g.Result.AvgReactionMs ?? int.MaxValue)
            .ToList();
        if (ranked[0].Result.ConfirmedPercent == ranked[^1].Result.ConfirmedPercent)
        {
            sentences.Add($"Частка підтверджень у всіх групах однакова: {Percent(ranked[0].Result.ConfirmedPercent)}.");
            return;
        }

        sentences.Add(
            $"Найкращий результат у групи {Describe(ranked[0])}, " +
            $"найгірший – у групи {Describe(ranked[^1])}.");
    }

    private static void AddComparison(List<string> sentences, SummaryFacts facts)
    {
        if (facts.Previous is null)
        {
            sentences.Add("Попередніх завершених навчань із тими самими групами немає, тому порівняння недоступне.");
            return;
        }

        var previous = facts.Previous.Result;
        var comparison =
            $"У попередньому навчанні цих груп ({Date(facts.Previous.StartedAt)}) частка підтверджень становила " +
            $"{Percent(previous.ConfirmedPercent)}, тепер – {Percent(facts.Result.ConfirmedPercent)}";
        if (previous.AvgReactionMs is not null && facts.Result.AvgReactionMs is not null)
        {
            comparison +=
                $"; середній час реакції становив {Seconds(previous.AvgReactionMs)}, " +
                $"тепер – {Seconds(facts.Result.AvgReactionMs)}";
        }

        sentences.Add(comparison + ".");
    }

    private static void AddRecommendations(List<string> sentences, SummaryFacts facts)
    {
        var failed = facts.Groups.Where(g => !g.Result.Passed).Select(g => $"«{g.Name}»").ToList();
        if (failed.Count > 0)
        {
            sentences.Add($"Рекомендовано провести повторне навчання для груп: {string.Join(", ", failed)}.");
        }

        if (facts.Undelivered > 0)
        {
            sentences.Add(
                "Слід перевірити живлення та зв’язок сповіщувачів, які не отримали команду " +
                $"(кількість: {facts.Undelivered}).");
        }
        else if (facts.Result.Confirmed < facts.Result.Total)
        {
            sentences.Add("Слід нагадати відповідальним особам порядок підтвердження команди кнопкою.");
        }
        else
        {
            sentences.Add("Рекомендовано зберегти чинний порядок дій відповідальних осіб.");
        }

        sentences.Add("Варто проводити навчання регулярно та порівнювати час реакції.");
    }

    private static string Describe(GroupFacts group)
    {
        return $"«{group.Name}» ({Percent(group.Result.ConfirmedPercent)})";
    }

    private static string Timing(int? average, int? min, int? max)
    {
        return $"середній – {Seconds(average)}, мінімальний – {Seconds(min)}, максимальний – {Seconds(max)}.";
    }

    private static string Seconds(int? milliseconds)
    {
        return (milliseconds!.Value / 1000.0).ToString("0.0", Ukrainian) + " с";
    }

    private static string Percent(double value)
    {
        return value.ToString("0.#", Ukrainian) + " %";
    }

    private static string Date(DateTimeOffset time)
    {
        return time.ToString("dd.MM.yyyy HH:mm", Ukrainian);
    }

    private static string Name(DrillType type)
    {
        return type switch
        {
            DrillType.Evacuation => "Евакуація",
            DrillType.Shelter => "Укриття",
            DrillType.CommunicationCheck => "Перевірка зв’язку",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}
