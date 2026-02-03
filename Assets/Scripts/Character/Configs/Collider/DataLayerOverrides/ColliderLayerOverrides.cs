using System;
using UnityEngine;

[Serializable]
public class ColliderLayerOverrides
{
    public int OverridePriority;
    public LayerMask IncludeLayers;
    public LayerMask ExcludeLayers;
}
