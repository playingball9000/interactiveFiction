using System.Collections.Generic;
using System.Linq;

public class PawAction : IPlayerAction
{
    private static string actionVerb = "paw";
    public string tooManyMessage { get; private set; } = $"Try [{actionVerb}] [target].";
    public int minInputCount { get; private set; } = 2;
    public int maxInputCount { get; private set; } = 2;
    PlayerAction IPlayerAction.playerActionCode { get; } = PlayerAction.Paw;

    void IPlayerAction.Execute(ActionInput actionInput)
    {
        Player player = PlayerContext.Get;

        // roomItems is itself a type of IStorage that holds the items in the room
        List<IStorage> storages = new List<IStorage>
        {
            player.currentRoom.roomItems
        };
        // GetRoomContainers gets the containers in the room like bags
        storages.AddRange(player.currentRoom.GetContainersInRoom());

        // We want to search all items in the room and accessible containers
        var (containerHoldingItem, items) = ActionUtil.FindItemsInAccessibleStorages(storages, actionInput.mainClause);

        ActionUtil.MatchZeroOneAndMany(
            items,
            () => StoryTextHandler.invokeUpdateStoryDisplay($"You can't {actionVerb} that"),
            item =>
            {
                QueryRunner.RunPawFacts(item);

                EventManager.Raise(GameEvent.ActionPerformed);
            },
            items => StoryTextHandler.invokeUpdateStoryDisplay(
                $"Are you trying to {actionVerb} " + StringUtil.CreateOrSeparatedString(items.Select(item => item.GetDisplayName())))
        );
    }
}
