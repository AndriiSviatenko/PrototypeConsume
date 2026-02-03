using UnityEngine;

public class CharacterContext : MonoBehaviour
{
    [field: SerializeField] public CharacterType CharacterType { get; set; }
    [field: SerializeField] public GameObject View { get; set; }
    [field: SerializeField] public CapsuleCollider Collider { get; set; }
    [field: SerializeField] public MoveConfig MoveConfig { get; set; }
    [field: SerializeField] public RotateConfig RotateConfig { get; set; }
    [field: SerializeField] public ColliderConfig ColliderConfig { get; set; }

}
