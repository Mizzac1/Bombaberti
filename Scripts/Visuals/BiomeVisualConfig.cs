using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;


[System.Serializable]
public class BiomeVisualConfig
{
    public BiomeType biomeType;
    public TileBase backgroundTile;
    public TileBase chestSprite;
    public TileBase trapSprite;

    [System.NonSerialized]
    public Dictionary<int, TileBase> wallSprites;
}
