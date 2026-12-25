using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace NoDocLimit;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.user.nodoclimit";
    public string Name { get; init; } = "NoDocLimit";
    public string Author { get; init; } = "User";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("1.0.1", false);
    public Range SptVersion { get; init; } = new("~5.0.0", false);
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

[Injectable(TypePriority = 200000)]
public sealed class NoDocLimitMod(SeasonTable seasonTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var battlePass in seasonTable.BattlePass.BattlePasses)
        {
            foreach (var modeLimit in battlePass.DocumentLimits.LimitsByGameMode)
            {
                modeLimit.TotalLimit = 9999;
            }
        }

        return Task.CompletedTask;
    }
}
