using static FactExtensions;
using static RuleConstants;
using static RuleKey;
using static RuleConcept;

// Note to self: matching multiple rules fires them both.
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
            FactIsFalse(NpcJosieTrapped),
            FactKeyNotSet(NpcJosieTrapCount)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorTextVariant("josieMeow"));
            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            josie.memory.Update(NpcJosieMeowCount, 1);
        }));

        generalRuleEngine.AddRule(Rule.Create("Meow with Josie 2")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped),
            FactLessThan(NpcJosieTrapCount, 2)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorTextVariant("josieMeow"));
            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            josie.memory.Update(NpcJosieMeowCount, 1);
        }));

        generalRuleEngine.AddRule(Rule.Create("Meow with Josie post")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped),
            FactGreaterThan(NpcJosieTrapCount, 1)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(RoomIncidentRegistry.GetFlavorTextVariant("josieMeowPost"));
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

        generalRuleEngine.AddRule(Rule.Create("Find mouse 2")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactNotExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped),
            FactKeyNotSet(CurrentLocationIsSubLocation),
            FactExists(NpcJosieMeowCount, 3)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("\"Someone's a little fussy today!\" Josie coos. She pulls out your beloved vibrating mouse and shakes it playfully, while you give chase. She throws, and you pounce. The cycle continues.", TextEffect.Incidental);
            IItem itemVibratingMouse = ItemFactory.CreateTickleItem(
                "mouse",
                "Your beloved vibrating mouse. Many a night has been spent with it. It's a little worn, but still works like a charm. The ticklish possibilites are endless.",
                "toy"
                );
            PlayerContext.Get.currentRoom.AddItem(itemVibratingMouse);
            PlayerContext.Get.playerMemory.Update(ItemMouseSpawned, true);
        }));

        generalRuleEngine.AddRule(Rule.Create("Meow without Josie sub room")
        .WhenAll(
            FactExists(Concept, OnMeow),
            FactNotExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped),
            FactIsTrue(CurrentLocationIsSubLocation)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("She can't hear you from this location.");
        }));

        generalRuleEngine.AddRule(Rule.Create("Find mouse 1")
        .WhenAll(
            FactExists(Concept, OnExamine),
            FactExists(ActionTargetExaminable, "belongings"),
            FactKeyNotSet(ItemMouseSpawned)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("You poke around a bit and something catches your eye, your beloved toy mouse. Josie has bought you many toys, but none as sophisticated as this one.", TextEffect.Incidental);
            IItem itemVibratingMouse = ItemFactory.CreateTickleItem(
                "mouse",
                "Your beloved vibrating mouse. Many a night has been spent with it. It's a little worn, but still works like a charm. The ticklish possibilites are endless.",
                "toy"
                );
            PlayerContext.Get.currentRoom.AddItem(itemVibratingMouse);
            PlayerContext.Get.playerMemory.Update(ItemMouseSpawned, true);

        }));

        generalRuleEngine.AddRule(Rule.Create("Paw plant handler")
        .WhenAll(
            FactExists(Concept, OnPaw),
            FactExists(ActionTargetItem, "item_spider_plant"),
            FactExists(InRoomNpc, NpcCode.Josie),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("You easily hop up onto the shelf by the window. You extend one paw, lock eyes with the plant, and give it a slow, deliberate nudge. The pot scrapes a half-inch toward oblivion.");

            StoryTextHandler.invokeUpdateStoryDisplay("\"No no no!\"", TextEffect.Incidental);

            StoryTextHandler.invokeUpdateStoryDisplay("Josie launches up, her phone skittering across the cushions. She manages to catch the wobbling pot right as it tips. The mousy girl is now stretched on her tiptoes, arms fully extended, her cropped hoodie riding high up her ribs.");

            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            josie.trap = TrapDatabase.Get(TrapCode.FALLING_PLANT);
            josie.memory.Update(NpcJosieTrapCount, 1);
        }));

        generalRuleEngine.AddRule(Rule.Create("Paw plant handler 2")
        .WhenAll(
            FactExists(Concept, OnPaw),
            FactExists(ActionTargetItem, "item_spider_plant"),
            FactExists(InRoomNpc, NpcCode.Josie),
            FactIsTrue(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("You don't actually want to break the pot. Well, you do, but not while it is keeping Josie busy.");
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

        generalRuleEngine.AddRule(Rule.Create("Paw keys")
        .WhenAll(
            FactExists(Concept, OnPaw),
            FactExists(ActionTargetItem, "item_keys"),
            FactNotExists(CurrentLocation, LocationCode.Bedroom_r)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("You spend a few moment batting the keys back and forth. It makes a satisfying clinging sound.");
        }));

        generalRuleEngine.AddRule(Rule.Create("Paw keys")
        .WhenAll(
            FactExists(Concept, OnPaw),
            FactExists(ActionTargetItem, "item_keys"),
            FactExists(CurrentLocation, LocationCode.Bedroom_r)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("With a mighty swipe, you knock the keys under the bed.");
            IItem keys = RoomRegistry.GetRoom(LocationCode.Bedroom_r).RemoveItem("item_keys");
            RoomRegistry.GetRoom(LocationCode.BedroomGap_r).AddItem(keys);
        }));

        // ---- Free (no trap, no tool) ----

        generalRuleEngine.AddRule(Rule.Create("Josie tk feet")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Feet, TrapCode.FREE))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_feet"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk knees")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Knees, TrapCode.FREE))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_knees"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk stomach")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Stomach, TrapCode.FREE))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_stomach"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk underarms")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Underarms, TrapCode.FREE))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_underarms"));
        }));

        // ---- Free (no trap, with tool) ----

        generalRuleEngine.AddRule(Rule.Create("Josie tk feet mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Feet, TrapCode.FREE, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_feet_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk knees mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Knees, TrapCode.FREE, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_knees_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk stomach mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Stomach, TrapCode.FREE, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_stomach_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk underarms mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Underarms, TrapCode.FREE, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_free_underarms_mouse"));
        }));

        // ---- Falling plant trap ----

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant feet")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Feet, TrapCode.FALLING_PLANT))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_feet"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant knees")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Knees, TrapCode.FALLING_PLANT))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_knees"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant ribs")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Ribs, TrapCode.FALLING_PLANT))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_ribs"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant underarms")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Underarms, TrapCode.FALLING_PLANT))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_underarms"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant feet mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Feet, TrapCode.FALLING_PLANT, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_feet_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant knees mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Knees, TrapCode.FALLING_PLANT, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_knees_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant ribs mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Ribs, TrapCode.FALLING_PLANT, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_ribs_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk plant underarms mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Underarms, TrapCode.FALLING_PLANT, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_plant_underarms_mouse"));
        }));

        // ---- Under bed trap ----

        generalRuleEngine.AddRule(Rule.Create("Josie tk bed feet")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Feet, TrapCode.UNDER_BED))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_bed_feet"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk bed stomach")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Stomach, TrapCode.UNDER_BED))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_bed_stomach"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk bed ribs")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Ribs, TrapCode.UNDER_BED))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_bed_ribs"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk bed feet mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Feet, TrapCode.UNDER_BED, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_bed_feet_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk bed stomach mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Stomach, TrapCode.UNDER_BED, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_bed_stomach_mouse"));
        }));

        generalRuleEngine.AddRule(Rule.Create("Josie tk bed ribs mouse")
        .WhenAll(TickleConditions(NpcCode.Josie, BodyPart.Ribs, TrapCode.UNDER_BED, "item_toy_mouse"))
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay(
                NpcReactionRegistry.GetFlavorTextVariant("josie_bed_ribs_mouse"));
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
            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            if (josie.trap.code == TrapCode.UNDER_BED)
            {
                IItem itemCarKeys = ItemFactory.CreateItem(
                            "keys",
                            "A heavy ring of keys on a faded blue lanyard, with a plastic pineapple dangling off the end."
                            );
                RoomRegistry.GetRoom(LocationCode.LivingRoom_r).AddItem(itemCarKeys);

                RoomRegistry.GetRoom(josie.currentLocation).RemoveNPC(josie);
                RoomRegistry.GetRoom(LocationCode.LivingRoom_r).AddNPC(josie);

                StoryTextHandler.invokeUpdateStoryDisplay("Josie stumbles into the living room, her hair mussed and her hoodie askew. She tosses the keys onto the coffee table.");
            }
            else if (josie.trap.code == TrapCode.FALLING_PLANT)
            {
                // StoryTextHandler.invokeUpdateStoryDisplay("She dusts herself off, brushing soil from her hoodie and hair. She glares at you, but there's a hint of a smile in her eyes.");
            }

            josie.trap = null;
        }));

        globalRuleEngine.AddRule(Rule.Create("josie takes keys")
        .WhenAll(
            FactExists(InRoomNpc, NpcCode.Josie),
            FactExists(InInventory, "item_keys"),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("\"Hey now, that's not for you!\" Josie spots your heist immediattely. She snatches the keys from your mouth and tosses them down.");
            IItem removedItem = PlayerContext.Get.RemoveFromInventory("item_keys");
            PlayerContext.Get.currentRoom.AddItem(removedItem);
        }));

        globalRuleEngine.AddRule(Rule.Create("josie gets trapped under bed")
        .WhenAll(
            FactExists(NpcJosieCurrentLocation, LocationCode.Bedroom_r),
            FactIsTrue(TrapKeysInGap),
            FactIsFalse(NpcJosieTrapped)
        )
        .Do(() =>
        {
            StoryTextHandler.invokeUpdateStoryDisplay("Josie flattens herself against the bedroom carpet and catches sight of her keys against the baseboard of her bed, a common hiding spot of yours. She reaches an arm under the low wooden frame, straining her fingertips toward the keys. Just out of reach, she inches forward, deeper into the cramped space. The keys jingle as she grabs them, however, in the process, her shoulders and hips are now snugly wedged between the carpet and the low frame.");

            StoryTextHandler.invokeUpdateStoryDisplay("\"Uh oh, that's not good.\"", TextEffect.Incidental);

            ComplexNPC josie = NPCRegistry.GetNPC(NpcCode.Josie);
            josie.trap = TrapDatabase.Get(TrapCode.UNDER_BED);
            josie.memory.Update(NpcJosieTrapCount, 1);
            RoomRegistry.GetRoom(LocationCode.BedroomGap_r).RemoveItem("item_keys");

        }));

        RuleEngineRegistry.Register(RULE_ENGINE_GLOBAL, globalRuleEngine);
    }

    public static Criterion[] TickleConditions(NpcCode npc, BodyPart part, TrapCode trap, string tool = null)   // null = no tool in use
    {
        return new[]
        {
            FactExists(Concept, OnTickle),
            FactExists(ActionTargetNpc, npc),
            FactExists(ActionTargetTicklePart, part),
            trap != TrapCode.FREE
                ? FactExists(NpcJosieTrapCode, trap)
                : FactIsFalse(NpcJosieTrapped),
            tool == null
                ? FactKeyNotSet(ActionTickleTool)
                : FactExists(ActionTickleTool, tool)
        };
    }
}