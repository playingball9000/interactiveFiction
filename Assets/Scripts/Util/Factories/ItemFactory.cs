
public static class ItemFactory
{
    //TODO: When I get a game item organizer class, this will add it there too
    public static ItemBase CreateItem(string name, string description, string adjective = "")
    {
        string code = string.IsNullOrWhiteSpace(adjective)
            ? "item_" + name.Replace(" ", "_")
            : "item_" + adjective.Replace(" ", "_") + "_" + name.Replace(" ", "_");

        return new ItemBase
        {
            displayName = name,
            adjective = adjective,
            internalCode = code,
            description = description
        };
    }

    public static TickleToolBase CreateTickleItem(string name, string description, string adjective = "")
    {
        string code = string.IsNullOrWhiteSpace(adjective)
            ? "item_" + name.Replace(" ", "_")
            : "item_" + adjective.Replace(" ", "_") + "_" + name.Replace(" ", "_");

        return new TickleToolBase
        {
            displayName = name,
            adjective = adjective,
            internalCode = code,
            description = description
        };
    }
}
