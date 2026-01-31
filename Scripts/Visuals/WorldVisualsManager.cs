using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Um diese Klasse zu verstehen, ist die Erklärung des Teilablaufs des Workflows zur Erstellung eines Biome notwendig.
/// 1. Erstelle ein TileSet.
/// 2. Slice dieses TileSet im SpriteEditor.
/// 3. Erstelle ein RuleTileSet und ziehe es in die Biome-Konfiguration, dadurch wird das Meiste der visuellen Logik übernommen.
/// </summary>
public class WorldVisualsManager : MonoBehaviour
{
    public WorldGrid worldGrid;
    public WorldConfig worldConfig;
    public Tilemap wallTilemap;
    public Tilemap interactableTilemap;

    public void UpdateVisuals(WorldGrid worldGrid)
    {
        //Falls wir Restarten sollten, entferne alle Tiles.
        wallTilemap.ClearAllTiles();
        interactableTilemap.ClearAllTiles();

        Vector3 gridposition = worldGrid.transform.position;
        float tiledMapY = gridposition.y;

        for (int x = 0; x < worldGrid.width; x++)
        {
            for (int y = 0; y < worldGrid.height; y++)
            {
                Cell cell = worldGrid.grid[x, y];
                Vector3Int tilePosition = new(x + Mathf.FloorToInt(gridposition.x), Mathf.RoundToInt(tiledMapY) - y, 0);

                BiomeData biomeData = worldConfig.GetBiomeData(cell.biomeType);

                switch (cell.cellState) //Hier übernimmt RuleTileSet die restliche Logik, wir teilen nur mit welche Position, und welches RuleTileSet.
                {
                    case CellState.Alive:
                        if (biomeData.wallRuleTile != null)
                        {
                            wallTilemap.SetTile(tilePosition, biomeData.wallRuleTile);
                        }
                        break;
                    case CellState.Chest:
                        if (biomeData.chestTile != null)
                        {
                            interactableTilemap.SetTile(tilePosition, biomeData.chestTile);
                        }
                        break;
                    case CellState.Trap:
                        if (biomeData.trapTile != null)
                        {
                            interactableTilemap.SetTile(tilePosition, biomeData.trapTile);
                        }
                        break;

                }
            }
        }
    }

    /// <summary>
    /// Hier übernimmt RuleTileSet wieder die meiste Logik. Mit der Explosion, müssen Tiles in einem genügend großen Radius geupdated werden. 
    /// </summary>
    /// <param name="center">Position der Explosion</param>
    /// <param name="radius">Radius der Bombe</param>
    public void UpdateTiles(Vector2 center, int radius)
    {
        Vector3 gridposition = worldGrid.transform.position;
       
        int centerX = Mathf.FloorToInt(center.x - gridposition.x); //Manueller Rundungsausgleich in Bomb.cs
        int centerY = Mathf.RoundToInt(gridposition.y - center.y); //Beachte Invertierte Y-Achse von Tiled

        List<Vector3Int> positionToUpdateWall = new();
        List<TileBase> tilesToSetWall = new();
        List<Vector3Int> positionToUpdateInteractable = new();
        List<TileBase> tilesToSetInteractable = new();

        for (int x = centerX - radius; x <= centerX + radius; x++)
        {
            for (int y = centerY - radius; y <= centerY + radius; y++)
            {
                if (x >= 0 && x < worldGrid.width && y >= 0 && y < worldGrid.height)
                {
                    Cell cell = worldGrid.grid[x, y];
                    Vector3Int tilePosition = new(x + Mathf.FloorToInt(gridposition.x), Mathf.RoundToInt(gridposition.y) - y, 0);

                    BiomeData biomeData = worldConfig.GetBiomeData(cell.biomeType);

                    positionToUpdateWall.Add(tilePosition);
                    tilesToSetWall.Add(null);
                    positionToUpdateInteractable.Add(tilePosition);
                    tilesToSetInteractable.Add(null);

                    switch (cell.cellState)
                    {
                        case CellState.Alive:
                            if ( biomeData.wallRuleTile != null )
                            {
                                positionToUpdateWall.Add(tilePosition);
                                tilesToSetWall.Add(biomeData.wallRuleTile);
                            }
                            break;
                        case CellState.Chest:
                            if (biomeData.chestTile != null)
                            {
                                positionToUpdateInteractable.Add(tilePosition);
                                tilesToSetInteractable.Add(biomeData.chestTile);
                            }
                            break;
                        case CellState.Trap:
                            if (biomeData.trapTile != null)
                            {
                                positionToUpdateInteractable.Add(tilePosition);
                                tilesToSetInteractable.Add(biomeData.trapTile);
                            }
                            break;
                    }
                }
            }
        }

        wallTilemap.SetTiles(positionToUpdateWall.ToArray(), tilesToSetWall.ToArray());
        interactableTilemap.SetTiles(positionToUpdateInteractable.ToArray(), tilesToSetInteractable.ToArray())
;    }
}
