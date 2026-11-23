using System.Collections.Generic;
using System.Linq;

public static class NPCRegistry
{
    private static Dictionary<NpcCode, ComplexNPC> npcs = new();

    public static void Register(ComplexNPC npc)
    {
        npcs.Add(npc.internalCode, npc);
    }

    public static ComplexNPC GetNPC(NpcCode internalCode)
    {
        return npcs.TryGetValue(internalCode, out var npc) ? npc : null;
    }

    public static List<ComplexNPC> GetAllNPCs()
    {
        return npcs.Values.ToList();
    }

    public static Dictionary<NpcCode, ComplexNPC> GetDict()
    {
        return npcs;
    }

    public static void Load(Dictionary<NpcCode, ComplexNPC> n)
    {
        npcs = n;
    }

    public static void ClearRegistry()
    {
        npcs.Clear();
    }
}
