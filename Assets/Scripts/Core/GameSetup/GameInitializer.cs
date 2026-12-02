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



        IItem itemCarKeys = ItemFactory.CreateItem(
            "keys",
            "A heavy ring of keys on a faded blue lanyard, with a plastic pineapple dangling off the end."
            );

        IItem itemHairtie = ItemFactory.CreateItem(
            "hairtie",
            "A black elastic hairtie, stretched out of shape and still holding a few of Josie's hairs. It's springy, easy to snag a claw in, and small enough to carry in your mouth.",
            "elastic"
            );

        IItem itemPlant = ItemFactory.CreateItem(
            "plant",
            "A spider plant in a terracotta pot, perched right on the edge of the high shelf with its fronds trailing over the side. Its overconfidence is an affront to you.",
            "spider"
            );
        itemPlant.isGettable = false;
        itemPlant.pickUpNarration = "You have no desire to carry the plant around with you. Pawing it on the other hand...";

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

    // Put stuff that happens at the start of the game here - but intro text should be in the Intro class
    private void Start()
    {
        StoryTextHandler.invokeUpdateStoryDisplay(@"You are no ordinary housecat; you are a hunter, with the apartment, your personal hunting ground. Your unsuspecting servant, Josie, a sweet, slightly clumsy twentysomething is your prey. Lounging around in an oversized hoodie, shorts, and bare feet, Josie thinks she’s in for a quiet, relaxing morning, completely unaware of your agenda. You are currently curled up on the back of a plush armchair, observing your temporary caretaker, Josie.
        
        Josie is curled up at one end of the sofa with her coffee on the side table and her phone in hand. Her glasses are perched crookedly on her nose, and her bare feet are propped on the armrest, toes wiggling.", TextEffect.Typewriter);
    }

}
