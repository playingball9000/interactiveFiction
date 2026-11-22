using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{

    //Setup for the game here
    void Awake()
    {
        RoomLoader.LoadRooms();
        RoomLoader.LoadRoomContextActions();

        RoomIncidentLoader.LoadFlavor();

        Player player = PlayerFactory.CreateNew("", LocationCode.LivingRoom_r);

        ComplexNPC npcMary = new MaryHearth
        {
        };

        // RoomRegistry.GetRoom(LocationCode.AirshipCabin_r).AddNPC(npcMary);

        IItem itemBottle = ItemFactory.CreateItem(
            "bottle",
            "metal",
            "A dented metal container, still cool to the touch. It's about three-quarters full of water."
            );
        IItem itemBar = ItemFactory.CreateItem(
            "bar",
            "chocolate",
            "The label boasts a 'Rich, Decadent' experience. The ingredient list suggests otherwise."
        );

        ContainerBase bag = new()
        {
            contents = new List<IItem>() { itemBottle, itemBar },
            internalCode = "bag",
            description = "Your trusty bag, never leave home without it.",
            adjective = "duffel",
            isGettable = true,
            isOpen = false,
            pickUpNarration = "You hoist your trusty bag.",
            displayName = "bag"
        };


        RoomBuilder.FinalizeRooms();

        WorldState.GetInstance().player = player;
        WorldState.GetInstance().roomData = RoomRegistry.GetDict();
        WorldState.GetInstance().areaData = AreaRegistry.GetDict();
        WorldState.GetInstance().cardData = CardRegistry.GetDict();
    }

    // Put stuff that happens at the start of the game here
    private void Start()
    {
        // StoryTextHandler.invokeUpdateStoryDisplay(@"At the edge of the world lays a hole so deep it might as well be endless. A colossal vertical pit known only as the Abyss. Its gaping maw is wrapped in mist and mystery, calling out to those who yearn for adventure. Layers upon layers spiral downward, each home to ancient ruins, otherworldly creatures, and powerful relics. However, the deeper one ventures, the stranger, and deadlier, the world becomes...");
    }

}
