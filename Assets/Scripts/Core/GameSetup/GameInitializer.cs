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
        NpcReactionLoader.LoadReactions();
        RuleEngines.setupRuleEngines();

        Player player = PlayerFactory.CreateNew("", LocationCode.LivingRoom_r);

        ComplexNPC npcJosie = new Josie
        {
        };

        RoomRegistry.GetRoom(LocationCode.LivingRoom_r).AddNPC(npcJosie);

        IItem itemVibratingMouse = ItemFactory.CreateTickleItem(
            "mouse",
            "felt",
            "Your beloved vibrating mouse. Many a night has been spent with it. It's a little worn, but still works like a charm."
            );

        IItem itemCarKeys = ItemFactory.CreateItem(
            "keys",
            "metal",
            "A heavy ring of keys on a faded blue lanyard, with a plastic pineapple dangling off the end."
            );

        IItem itemHairtie = ItemFactory.CreateItem(
            "hairtie",
            "elastic",
            "A black elastic hairtie, stretched out of shape and still holding a few of Josie's hairs. It's springy, easy to snag a claw in, and small enough to carry in your mouth."
            );

        IItem itemPlant = ItemFactory.CreateItem(
            "plant",
            "spider",
            "A spider plant in a terracotta pot, perched right on the edge of the high shelf with its fronds trailing over the side. Its overconfidence is an affront to you."
            );
        itemPlant.isGettable = false;

        RoomRegistry.GetRoom(LocationCode.LivingRoom_r).AddItem(itemPlant);
        RoomRegistry.GetRoom(LocationCode.LivingRoom_r).AddItem(itemCarKeys);

        // ContainerBase bag = new()
        // {
        //     contents = new List<IItem>() { },
        //     internalCode = "bag",
        //     description = "Your trusty bag, never leave home without it.",
        //     adjective = "duffel",
        //     isGettable = true,
        //     isOpen = false,
        //     pickUpNarration = "You hoist your trusty bag.",
        //     displayName = "bag"
        // };

        NPCRegistry.Register(npcJosie);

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
