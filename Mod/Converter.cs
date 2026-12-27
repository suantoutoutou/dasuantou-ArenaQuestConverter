using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Utils.Json;

namespace Suantou.ArenaQuestConverter;

internal static partial class Converter
{
    private const string RefId = "6617beeaa9cfa777ca915b7c";
    private const string Heights4 = "683421515619c8e2a9031511";
    private const string Business = "697878057aa1273126030fb0";

    // Prepare new objective lists and localized strings without modifying any live object.
    // Keep the quest, counter and localization dictionary identities used by SPT.
    private sealed record Edit(QuestConditionCounter Counter, List<QuestConditionCounterCondition> Replacement);
    private sealed record TextEdit(Dictionary<string, string> Locale, string Key, string Text);

    internal static (int Quests, int Objectives) Apply(IEnumerable<Quest> source)
    {
        var index = source.ToDictionary(q => q.Id.ToString(), StringComparer.Ordinal);
        var selected = Plans.Select(p => index.TryGetValue(p.Id, out var q) ? q
            : throw new InvalidDataException("Missing quest " + p.Id)).ToArray();
        if (selected.All(q => q.ProgressSource == "eft" && q.AcceptanceAndFinishingSource == "eft"))
            return (0, 0);

        var edits = new List<Edit>();
        var texts = new List<TextEdit>();
        foreach (var (plan, q) in Plans.Zip(selected))
        {
            if (q.TraderId.ToString() != RefId || q.Side != "Pmc" || q.ProgressSource != "arena"
                || q.AcceptanceAndFinishingSource != "all" || q.Location != "any"
                || q.Conditions?.AvailableForFinish?.Count != plan.FinishCount
                || q.Conditions.Fail?.Count != plan.FailCount
                || q.Localization is null || !q.Localization.TryGetValue("ch", out var zh) || zh is null
                || !q.Localization.TryGetValue("en", out var en) || en is null
                || ReferenceEquals(zh, en) || string.IsNullOrWhiteSpace(q.Description))
                throw new InvalidDataException("Unexpected quest or language data " + plan.Id);

            CheckSpecialConditions(q, plan.Id);
            foreach (var rule in plan.Objectives)
            {
                var list = rule.Failure ? q.Conditions.Fail : q.Conditions.AvailableForFinish;
                var c = list.SingleOrDefault(x => x.Id.ToString() == rule.Id);
                if (c is null || c.ConditionType != "CounterCreator" || c.Counter?.Id != rule.CounterId
                    || c.Value != rule.Count || (c.IsResetOnConditionFailed ?? false) != rule.Consecutive
                    || c.OneSessionOnly == true || c.Counter.Conditions is not { Count: > 0 } rows
                    || string.Join("|", rows.Select(x => x.ConditionType + ":" + x.Id)) != rule.Shape)
                    throw new InvalidDataException("Unexpected counter " + rule.Id);

                var first = rows[0];
                QuestConditionCounterCondition next;
                if (rule.Mode == Goal.Pmc)
                {
                    string target = plan.Id == "68342446a8d674b5740b31fc" ? "Any" : "AnyPmc";
                    if (first.Target?.Item != target)
                        throw new InvalidDataException("Unexpected kill target " + rule.Id);
                    next = first with { Target = new ListOrT<string>(null, "AnyPmc") };
                }
                else
                {
                    next = new QuestConditionCounterCondition
                    {
                        Id = first.Id, ConditionType = "ExitStatus", DynamicLocale = false,
                        Status = rule.Mode == Goal.Fail ? ["Killed", "MissingInAction"] : ["Survived"]
                    };
                }

                edits.Add(new(c.Counter, [next]));
                var (chinese, english) = Describe(rule);
                texts.Add(new(zh, rule.Id, chinese));
                texts.Add(new(en, rule.Id, english));
            }

            texts.Add(new(zh, q.Description, "【蒜头】在普通 PMC 战局中完成，无需进入竞技场。请以任务目标为准。\n\n"
                + zh.GetValueOrDefault(q.Description)));
            texts.Add(new(en, q.Description, "[Suantou] Complete in regular PMC raids. Follow the updated objectives. No Arena required.\n\n"
                + en.GetValueOrDefault(q.Description)));
        }

        // No lookups, logging or user callbacks during commit.
        foreach (var e in edits) e.Counter.Conditions = e.Replacement;
        foreach (var t in texts) t.Locale[t.Key] = t.Text;
        foreach (var q in selected)
        {
            q.ProgressSource = "eft";
            q.AcceptanceAndFinishingSource = "eft";
            q.GameModes = [];
            q.ArenaLocations = [];
        }
        return (selected.Length, edits.Count);
    }

    private static void CheckSpecialConditions(Quest q, string id)
    {
        var finish = q.Conditions.AvailableForFinish;
        if (id == Business)
        {
            var expected = new[] { "6978907718bd6d7cbd0e8b8e", "697895277d31587eab080266", "69789660b2187365e70bb94a" };
            if (finish.Any(x => x.ConditionType != "Quest" || x.Status?.Count != 1 || (int)x.Status.Single() != 4)
                || !expected.All(t => finish.Any(x => x.Target?.Item == t)))
                throw new InvalidDataException("Arena Business completion dependency changed.");
        }
        if (id == Heights4)
        {
            const string handover = "683421515619c8e2a9031514";
            var cash = finish.SingleOrDefault(c => c.Id.ToString() == handover);
            var failHint = finish.SingleOrDefault(c => c.Id.ToString() == "683421515619c8e2a9031518");
            if (cash?.ConditionType != "HandoverItem" || cash.Value != 1000000
                || cash.Target?.List is not ["5449016a4bdc2d6f028b456f"]
                || failHint?.ParentId != "683421515619c8e2a9031515")
                throw new InvalidDataException("To Great Heights 4 payment or failure link changed.");
        }
    }

    private static (string Zh, string En) Describe(Objective rule) => rule.Mode switch
    {
        Goal.Pmc => ($"在普通战局中击杀 {rule.Count} 名 PMC", $"Eliminate {rule.Count} PMCs in regular raids"),
        Goal.Fail => ($"失败条件：累计死亡或失踪 {rule.Count} 次", $"Failure condition: die or go missing in {rule.Count} raids"),
        _ when rule.Consecutive => ($"在普通战局中连续成功撤离 {rule.Count} 次", $"Survive and extract from {rule.Count} consecutive regular raids"),
        _ when rule.Count == 1 => ("在普通战局中成功撤离 1 次", "Survive and extract from one regular raid"),
        _ => ($"在普通战局中成功撤离 {rule.Count} 次", $"Survive and extract from {rule.Count} regular raids")
    };
}
