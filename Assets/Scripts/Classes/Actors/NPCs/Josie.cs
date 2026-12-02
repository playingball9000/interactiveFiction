using System.Collections.Generic;
using System.Linq;



[System.Serializable]
public class Josie : ComplexNPC, ITickleable
{
    public string dialogueFile { get; set; } = "josieDialogue";
    public NpcCode internalCode { get; set; } = NpcCode.Josie;
    public LocationCode currentLocation { get; set; }
    public List<IWearable> clothes { get; set; } = new();
    public string displayName { get; set; } = "Josie";
    public string description { get; set; } = "Josie has a cute, mousy face framed by soft brown hair and oversized glasses that occasionally slip down her nose. Having already kicked off her shoes at the door to get comfortable, she's dressed for lounging. She wears a snug, cropped hoodie that accentuates her surprisingly curvy figure and ample chest, paired with tight cotton boyshorts that hug her hips and show off her long, bare legs.";
    public string adjective { get; set; } = "";
    public bool examined { get; set; } = false;

    public Memory memory { get; set; } = new();
    public List<IExaminable> examinables { get; set; } = new();
    public List<BodyPart> availableSpots { get; set; } = new() { BodyPart.Feet, BodyPart.Stomach, BodyPart.Underarms, BodyPart.Knees };

    public TrapData trap { get; set; } = null; // null = not trapped

    public Josie()
    {
        examinables.Add(new ItemBase()
        {
            displayName = "glasses",
            adjective = "oversized",
            description = "A pair of thick, oversized glasses that sit comically on Josie's face, occasionally slipping down her nose."
        });
        examinables.Add(new ItemBase()
        {
            displayName = "hoodie",
            adjective = "cropped",
            description = "A snug, cropped hoodie that hugs Josie's surprisingly curvy figure and ample chest."
        });
        examinables.Add(new ItemBase()
        {
            displayName = "boyshorts",
            adjective = "cotton",
            description = "Tight cotton boyshorts that hug Josie's hips and show off her long, bare legs."
        });
        examinables.Add(new ItemBase()
        {
            displayName = "feet",
            description = "Josie is completely barefoot. Her soles are soft and pink, and her toes are freshly painted with a cute, glossy pastel pedicure, making her feet an obvious, completely unprotected target for your weekend schemes."
        });
    }

    public string GetDescription()
    {
        string fullDescription = $@"{description}";

        if (clothes.Any())
        {
            string clothingListString = string.Join(", ", clothes.Select(clothingItem => $"{clothingItem.displayName}"));
            fullDescription = fullDescription + $"{displayName} is wearing {clothingListString}";
        }

        return trap != null ? trap.description : fullDescription;
    }

    public string GetDisplayName()
    {
        return trap != null ? $"{displayName} ({trap.displayTag})" : $"{displayName}";
    }

    public List<Fact> GetNpcFacts()
    {
        List<Fact> npcFacts = new()
        {
            Fact.Create(RuleKey.NpcJosieTrapped, trap != null)
        };
        if (trap != null)
        {
            npcFacts.Add(Fact.Create(RuleKey.NpcJosieTrapCode, trap.code));
        }

        npcFacts.Add(Fact.Create(RuleKey.NpcJosieCurrentLocation, currentLocation));

        npcFacts.AddRange(memory.GetMemoryFacts());

        return npcFacts;
    }

    public List<BodyPart> GetAvailableSpots()
    {
        return trap != null ? trap.exposedSpots : availableSpots;
    }

    public bool GetGiveReaction(IItem giftedItem)
    {
        return false;
    }
    public bool GetInsultReaction()
    {
        return false;
    }

}
