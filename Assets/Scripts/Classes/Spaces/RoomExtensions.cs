using System.Linq;

public static class RoomExtensions
{

    // Room manages NPC location, but player manages its own
    public static Room AddNPC(this Room room, INPC npc)
    {
        npc.currentLocation = room.internalCode;
        room.npcs.Add(npc);
        return room;
    }

    public static Room RemoveNPC(this Room room, INPC npc)
    {
        npc.currentLocation = LocationCode.None;
        room.npcs.Remove(npc);
        return room;
    }

    public static void RemoveItem(this Room room, IItem item)
    {
        room.roomItems.contents.Remove(item);
    }

    public static IItem RemoveItem(this Room room, string itemCode)
    {
        var item = room.roomItems.contents.FirstOrDefault(i => i.internalCode == itemCode);
        if (item != null)
        {
            room.roomItems.contents.Remove(item);
        }
        return item;
    }

    public static void AddItem(this Room room, IItem item)
    {
        room.roomItems.contents.Add(item);
    }

    public static Room AddScenery(this Room room, string name, string description)
    {
        room.roomScenery.Add(new Scenery
        {
            displayName = name,
            description = description
        });
        return room;
    }

    public static Room AddScenery(this Room room, string name, string adjective, string description)
    {
        room.roomScenery.Add(new Scenery
        {
            displayName = name,
            adjective = adjective,
            description = description
        });
        return room;
    }
}