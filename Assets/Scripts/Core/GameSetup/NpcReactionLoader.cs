using System.Collections.Generic;
using UnityEngine;
using YamlDotNet.Serialization;

public static class NpcReactionLoader
{
    public static void LoadReactions()
    {
        TextAsset yamlFile = Resources.Load<TextAsset>("Json/npcReactions");

        if (yamlFile == null)
        {
            Debug.LogError("Could not find npcReactions yaml!");
            return;
        }

        var deserializer = new DeserializerBuilder().Build();
        var reactions = deserializer.Deserialize<Dictionary<string, List<string>>>(yamlFile.text);

        NpcReactionRegistry.Load(reactions);
    }
}