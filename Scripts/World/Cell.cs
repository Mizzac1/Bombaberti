using UnityEngine;

public struct Cell
{
    public BiomeType biomeType;
    public CAType caType;
    public CellState cellState;
    public float continousState;
}

public enum BiomeType
{
    BUW,
    TV,
    Cave,
    Abyss,
    Glitched,
    Space,
    Marshmallow,
    Hell,
    Ruins,
    Christmas
}
public enum CAType
{
    None,
    GoL,
    Lenia,
    ECA,
}

public enum CellState
{
    Alive,
    Dead,
    Chest,
    Trap
}
