using System;
using UnityEngine;
//[CreateAssetMenu(fileName = "PCAConfig", menuName = "CA/PCAConfig", order = 4)]
[Serializable]
public class PCAConfig
{
    [Range(0f, 1f)]
    public float chestProb = 0.01f;
    [Range(0f, 1f)]
    public float trapProb = 0.02f;

    [Header("Glitched Biome")]
    [Tooltip("Die Wahrscheinlichkeit, dass die Zelle ihre Regel nicht anwendet")]
    [Range(0f, 1f)]
    public float glitchedProb = 0.01f;
}
