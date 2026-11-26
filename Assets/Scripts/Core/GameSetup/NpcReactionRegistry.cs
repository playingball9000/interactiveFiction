using System.Collections.Generic;
using System.Linq;

public static class NpcReactionRegistry
{
    private static Dictionary<string, string> npcReactionDict = new();

    public static void Register(string code, string flavor)
    {
        npcReactionDict.Add(code, flavor);
    }

    public static string GetFlavorTextVariant(string code)
    {
        var variants = npcReactionDict[code]?.Split('\n', '\r')
            .Where(s => s.Trim().Length > 0)
            .Select(s => s.Trim())
            .ToList() ?? new List<string>();
        return variants[UnityEngine.Random.Range(0, variants.Count)];
    }

    public static string GetFlavorText(string code)
    {
        return npcReactionDict.TryGetValue(code, out var flavor) ? flavor : null;
    }

    public static List<string> GetAllFlavorText()
    {
        return npcReactionDict.Values.ToList();
    }

    public static Dictionary<string, string> GetDict()
    {
        return npcReactionDict;
    }

    public static void Load(Dictionary<string, string> r)
    {
        npcReactionDict = r;
    }

    public static void ClearRegistry()
    {
        npcReactionDict.Clear();
    }
}