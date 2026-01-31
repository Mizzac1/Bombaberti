using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Die Ladebalken-Logik wurde mithilfe von Claude AI implementiert. 
/// Wir teilen alle Funktionen in einem Bereich auf, nachdem die Funktion endet, erhört sich der Ladebalken um einen Wert.
/// </summary>
public class LoadingManager : MonoBehaviour
{
    public GameObject loadingPanel;
    public Slider loadingSlider;
    public TextMeshProUGUI progressText;

    public void StartLoadingProcess(GameManager gameManager)
    {
        loadingPanel.SetActive(true);
        StartCoroutine(LoadGameProgressively(gameManager));
    }

    private IEnumerator LoadGameProgressively(GameManager gameManager)
    {
        UpdateProgress(0.1f, "Lade Tiled Map...");
        gameManager.InitializeTiledMap(); //Lese die Tilemap
        yield return null;

        UpdateProgress(0.2f, "Generiere Biome...");
        TiledObjectData mainGridRegion = gameManager.GetMainGridRegion();
        List<Vector2Int> biomePositions = new();
        List<BiomeType> biomeTypes = new();
        gameManager.GenerateRandomBiomes(Mathf.RoundToInt(mainGridRegion.size.x / 16), Mathf.RoundToInt(mainGridRegion.size.y / 16), biomePositions, biomeTypes); //16 = cellsize
        yield return null;

        UpdateProgress(0.3f, "Initialisiere Gitter...");
        gameManager.worldGrid.InitializeGrid(Mathf.RoundToInt(mainGridRegion.size.x / 16f), Mathf.RoundToInt(mainGridRegion.size.y / 16f));//16 = cellsize
        gameManager.worldGrid.transform.position = mainGridRegion.position;
        gameManager.caManager.InitializeGenerator(mainGridRegion, biomePositions, biomeTypes);
        gameManager.worldGrid.AssignCATypes(gameManager.worldVisualsManager.worldConfig);
        yield return null;

        for (int i = 0; i < gameManager.caManager.iterations; i++)
        {
            float progress = 0.3f + 0.5f * ((float)i / gameManager.caManager.iterations);
            UpdateProgress(progress, $"Zelluläre Automaten: Iteration {i + 1}/{gameManager.caManager.iterations}");
            gameManager.caManager.RunCAIteration(1);
            yield return null;
        }

        UpdateProgress(0.8f, "Platziere süße Katzen....");
        gameManager.caManager.FinalizeWorld();
        yield return null;

        UpdateProgress(0.9f, "Setze grußelige Marshmallows...");
        gameManager.worldVisualsManager.UpdateVisuals(gameManager.worldGrid);
        yield return null;

        UpdateProgress(1.0f, "Finde des großen Schatz!");

        gameManager.SpawnPlayerFromTiled();
        if (gameManager.worldGrid.playerController != null)
        {
            gameManager.worldGrid.playerController.OnWorldComplete();
        }
        yield return new WaitForSeconds(1f);

        MusicManager.instance.ToggleMusic();
        loadingPanel.SetActive(false);

    }
    private void UpdateProgress(float progress, string text)
    {
        loadingSlider.value = progress;
        progressText.text = text;
    }
}
