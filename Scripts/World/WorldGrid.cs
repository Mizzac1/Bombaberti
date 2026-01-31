using UnityEngine;
using System.Collections.Generic;

public class WorldGrid : MonoBehaviour
{
    public int width;
    public int height;
    public Cell[,] grid;

    public List<Vector2Int> biomePositions = new();
    public List<BiomeType> biomeTypes = new();
    public PlayerController playerController;

    public void InitializeGrid(int width, int height)
    {
        this.width = width;
        this.height = height;
        grid = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = new Cell();
            }
        }
    }

    /// <summary>
    /// Voronoi nimmt die Kerne bzw. die Positionen die den Biomen zugewiesen wurde, und breitet diese aus, bis sie auf ein anderes Kern bzw. Biome treffen.
    /// Mit der Ausbreitung werden alle Informationen aus den Biome-Konfigurationen an die Zellen übergeben.
    /// </summary>
    public void GenerateVoronoi()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int closestCoreIndex = 0;
                float minDistance = float.MaxValue;
                //Finde den nächstgelegenden Biome-Kern.
                for (int i = 0; i < biomePositions.Count; i++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), biomePositions[i]);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestCoreIndex = i;
                    }
                }
                grid[x, y].biomeType = biomeTypes[closestCoreIndex];
                grid[x, y].cellState = CellState.Alive;
            }
        }
    }

    /// <summary>
    /// Nach Voronoi, können wir die CA-Typen, aus den Biome-Konfigurationen extrahieren, und anwenden.
    /// Wir haben eine zufällige Start-Konfiguration mit 70% lebenden Zellen, und 30% tote Zellen. 
    /// Für Lenias kontinuierliche Zustände, wählen wir eine aggressive Start-Konfiguration, bei dem 95% aller Zellen einen hohen Startwert bekommen, da sonst Lenia-Automaten i.d.R. zu schnell aussterben würden.
    /// </summary>
    /// <param name="config"></param>
    public void AssignCATypes(WorldConfig config)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                BiomeData biomeData = config.GetBiomeData(grid[x, y].biomeType);
                if (biomeData != null)
                {
                    grid[x, y].caType = biomeData.caType;

                    if (Random.value < 0.3f) //Relevante Startkonfiguration für GoL und ECA
                    {
                        grid[x, y].cellState = CellState.Dead;
                    }
                    else
                    {
                        grid[x,y].cellState = CellState.Alive;
                    }

                    if (Random.value < 0.05f)//Relevante Startkonfiguration für Lenia
                    {
                        grid[x, y].continousState = Random.Range(0.1f, 0.3f);
                    }
                    else
                    {
                        grid[x, y].continousState = 0.7f;
                    }

                }
            }
        }
    }

    /// <summary>
    /// Töte Zellen wenn sie von einer Explosion getroffen werden.
    /// </summary>
    /// <param name="worldPosition">Position der Bombe</param>
    public void DamageCellAtPosition(Vector2 worldPosition)
    {
        Vector3 gridposition = this.transform.position;
        int x = Mathf.FloorToInt(worldPosition.x - gridposition.x); //Manueller Rundungsausgleich in Bomb.cs
        int y = Mathf.RoundToInt(gridposition.y - worldPosition.y); //Beachte Invertierte Y-Achse von Tiled

        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            Cell cell = grid[x, y];

            if (cell.cellState == CellState.Alive)
            {
                cell.cellState = CellState.Dead;
                grid[x, y] = cell;
            }
            else if (cell.cellState == CellState.Chest)
            {
                playerController.AddLevel(1);
                cell.cellState = CellState.Dead;
                grid[x, y] = cell;

            }
            else if (cell.cellState == CellState.Trap)
            {
                playerController.AddLevel(-3);
                cell.cellState = CellState.Dead;
                grid[x, y] = cell;

            }
        }
    }
    /// <summary>
    /// Berechnung der Nachbarschaften nach Moore.
    /// </summary>
    /// <param name="position">Position der Zelle</param>
    /// <returns>Anzahl der lebendigen Nachbarn</returns>
    public int CountNeighbors(Vector2Int position)
    {
        int aliveNeighbors = 0;
        int x = position.x;
        int y = position.y;

        for (int i = x - 1; i <= x + 1; i++)
        {
            for (int j = y - 1; j <= y + 1; j++)
            {
                if(i >= 0 && i < width && j >= 0 && j < height && (i != x || j != y))
                {
                    if (grid[i, j].cellState == CellState.Alive)
                    {
                        aliveNeighbors++;
                    }
                }
            }
        }
        return aliveNeighbors;
    }

    public BiomeType GetBiomeAtPosition(Vector3 worldPosition)
    {
        Vector3 gridposition = transform.position;
        int x = Mathf.FloorToInt(worldPosition.x - gridposition.x); //Manueller Rundungsausgleich für Bomben in Bomb.cs
        int y = Mathf.FloorToInt(gridposition.y - worldPosition.y); //Beachte Invertierte Y-Achse von Tiled

        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return grid[x, y].biomeType;
        }
        return BiomeType.BUW;
    }
}
