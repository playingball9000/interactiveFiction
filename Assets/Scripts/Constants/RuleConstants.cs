public static class RuleConstants
{
    public const string RULE_ENGINE_GENERAL = "rule_engine_general";
    public const string RULE_ENGINE_GLOBAL = "rule_engine_global";
    public const string RULE_ENGINE_AREA = "rule_engine_area";

}

public enum RuleConcept
{
    OnGive,
    OnMove,
    OnExamine,
    OnMeow,
    OnPaw,
    OnTickle,
    OnCardComplete
}


public enum RuleKey
{
    Concept,
    CurrentLocation,
    CurrentLocationIsSubLocation,
    CurrentRoom,
    CurrentArea,
    PlayerEquipment,
    PlayerAbilities,

    NpcJosieTrapped,
    NpcJosieTrapCode,

    InInventory,
    InRoomNpc,
    InRoomItem,

    RoomVisited,
    ExaminableExamined,

    CardCompleted,

    ActionTargetNpc,
    ActionTargetExaminable,
    ActionTargetItem,
    ActionMovedToLocation,
    ActionMovedFromLocation,
    ActionPlayerMovedToArea,
    ActionPlayerMovedToRoom,

    ActionTargetTicklePart,
    ActionTickleTool,

    TurnsInCurrentRoom
}