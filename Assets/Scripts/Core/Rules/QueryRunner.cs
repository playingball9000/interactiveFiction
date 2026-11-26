using System.Collections.Generic;
using System.Linq;

public static class QueryRunner
{
    public static void RunPreMoveFacts(ILocation movedFrom)
    {
        // ActionMovedFromLocation is needed because player.currentLocation isn't about moving
        var facts = GetBaseFacts(RuleConcept.OnMove);
        facts.Add(Fact.Create(RuleKey.ActionMovedFromLocation, movedFrom.internalCode));

        if (movedFrom is Room room)
            facts.AddRange(room.GetRoomFacts());

        Execute(facts);
    }

    public static void RunPostMoveFacts(ILocation movedTo)
    {
        var facts = GetBaseFacts(RuleConcept.OnMove);
        facts.Add(Fact.Create(RuleKey.ActionMovedToLocation, movedTo.internalCode));

        if (movedTo is Room room)
        {
            facts.AddRange(room.GetRoomFacts());
            facts.Add(Fact.Create(RuleKey.ActionPlayerMovedToRoom, true));
        }
        else
        {
            facts.Add(Fact.Create(RuleKey.ActionPlayerMovedToArea, true));
        }

        Execute(facts);
    }

    public static void RunPostExamineFacts(IExaminable examined)
    {
        var facts = GetBaseFacts(RuleConcept.OnExamine);

        if (examined is Scenery)
        {
            facts.Add(Fact.Create(RuleKey.ActionTargetExaminable, examined.displayName));
            facts.Add(Fact.Create(RuleKey.ExaminableExamined, examined.examined));
        }

        Execute(facts);
    }

    public static void RunMeowFacts()
    {
        var facts = GetBaseFacts(RuleConcept.OnMeow);
        facts.AddRange(PlayerContext.Get.currentRoom.GetRoomFacts());

        if (PlayerContext.Get.currentRoom.internalCode == LocationCode.BedroomGap_r)
        {
            facts.Add(Fact.Create(RuleKey.CurrentLocationIsSubLocation, true));
        }
        else
        {
            facts.Add(Fact.Create(RuleKey.CurrentLocationIsSubLocation, false));
        }

        Execute(facts);
    }

    public static void RunTickleFacts(ComplexNPC tickled, BodyPart bodyPart, TickleToolBase tickleTool = null)
    {
        var facts = GetBaseFacts(RuleConcept.OnTickle);
        facts.AddRange(PlayerContext.Get.currentRoom.GetRoomFacts());

        facts.Add(Fact.Create(RuleKey.ActionTargetNpc, tickled.internalCode));
        facts.Add(Fact.Create(RuleKey.ActionTargetTicklePart, bodyPart));
        if (tickleTool != null)
        {
            facts.Add(Fact.Create(RuleKey.ActionTickleTool, tickleTool.internalCode));
        }

        Execute(facts);
    }

    public static void RunCardCompleteFacts(List<Card> completedCards, List<Card> lockedCards)
    {
        var facts = GetBaseFacts(RuleConcept.OnCardComplete);
        facts.AddRange(completedCards.Select(c => Fact.Create(RuleKey.CardCompleted, c.internalCode)));

        // Set isLocked to NOT isUnlocked basically
        lockedCards.ForEach(c => c.isLocked = !CardUtil.IsCardUnlocked(c, facts));
    }

    // Every query starts with the concept fact plus the player's facts
    private static List<Fact> GetBaseFacts(RuleConcept concept)
    {
        var facts = new List<Fact> { Fact.Create(RuleKey.Concept, concept) };
        facts.AddRange(PlayerContext.Get.GetPlayerFacts());
        return facts;
    }

    private static void Execute(List<Fact> facts)
    {
        Log.LogList(facts);
        RuleEngineRegistry.Get(RuleConstants.RULE_ENGINE_GENERAL).Execute(facts);
    }
}