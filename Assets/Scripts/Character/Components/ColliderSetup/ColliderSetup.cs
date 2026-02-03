using UnityEngine;

public class ColliderSetup : IComponent
{
    private readonly CapsuleCollider _capsuleCollider;
    private readonly CharacterController _characterController;

    public ColliderSetup(CapsuleCollider capsuleCollider, CharacterController characterController)
    {
        _capsuleCollider = capsuleCollider;
        _characterController = characterController;
    }

    public void Apply(ColliderConfig config)
    {
        if (config == null)
        {
            Debug.LogError("ColliderConfig is null");
            return;
        }

        ApplyToCapsuleCollider(config);
        SyncCharacterController();
    }

    private void ApplyToCapsuleCollider(ColliderConfig config)
    {
        _capsuleCollider.isTrigger = config.IsTrigger;
        _capsuleCollider.providesContacts = config.ProvidesContacts;
        _capsuleCollider.material = config.Material;
        _capsuleCollider.center = config.Center;
        _capsuleCollider.radius = config.Radius;
        _capsuleCollider.height = config.Height;
        _capsuleCollider.direction = (int)config.Direction;
        _capsuleCollider.layerOverridePriority = config.LayerOverrides.OverridePriority;
        _capsuleCollider.includeLayers = config.LayerOverrides.IncludeLayers;
        _capsuleCollider.excludeLayers = config.LayerOverrides.ExcludeLayers;
    }

    private void SyncCharacterController()
    {
        _characterController.center = _capsuleCollider.center;
        _characterController.radius = _capsuleCollider.radius;
        _characterController.height = _capsuleCollider.height;
    }
}