using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float fuseTime = 3f;
    public float explosionRadius = 1f;
    public GameObject explosionEffectPrefab;
    public SpriteRenderer spriteRenderer;
    Vector3 offset = new(0.5f, 0, 0); //Die Umrechnung von Weltkoordinaten in Gitterkoordinaten wie sie hier ausgeführt wurde, ist ungenau und nicht trivial. Hier wird ein manueller Offset verwendet, um die Positionsgenauigkeit zu verbessern.


    private WorldGrid worldGrid;
    private WorldVisualsManager worldVisualsManager;
    private int bombLevel;

    public void Initialize(WorldGrid grid, int level, BiomeType biome)
    {
        worldGrid = grid;
        bombLevel = level >= 20 ? 20 : level; //Ein Radius größer als 10 wäre Overkill.
        worldVisualsManager = FindAnyObjectByType<WorldVisualsManager>();

        if (worldVisualsManager != null && worldVisualsManager.worldConfig != null)
        {
            BiomeData biomeData = worldVisualsManager.worldConfig.GetBiomeData(biome);
            if (biomeData != null && spriteRenderer != null)
            {
                spriteRenderer.sprite = biomeData.bombSprite;
            }
            explosionEffectPrefab = biomeData.explosionEffectPrefab;
        }
        Invoke("Explode", fuseTime);
    }

    private void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position + offset, Quaternion.identity);
        }

        if (worldGrid != null)
        {
            Vector2 bombPosition = transform.position + offset; //Korrigiere fehlerhafte Rundung.
            float scaledRadius = explosionRadius * bombLevel;

            if (bombLevel > 10)
            {
                ApplyMooreExplosion(bombPosition, scaledRadius - 10f);
            }
            else
            {
                ApplyNeumannExplosion(bombPosition, scaledRadius);
            }

            if (worldVisualsManager != null)
            {
                worldVisualsManager.UpdateTiles(bombPosition, Mathf.RoundToInt(scaledRadius));
            }
        }
        Destroy(gameObject);
    }

    private void ApplyNeumannExplosion(Vector2 bombPosition, float radius)
    {
        int radiusInt = Mathf.RoundToInt(radius);

        worldGrid.DamageCellAtPosition(bombPosition);

        for (int i = 1; i <= radiusInt; i++)
        {
            Vector2[] positions = new Vector2[]
            {
                new(bombPosition.x + i, bombPosition.y),
                new(bombPosition.x - i, bombPosition.y),
                new(bombPosition.x, bombPosition.y + i),
                new(bombPosition.x, bombPosition.y - i)
            };

            foreach (var pos in positions)
            {
                if (explosionEffectPrefab != null)
                {
                    Instantiate(explosionEffectPrefab, pos, Quaternion.identity);
                }
                worldGrid.DamageCellAtPosition(pos);
            }

        }
    }

    private void ApplyMooreExplosion(Vector2 bombPosition, float radius)
    {
        int radiusInt = Mathf.RoundToInt(radius);

        for (int x = -radiusInt; x <= radiusInt; x++)
        {
            for (int y = -radiusInt; y <= radiusInt; y++)
            {
                Vector2 pos = new(bombPosition.x + x, bombPosition.y + y);
                if (explosionEffectPrefab != null)
                {
                    Instantiate(explosionEffectPrefab, pos, Quaternion.identity);
                }
                worldGrid.DamageCellAtPosition(pos);
            }
        }
    }
}
