using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace NoDocLimit;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.user.nodoclimit";
    public string Name { get; init; } = "NoDocLimit";
    public string Author { get; init; } = "User";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("1.0.0", false);
    public Range SptVersion { get; init; } = new("~5.0.0", false);
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

[Injectable(TypePriority = 200000)]
public sealed class NoDocLimitMod(IServiceProvider serviceProvider) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var coreAsm = typeof(IOnLoad).Assembly;
        foreach (var type in coreAsm.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface) continue;
            if (!type.Name.EndsWith("Table", StringComparison.Ordinal) &&
                !type.Name.Contains("Season", StringComparison.OrdinalIgnoreCase) &&
                !type.Name.Contains("BattlePass", StringComparison.OrdinalIgnoreCase) &&
                !type.Name.Contains("Database", StringComparison.OrdinalIgnoreCase))
                continue;

            var service = serviceProvider.GetService(type);
            if (service is not null)
            {
                UpdateLimitsRecursive(service, 0, new HashSet<object>());
            }
        }

        return Task.CompletedTask;
    }

    private static void UpdateLimitsRecursive(object? obj, int depth, HashSet<object> visited)
    {
        if (obj is null || depth > 6) return;

        var type = obj.GetType();
        if (type.IsPrimitive || obj is string || type.IsEnum) return;
        if (!type.IsValueType && !visited.Add(obj)) return;

        if (obj is System.Collections.IDictionary dict)
        {
            foreach (var val in dict.Values)
                UpdateLimitsRecursive(val, depth + 1, visited);
            return;
        }

        if (obj is System.Collections.IEnumerable enumerable)
        {
            foreach (var item in enumerable)
                UpdateLimitsRecursive(item, depth + 1, visited);
            return;
        }

        var docLimitsProp = type.GetProperty("DocumentLimits", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (docLimitsProp?.GetValue(obj) is { } docLimits)
        {
            var limitsProp = docLimits.GetType().GetProperty("LimitsByGameMode", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (limitsProp?.GetValue(docLimits) is System.Collections.IEnumerable modes)
            {
                foreach (var mode in modes)
                {
                    var totalProp = mode?.GetType().GetProperty("TotalLimit", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                    if (totalProp is not null && totalProp.CanWrite)
                    {
                        totalProp.SetValue(mode, 9999);
                    }
                }
            }
            return;
        }

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.GetIndexParameters().Length > 0) continue;
            try
            {
                UpdateLimitsRecursive(prop.GetValue(obj), depth + 1, visited);
            }
            catch { }
        }
    }
}
