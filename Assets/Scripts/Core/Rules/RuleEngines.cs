using static FactExtensions;
using static RuleConstants;
using static RuleKey;
using static RuleConcept;

public static class RuleEngines
{

    public static void setupRuleEngines()
    {
        setupGeneralEngine();
        setupGlobalEngine();
    }

    private static void setupGeneralEngine()
    {
        RuleEngineBase generalRuleEngine = new();

        generalRuleEngine.AddRule(Rule.Create("Meow with Josie")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped)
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
            FactIsFalse(NpcJosieTrapped),
            FactKeyNotSet(CurrentLocationIsSubLocation)
        )
        .Do(() =>
        {
            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            RoomRegistry.GetRoom(josie.currentLocation).RemoveNPC(josie);
            PlayerContext.Get.currentRoom.AddNPC(josie);

            StoryTextHandler.invokeUpdateStoryDisplay("A few moments later, you hear the soft pitter patter of bare feet.");

            StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorTextVariant("josieMeowRoom"));
        }));

        // generalRuleEngine.AddRule(Rule.Create("Meow in sub")
        // .WhenAll(
        //     FactExists(Concept, OnMeow),
        //     FactIsTrue(CurrentLocationIsSubLocation)
        // )
        // .Do(() =>
        // {
        //     StoryTextHandler.invokeUpdateStoryDisplay("You let out a majestic cry.");
        // }));

        generalRuleEngine.AddRule(Rule.Create("Paw plant handler")
        .WhenAll(
            FactExists(Concept, OnPaw),
            FactExists(ActionTargetItem, "item_spider_plant"),
            FactExists(InRoomNpc, NpcCode.Josie)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("You easily hop up onto the shelf by the window. You extend one paw, lock eyes with the plant, and give it a slow, deliberate nudge. The pot scrapes a half-inch toward oblivion.");

            StoryTextHandler.invokeUpdateStoryDisplay("\"No no no!\"", TextEffect.Incidental);

            StoryTextHandler.invokeUpdateStoryDisplay("Josie launches up, her phone skittering across the cushions. She skids across the floor in her bare feet and lunges up, both palms slapping against the base of the pot just before it tips. The pot wobbles. She stretches onto her tiptoes, arms fully extended, her cropped hoodie riding high up her ribs.");

            NPCRegistry.GetNPC(NpcCode.Josie).trap = TrapDatabase.Get(TrapCode.FALLING_PLANT);
        }));

        generalRuleEngine.AddRule(Rule.Create("Paw plant handler no josie")
        .WhenAll(
            FactExists(Concept, OnPaw),
            FactExists(ActionTargetItem, "item_spider_plant"),
            FactNotExists(InRoomNpc, NpcCode.Josie)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("There's no point if Josie isn't here to see it.");
        }));


        generalRuleEngine.AddRule(Rule.Create("Josie tk feet")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Feet),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_feet"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk knees")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Knees),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_knees"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk ribs")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Ribs),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_ribs"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk underarms")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Underarms),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_underarms"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant feet")
       .WhenAll(
           FactExists(Concept, OnTickle),
           FactExists(ActionTargetNpc, NpcCode.Josie),
           FactExists(ActionTargetTicklePart, BodyPart.Feet),
           FactExists(NpcJosieTrapCode, TrapCode.FALLING_PLANT)
       )
       .Do(() =>
       {
           StoryTextHandler.invokeUpdateStoryDisplay(
               NpcReactionRegistry.GetFlavorTextVariant("josie_plant_feet"));
       }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant knees")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Knees),
           FactExists(NpcJosieTrapCode, TrapCode.FALLING_PLANT)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_knees"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant ribs")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Ribs),
           FactExists(NpcJosieTrapCode, TrapCode.FALLING_PLANT)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_ribs"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk underarms")
        .WhenAll(
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, NpcCode.Josie),
            FactExists(ActionTargetTicklePart, BodyPart.Underarms),
            FactExists(NpcJosieTrapCode, TrapCode.FALLING_PLANT)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_underarms"));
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

        RuleEngineRegistry.Register(RULE_ENGINE_GENERAL, generalRuleEngine);
    }

    private static void setupGlobalEngine()
    {
        RuleEngineBase globalRuleEngine = new();

        globalRuleEngine.AddRule(Rule.Create("josie frees self")
        .WhenAll(
            FactNotExists(InRoomNpc, NpcCode.Josie),
            FactIsTrue(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("From the other room, you hear Josie freeing herself from her predicament.");

            NPCRegistry.GetNPC(NpcCode.Josie).trap = null;
        }));

        globalRuleEngine.AddRule(Rule.Create("josie takes keys")
        .WhenAll(
            FactExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("From the other room, you hear Josie freeing herself from her predicament.");

            NPCRegistry.GetNPC(NpcCode.Josie).trap = null;
        }));

        RuleEngineRegistry.Register(RULE_ENGINE_GLOBAL, globalRuleEngine);
    }
}