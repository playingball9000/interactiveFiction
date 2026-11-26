using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

public static class NpcReactionLoader
{
    private static Dictionary<string, string> npcReactions;

    public static void LoadReactions()
    {
        TextAsset yamlFile = Resources.Load<TextAsset>("Json/npcReactions");

        if (yamlFile == null)
        {
            Debug.LogError("Could not find npcReactions yaml!");
            return;
        }

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var yamlObject = deserializer.Deserialize<object>(yamlFile.text);

        var serializer = new SerializerBuilder()
            .JsonCompatible()
            .Build();

        string json = serializer.Serialize(yamlObject);

        npcReactions = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        NpcReactionRegistry.Load(npcReactions);
    }
}