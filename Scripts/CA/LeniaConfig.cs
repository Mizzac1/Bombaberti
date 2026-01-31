using System;
using UnityEngine;
//[CreateAssetMenu(fileName = "LeniaConfig", menuName = "CA/LeniaConfig", order = 1)]
[Serializable]
public class LeniaConfig
{
    public float kernelRadius = 10f;
    public float mu = 0.15f; //Zentrum Wachstumsfunktion
    public float sigma = 0.018f; //Breite Wachstumsfunktion
    public float kernelShape = 1f; //Daempfung des Kernels (zb für Glockenform)
}
