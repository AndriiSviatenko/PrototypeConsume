using UnityEngine;

[CreateAssetMenu(fileName = "ColliderSettings", menuName = "SO/Configs/ColliderSettings", order = 0)]
public class ColliderConfig : ScriptableObject
{
    public bool IsTrigger;
    public bool ProvidesContacts;
    public PhysicMaterial Material;
    public Vector3 Center;
    public float Radius;
    public float Height;
    public ColliderDirection Direction;
    public ColliderLayerOverrides LayerOverrides;
}
