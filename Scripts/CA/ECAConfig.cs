using System;
using UnityEngine;
//[CreateAssetMenu(fileName = "ECAConfig", menuName = "CA/ECAConfig", order = 3)]
[Serializable]
public class ECAConfig
{
    [Range(0, 255)]
    public int ruleNumber = 30;
}
