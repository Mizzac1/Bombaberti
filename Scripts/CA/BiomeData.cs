using UnityEngine;
using UnityEngine.Tilemaps;
[CreateAssetMenu(fileName = "BiomeData", menuName = "Scriptable Objects/BiomeData")]
public class BiomeData : ScriptableObject
{
    public BiomeType biomeType;
    public CAType caType;

    public GoLConfig golConfig;
    public LeniaConfig leniaConfig;
    public ECAConfig ecaConfig;
    public bool isPCA;

    [Header("Visuals")]
    public Sprite backgroundSprite;
    public Sprite bombSprite;
    public GameObject explosionEffectPrefab;
    public TileBase chestTile;
    public TileBase trapTile;

    [Header("Audio")]
    public AudioClip bgMusic;   

    public RuleTile wallRuleTile;
}

