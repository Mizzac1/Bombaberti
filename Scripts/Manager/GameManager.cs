using UnityEngine;
using SuperTiled2Unity;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using TMPro;


public class GameManager : MonoBehaviour
{
    private SuperMap tiledMap;
    public GameObject tiledMapPrefab;
    public WorldGrid worldGrid;
    public CAManager caManager;
    public WorldVisualsManager worldVisualsManager;
    public GameObject caTilesPrefab;
    public LoadingManager loadingManager;

    public void InitializeTiledMap()
    {
        GameObject instantiateMap = Instantiate(tiledMapPrefab, Vector3.zero, Quaternion.identity);
        tiledMap = instantiateMap.GetComponentInChildren<SuperMap>();

        if (worldVisualsManager != null)
        {
            Tilemap[] tiledObjectTilemaps = tiledMap.GetComponentsInChildren<Tilemap>();
            foreach (var tm in tiledObjectTilemaps)
            {
                if (tm.name == "CaveGrid")
                {
                    worldVisualsManager.wallTilemap = tm;
                }
                else if (tm.name == "Loot")
                {
                    worldVisualsManager.interactableTilemap = tm;
                }
            }
        }
    }

    private void Start()
    {
        if (loadingManager != null)
        {
            loadingManager.StartLoadingProcess(this);
        }
    }
    /// <summary>
    /// Wir lesen die ganzen Biome aus, die wir in WorldConfig zugewiesen haben, und platzieren größtenteils zufällig Kerne im Gitter.
    /// 
    /// </summary>
    /// <param name="width"> Breite des Gitters</param>
    /// <param name="height"> Höhe des Gitters</param>
    /// <param name="positions">Liste für die ausgewählten Positionen</param>
    /// <param name="types">Liste für die zugehörigen Biome</param>
    public void GenerateRandomBiomes(int width, int height, List<Vector2Int> positions, List<BiomeType> types)
    {
        List<BiomeType> allBiomeTypes = caManager.worldConfig.GetAllBiomeTypes();
        HashSet<BiomeType> existingBiomes = new();

        for (int i = 0; i < allBiomeTypes.Count; i++)
        {
            if (allBiomeTypes[i] == BiomeType.BUW) //Stelle sicher, dass BUW fast immer beim Spieler spawned (Hardcoded).
            {
                int setX = width / 2;
                positions.Add(new Vector2Int(setX, 0));
                types.Add(BiomeType.BUW);
                existingBiomes.Add(allBiomeTypes[i]);
            }
            else //Platziere Restliche Biome zufällig ins Gitter.
            {
                int randomX = Random.Range(0, width);
                int randomY = Random.Range(0, height);

                positions.Add(new Vector2Int(randomX, randomY));
                types.Add(allBiomeTypes[i]);
                existingBiomes.Add(allBiomeTypes[i]);
            }
        }

        foreach (var biome in allBiomeTypes) //Stelle sicher, dass wirklich alle Biome eine Position bekommen haben.
        {
            if(!existingBiomes.Contains(biome))
            {
                int random = Random.Range(2, allBiomeTypes.Count);
                int randomX = Mathf.FloorToInt(height / random);
                int randomY = Mathf.FloorToInt(width / random);
                positions.Add(new Vector2Int(randomX, randomY));
                types.Add(biome);
            }
        }

    }

    public TiledObjectData GetMainGridRegion()
    {
        var objectLayers = tiledMap.GetComponentsInChildren<SuperObjectLayer>();
        foreach (var layer in objectLayers)
        {
            if (layer.name == "CaveGrid")
            {
                var tiledObjects = layer.GetComponentsInChildren<SuperTiled2Unity.SuperObject>();
                foreach (var obj in tiledObjects)
                {
                    return new TiledObjectData
                    {
                        name = obj.name,
                        position = obj.transform.position,
                        size = new Vector2(obj.m_Width, obj.m_Height)
                    };
                }
            }
        }
        return null;
    }

    /// <summary>
    /// Verschiebe Player an die Position von Spawn Position aus Tiled.
    /// </summary>
    public void SpawnPlayerFromTiled()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        var objectLayers = tiledMap.GetComponentsInChildren<SuperTiled2Unity.SuperObjectLayer>();
        foreach (var layer in objectLayers)
        {
            if (layer.name == "Spawn")
            {
                var spawnPointObject = layer.transform.Find("SpawnPoint");
                if (spawnPointObject != null)
                {
                    player.transform.position = spawnPointObject.position;
                    player.rb.gravityScale = 0;
                    player.rb.linearVelocity = new Vector2(0, 0);
                    player.rb.gravityScale = 1;

                    layer.gameObject.SetActive(false);
                    return;
                }
            }
        }
    }
}


