using System.Collections.Generic;
using System.Linq;

public static class NpcReactionRegistry
{
    private static Dictionary<string, List<string>> npcReactionDict = new();

    public static void Register(string code, List<string> variants)
    {
        npcReactionDict[code] = variants;
    }

    public static string GetFlavorTextVariant(string code)
    {
        if (!npcReactionDict.TryGetValue(code, out var variants) || variants.Count == 0)
            return null;

        return variants[UnityEngine.Random.Range(0, variants.Count)].Trim();
    }

    // First variant, if you still want a "default"
    public static string GetFlavorText(string code)
    {
        return npcReactionDict.TryGetValue(code, out var variants) && variants.Count > 0
            ? variants[0].Trim()
            : null;
    }

    public static List<string> GetAllFlavorText()
    {
        return npcReactionDict.Values.SelectMany(v => v).Select(s => s.Trim()).ToList();
    }

    public static Dictionary<string, List<string>> GetDict() => npcReactionDict;

    public static void Load(Dictionary<string, List<string>> r) => npcReactionDict = r;

    public static void ClearRegistry() => npcReactionDict.Clear();
}