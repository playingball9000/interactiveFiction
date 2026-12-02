using System.Collections.Generic;

[System.Serializable]
public class TrapData
{
    public TrapCode code;
    public List<BodyPart> exposedSpots;
    public string description;
    public string displayTag;
}

public enum TrapCode
{
    FREE, // Not trapped
    UNDER_BED,
    FALLING_PLANT,
    BATHROOM_SINK
}

public static class TrapDatabase
{
    public static readonly Dictionary<TrapCode, TrapData> Traps = new Dictionary<TrapCode, TrapData>
    {
        [TrapCode.UNDER_BED] = new TrapData
        {
            code = TrapCode.UNDER_BED,
            exposedSpots = new List<BodyPart>
            {
                BodyPart.Feet, BodyPart.Ribs, BodyPart.Stomach
            },
            displayTag = "Trapped under the bed",
            description =
                "You inspect your handiwork. Josie is thoroughly wedged on her stomach with her boyshorts riding up slightly. The low wooden slats of the bedframe press snugly against her back, pinning her down. Because she had to reach both arms forward, her elbows are trapped ahead of her in the narrow gap, leaving her unable to guard her stomach or ribs. Her feet flail helplessly, her soft, pink soles and arches completely exposed and defenseless."
        },
        [TrapCode.FALLING_PLANT] = new TrapData
        {
            code = TrapCode.FALLING_PLANT,
            exposedSpots = new List<BodyPart>
            {
                BodyPart.Feet, BodyPart.Knees, BodyPart.Underarms, BodyPart.Ribs
            },
            displayTag = "Holding up plant",
            description =
                "Josie stands strained on her tiptoes, both hands pressed desperately against the base of the ceramic pot teetering on the edge of a high shelf. The full-body stretch pulls her cropped hoodie tight across her chest and lifts the hem high, exposing her smooth, taut midriff. Her ribs and armpits are also vulnerable due to the fact that she is unable to lower her arms though you don't have an immediate way to get at either spot."
        },
        [TrapCode.BATHROOM_SINK] = new TrapData
        {
            code = TrapCode.BATHROOM_SINK,
            exposedSpots = new List<BodyPart>
            {
                BodyPart.Thighs, BodyPart.Feet, BodyPart.Stomach
            },
            displayTag = "Stuck under bathroom Sink",
            description =
                "In an attempt to reach the back of the cabinet, Josie has wedged her torso awkwardly between the U-bend pipe and the narrow wooden frame of the sink. Her muffled groans of frustration echo from inside the cabinet while her lower half remains stranded out on the tile floor. The hem of her hoodie has ridden up around her waist, leaving the soft skin of her stomach exposed. WIth her knees resting on the bathmat, her thighs and bare soles are completely vulnerable to your whims."
        }
    };

    public static TrapData Get(TrapCode code)
    {
        return Traps.TryGetValue(code, out var trap) ? trap : null;
    }
}