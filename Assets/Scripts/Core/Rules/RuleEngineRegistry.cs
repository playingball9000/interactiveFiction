using System.Collections.Generic;

public static class RuleEngineRegistry
{
    private static Dictionary<string, RuleEngineBase> engines = new();

    public static void Register(string name, RuleEngineBase engine)
    {
        engines[name] = engine;
    }

    public static RuleEngineBase Get(string name)
    {
        return engines.TryGetValue(name, out var engine) ? engine : null;
    }
}
