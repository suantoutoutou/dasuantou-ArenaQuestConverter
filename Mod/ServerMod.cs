using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Suantou.ArenaQuestConverter;

public record Metadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.suantou.arenaquestconverter";
    public string Name { get; init; } = "Suantou.ArenaQuestConverter";
    public string Author { get; init; } = "suantoutoutou";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.1");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "Suantou.ArenaQuestConverter License 1.0";
}

// Runs after SpecialServer 1.4.0 (+1) so an existing conversion is never reapplied.
[Injectable(TypePriority = OnLoadOrder.PostLoad + 2)]
public sealed class ArenaLoad(ISptLogger<ArenaLoad> log, TemplateTable templates) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        const string prefix = "[Suantou.ArenaQuestConverter] ";
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var result = Converter.Apply(templates.Quests.Values);
            if (result.Quests == 0)
                log.Warning(prefix + "Skipped: all 11 quests already use EFT. Check other mods or SpecialServer.");
            else
                log.Success(prefix + $"Converted {result.Quests} quests, {result.Objectives} objectives (ch/en).");
        }
        catch (Exception ex)
        {
            log.Warning(prefix + "Conversion skipped. Check SPT 5.0.x and conflicting mods. " + ex.Message);
        }
        return Task.CompletedTask;
    }
}
