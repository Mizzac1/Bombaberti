using System.Collections.Generic;
using UnityEngine;
public class CAManager : MonoBehaviour
{
    public WorldGrid worldGrid;
    public PCAConfig pcaConfig;
    public WorldConfig worldConfig;

    [Header("Generation Settings")]
    public int iterations = 25; //25 Iterationen brauchen rund 30 Sekunden für die Berechnung der CAs. (Manuell gemessen)

    public void InitializeGenerator(TiledObjectData tiledData, List<Vector2Int> biomePositions, List<BiomeType> biomeTypes)
    {
        worldGrid.InitializeGrid(Mathf.RoundToInt((int)tiledData.size.x / 16), Mathf.RoundToInt((int)tiledData.size.y / 16)); //16f = die Größe der Zellen.
        worldGrid.biomePositions = biomePositions;
        worldGrid.biomeTypes = biomeTypes;
        worldGrid.GenerateVoronoi();

        worldGrid.AssignCATypes(worldConfig);
        RunCAIteration(iterations);
        FinalizeWorld();
    }

    /// <summary>
    /// Wir lassen einen PCA über das Gitter laufen, der zufällig auf lebende Zelle, eine Truhe oder eine Falle platziert.
    /// </summary>
    public void SpawnChestAndTraps()
    {
        for (int x = 0; x < worldGrid.width; x++)
        {
            for (int y = 0; y < worldGrid.height; y++)
            {
                Cell cell = worldGrid.grid[x, y];

                if (cell.cellState == CellState.Alive)
                {
                    float rand = Random.value;
                    if (rand < pcaConfig.chestProb)
                    {
                        cell.cellState = CellState.Chest;
                    }
                    else if (rand < pcaConfig.chestProb + pcaConfig.trapProb)
                    {
                        cell.cellState = CellState.Trap;
                    }
                }
                worldGrid.grid[x, y] = cell;
            }
        }
    }

    /// <summary>
    /// Wir lesen die Biomedaten aus, und übergeben ihn, um später bestimmen zu können welcher CA an welcher Position ausgeführt werden soll.
    /// </summary>
    /// <returns>Gibt das Gitter mit den neuen Zuständen zurück.</returns>
    private Cell[,] ApplyAllCARules()
    {
        Cell[,] nextGrid = new Cell[worldGrid.width, worldGrid.height];
        for (int x = 0; x < worldGrid.width; x++)
        {
            for (int y = 0; y < worldGrid.height; y++)
            {
                Cell currentCell = worldGrid.grid[x, y];
                BiomeData biomeData = worldConfig.GetBiomeData(currentCell.biomeType);
                if (biomeData == null)
                {
                    nextGrid[x, y] = currentCell;
                    continue;
                }
                nextGrid[x, y] = ApplyCARules(currentCell, new Vector2Int(x, y), biomeData);
            }
        }
        return nextGrid;
    }

    /// <param name="iterations">Anzahl der Iterationen für alle Zellen des Gitters.</param>
    public void RunCAIteration(int iterations)
    {
        if (iterations > 0)
        {
            Cell[,] nextGrid = ApplyAllCARules();
            worldGrid.grid = nextGrid;
        }
    }

    /// <summary>
    /// Je nach BiomeType (aus biomeData) führen wir einen anderen Ca aus. PCAs werden mit der selbe Methode des ursprünglichen CAs berechnet, nur gibt er einen lebendigen Zustand nur zu 90% zurück.
    /// </summary>
    /// <param name="cell">Zelle des Gitters in der die Methode aufgerufen wurde.</param>
    /// <param name="position">Position der Zelle</param>
    /// <param name="biomeData">Biome-Daten, liest CA-Konfiguartionen und CA-Typ aus.</param>
    /// <returns></returns>
    private Cell ApplyCARules(Cell cell, Vector2Int position, BiomeData biomeData)
    {

        return biomeData.caType switch
        {
            CAType.GoL => biomeData.golConfig != null ? ApplyGoLRules(cell, position, biomeData.golConfig, biomeData.isPCA) : cell,
            CAType.Lenia => biomeData.leniaConfig != null ? ApplyLeniaRules(cell, position, biomeData.leniaConfig, biomeData.isPCA) : cell,
            CAType.ECA => biomeData.ecaConfig != null ? ApplyECARules(cell, position, biomeData.ecaConfig, biomeData.isPCA) : cell,
            _ => cell,
        };
    }
    /// <summary>
    /// Rufe alle finalen Funktionen auf, in diesem Fall nur die Funktion, um Truhen und Fallen zu spawnen.
    /// </summary>
    public void FinalizeWorld()
    {
        SpawnChestAndTraps();
    }

    //[Obsolete("Diese Methode wird nicht genutzt. Eine Reaktivierung und die Nutzung für weitere PCA-spezifische Anwendungen wären möglich.")]
    //private void ApplyPCARules(Cell cell, Vector2Int position, PCAConfig config)
    //{
    //    Cell[,] nextGrid = worldGrid.grid.Clone() as Cell[,];

    //    for (int x = 0; x < worldGrid.width; x++)
    //    {
    //        for (int y = 0; y < worldGrid.height; y++)
    //        {
    //            Cell currentCell = worldGrid.grid[x, y];
    //            BiomeData biomeData = worldConfig.GetBiomeData(currentCell.biomeType);
    //            if (biomeData != null)
    //            {
    //                nextGrid[x, y] = biomeData.caType switch
    //                {
    //                    CAType.GoL => biomeData.golConfig != null ? ApplyGoLRules(currentCell, new Vector2Int(x, y), biomeData.golConfig, biomeData.isPCA) : currentCell,
    //                    CAType.Lenia => biomeData.leniaConfig != null ? ApplyLeniaRules(currentCell, new Vector2Int(x, y), biomeData.leniaConfig, biomeData.isPCA) : currentCell,
    //                    CAType.ECA => biomeData.ecaConfig != null ? ApplyECARules(currentCell, new Vector2Int(x, y), biomeData.ecaConfig, biomeData.isPCA) : currentCell,
    //                    _ => currentCell,
    //                };
    //            }
    //        }
    //    }
    //    worldGrid.grid = nextGrid;
    //}

    /// <summary>
    /// Führe GoL-CA gemäß Kapitel 3.2, mit unterschiedlichen B-/S-Regeln des konfigurierten Biomes, aus.
    /// </summary>
    /// <param name="cell">Betrachtete Zelle für GoL</param>
    /// <param name="position">Position der Zelle</param>
    /// <param name="config">GoL-Konfiguration, konfiguriert durch biomeData</param>
    /// <param name="isPCA">Check, ob das ein PCA ist.</param>
    /// <returns>Gib entweder den berechneten Zustand direkt zurück, wenn es ein PCA ist, gib ihn nur noch zu 90% zurück, anderfalls stribt die Zelle.</returns>
    private Cell ApplyGoLRules(Cell cell, Vector2Int position, GoLConfig config, bool isPCA)
    {
        int liveNeighbors = worldGrid.CountNeighbors(position);
        Cell newCell = cell;

        if (cell.cellState == CellState.Alive) //Wenn die betrachtete Zelle genügend Nachbarn hat, überlebt sie, sonst stibt sie (siehe S-Rules aus Definition 3.2.1).
        {
            if (config.sRules.Contains(liveNeighbors))
            {
                newCell.cellState = CellState.Alive;
            }
            else
            {
                newCell.cellState = CellState.Dead;
            }
        }
        else
        {
            if (config.bRules.Contains(liveNeighbors)) //Wenn die betrachtete Zelle genügend Nachbarn hat, wird sie wiederbelebt, anderfalls bleibt sie tot (siehe S-Rules aus Definition 3.2.1).
            {
                newCell.cellState = CellState.Alive;
            }
            else
            {
                newCell.cellState = CellState.Dead;
            }
        }

        if (newCell.cellState == CellState.Alive && isPCA)
        {
            newCell.cellState = Random.value < 0.9f ? CellState.Alive : CellState.Dead; //Wahrscheinlichkeit am Leben zu bleiben 90%
        }
        return newCell;
    }
    /// <summary>
    /// Führe Lenia-CA gemäß Abschnitt 4.5.1, mit verschiedenen Eingabewerten des konfigurierten Biomes, aus.
    /// </summary>
    /// <param name="cell">Betrachtete Zelle für Lenia</param>
    /// <param name="position">Position der Zelle</param>
    /// <param name="config">Lenia-Konfiguration, konfiguriert durch biomeData</param>
    /// <param name="isPCA">Check, ob das ein PCA ist.</param>
    /// <returns>Zustand der Zelle nach Berechnung von Lenia</returns>
    private Cell ApplyLeniaRules(Cell cell, Vector2Int position, LeniaConfig config, bool isPCA)
    {
        float potential = GetLeniaPotential(cell, position, config);
        float growthRate = GetLeniaGrowthRate(potential, config);
        cell.continousState = Mathf.Clamp01(cell.continousState + growthRate);
        cell.cellState = cell.continousState > 0.2f ? CellState.Alive : CellState.Dead;

        if (cell.cellState == CellState.Alive && isPCA)
        {
            cell.cellState = Random.value < 0.9f ? CellState.Alive : CellState.Dead;
            cell.continousState = Random.value < 0.9f ? cell.continousState : 0.1f;
        }

        if (position.x == 0 ||position.y == 0 || position.x == worldGrid.width || position.y == worldGrid.height)
        {
            cell.cellState = CellState.Alive;
        }
        return cell;
    }

    /// <summary>
    /// Berechnet Das Lenia-Potentialfeld für eine Zelle, indem eine diskrete Faltung mit einem Gauß-Kernel über die Nachbarschaft ausgeführt wird.
    /// </summary>
    /// <param name="cell">Die Zelle, für die das Potential berechnet wird.</param>
    /// <param name="position">Position der Zelle</param>
    /// <param name="config">Lenia-Konfiguration, konfiguriert durch biomeData</param>
    /// <returns>Das Potential</returns>
    private float GetLeniaPotential(Cell cell, Vector2Int position, LeniaConfig config)
    {
        float potentialSum = 0f;
        float kernelWeightSum = 0f;
        int x = position.x;
        int y = position.y;

        int r = Mathf.CeilToInt(config.kernelRadius);
        for (int i = x - r; i <= x + r; i++)
        {
            for (int j = y - r; j <= y + r; j++)
            {
                //Torus-Randbehandlung, beachte dies bei der Berechnung des Abstands, nutze hierfür den euklidischen Abstand.
                int neighborX = (i + worldGrid.width) % worldGrid.width;
                int neighborY = (j + worldGrid.height) % worldGrid.height;

                Cell neighborCell = worldGrid.grid[neighborX, neighborY];

                float dx = Mathf.Abs(x - i);
                float dy = Mathf.Abs(y - j); //Math.Abs y - i vs y - j!

                if (dx > worldGrid.width / 2) dx = worldGrid.width - dx;
                if (dy > worldGrid.height / 2) dy = worldGrid.height - dy;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                if (distance < config.kernelRadius)
                {
                    float kernelWeight = LeniaKernel(distance / config.kernelRadius, config);
                    potentialSum += neighborCell.continousState * kernelWeight;
                    kernelWeightSum += kernelWeight;
                }
            }
        }

        if (kernelWeightSum > 0f)
        {
            return potentialSum / kernelWeightSum;
        }

        return 0f;
    }

    private float LeniaKernel(float r, LeniaConfig config)
    {
        return Mathf.Exp(-Mathf.Pow(r, 2) / (2 * config.kernelShape)); //Gausfunktion
    }

    private float GetLeniaGrowthRate(float potential, LeniaConfig config)
    {
        return 2 * Mathf.Exp(-Mathf.Pow(potential - config.mu, 2) / (2 * config.sigma)) - 1; //Wachstumsfunktion
    }

    /// <summary>
    /// Führe ECA gemäß der alternativen Definition 3.3.2 aus. Nutze hier die Regel des konfigurierten Biomes.
    /// </summary>
    /// <param name="cell">Betrachtete Zelle für Lenia</param>
    /// <param name="position">Position der Zelle</param>
    /// <param name="config">ECA-Konfiguration, konfiguriert durch biomeData</param>
    /// <param name="isPCA">Check, ob das ein PCA ist.</param>
    /// <returns>Zustand der Zelle nach Berechnung des ECAs</returns>
    private Cell ApplyECARules(Cell cell, Vector2Int position, ECAConfig config, bool isPCA)
    {
        Cell newCell = cell;
        int stateCode = 0;
        int x = position.x;
        int y = position.y;
        //Linker Zustand
        if (x > 0 && worldGrid.grid[x - 1, y].cellState == CellState.Alive)
        {
            stateCode += 4; //Binär 100
        }
        //Zustand der Zelle
        if (worldGrid.grid[x, y].cellState == CellState.Alive)
        {
            stateCode += 2; //Binär 010
        }
        //Rechter Zustand
        if (x < worldGrid.width - 1 && worldGrid.grid[x + 1, y].cellState == CellState.Alive)
        {
            stateCode += 1; //Binär 001
        }
        //Bitshift-Operation gemäß Definition 3.3.2.
        bool newStateIsAlive = ((config.ruleNumber >> stateCode) & 1) == 1;
        cell.cellState = newStateIsAlive ? CellState.Alive : CellState.Dead;

        if (newCell.cellState == CellState.Alive && isPCA)
        {
            newCell.cellState = Random.value < 0.9f ? CellState.Alive : CellState.Dead;
        }
        return newCell;
    }    
}

