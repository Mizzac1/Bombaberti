using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "WorldConfig", menuName = "Scriptable Objects/WorldConfig")]
public class WorldConfig : ScriptableObject
{
    public List<BiomeData> biomeConfigs;

    public BiomeData GetBiomeData(BiomeType biomeType)
    {
        foreach (var biome in biomeConfigs)
        {
            if (biome.biomeType == biomeType) return biome;
        }

        foreach (var biome in biomeConfigs)
        {
            if (biome.biomeType == BiomeType.Marshmallow) return biome;
        }
        return null;
    }

    public List<BiomeType> GetAllBiomeTypes()
    {
        List<BiomeType> types = new();
        foreach (var biome in biomeConfigs)
        {
            types.Add(biome.biomeType);
        }
        return types;
    }

}
