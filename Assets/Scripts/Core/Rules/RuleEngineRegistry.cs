using System.Collections.Generic;

using static FactExtensions;
using static RuleConstants;
using static RuleKey;
using static RuleConcept;

public static class RuleEngineRegistry
{
    private static Dictionary<string, RuleEngineBase> engines = new();

    static RuleEngineRegistry()
    {
        setupGeneralEngine();
    }

    public static void Register(string name, RuleEngineBase engine)
    {
        engines[name] = engine;
    }

    public static RuleEngineBase Get(string name)
    {
        return engines.TryGetValue(name, out var engine) ? engine : null;
    }

    private static void setupGeneralEngine()
    {
        RuleEngineBase generalRuleEngine = new();

        // Rules execute in the order they were added
        // generalRuleEngine.AddRule(Rule.Create("Leave with book")
        //     .AddCriteria(Criterion.Create("", facts => Criterion.FactExists(facts, Concept, OnMove)))
        //     .AddCriteria(Criterion.Create("", facts => Criterion.FactExists(facts, InInventory, "item_old_book")))
        //     .AddCriteria(Criterion.Create("", facts => Criterion.FactExists(facts, InRoomNpc, "npc_kate")))
        //     .SetAction(() =>
        //     {
        //         StoryTextHandler.invokeUpdateStoryDisplay(
        //             TmpTextTagger.Color(@"As you leave, the woman calls after you, ""Hey! That's my book!""", UiConstants.TEXT_COLOR_NPC_TEXT),
        //             TextEffect.Typewriter);
        //     }));

        // generalRuleEngine.AddRule(Rule.Create("First time in room with Mary")
        // .WhenAll(
        //     FactExists(Concept, OnMove),
        //     FactExists(InRoomNpc, NpcCode.Mary_Hearth),
        //     FactNotExists(RoomVisited, LocationCode.LivingRoom_r)
        // )
        // .Do(() =>
        // {
        //     StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorText("maryIntro"), TextEffect.Incidental);
        // }));

        // generalRuleEngine.AddRule(Rule.Create("Examine railing in airship deck")
        // .WhenAll(
        //     FactExists(Concept, OnExamine),
        //     FactExists(ActionTargetExaminable, "railing"),
        //     FactIsFalse(ExaminableExamined),
        //     FactExists(CurrentLocation, LocationCode.LivingRoom_r)

        // )
        // .Do(() =>
        // {
        //     StoryTextHandler.invokeUpdateStoryDisplay("Whoa! Don't fall over!", TextEffect.Incidental);
        // }));

        // generalRuleEngine.AddRule(Rule.Create("3 Turns living room")
        // .WhenAll(
        //     FactExists(CurrentLocation, LocationCode.LivingRoom_r),
        //     FactExists(TurnsInCurrentRoom, 3)
        // )
        // .Do(() =>
        // {
        //     StoryTextHandler.invokeUpdateStoryDisplay("A small bird flies by...", TextEffect.Incidental);
        //     PlayerContext.Get.currentRoom.AddItem(ItemFactory.CreateTickleItem(
        //     "feather",
        //     "brown",
        //     "A soft brown feather you got from a passing bird."
        //     ));
        // }));

        generalRuleEngine.AddRule(Rule.Create("Meow with Josie")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactExists(InRoomNpc, NpcCode.Josie)
        // also josie not trapped
        // changes on amount of times tickled?
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorTextVariant("josieMeow"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Meow without Josie")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactNotExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(CurrentLocationIsSubLocation)
        )
        .Do(() =>
        {
            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            RoomRegistry.GetRoom(josie.currentLocation).RemoveNPC(josie);
            PlayerContext.Get.currentRoom.AddNPC(josie);

            StoryTextHandler.invokeUpdateStoryDisplay("You let out a majestic cry. A few moments later, you hear the soft pitter patter of bare feet.");

            StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorTextVariant("josieMeowRoom"));

        }));

        generalRuleEngine.AddRule(Rule.Create("Meow in sub")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactIsTrue(CurrentLocationIsSubLocation)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("You let out a majestic cry.");
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Feet)
        )
        .Do(() =>
        {
            Log.LogList(NpcReactionRegistry.GetAllFlavorText());
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_feet"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Player moves from Room to Room")
            .WhenAll(
                FactExists(Concept, OnMove),
                FactIsTrue(ActionPlayerMovedToRoom)
            )
            .Do(() =>
            {
                //TODO: Probably should be an event that does stuff
                PlayerContext.Get.currentRoom.DisplayRoomStoryText();
            }));



        Register(RULE_ENGINE_GENERAL, generalRuleEngine);
    }
}
