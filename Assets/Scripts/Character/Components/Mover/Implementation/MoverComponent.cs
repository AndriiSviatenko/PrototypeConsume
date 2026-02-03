using UnityEngine;

public class MoverComponent : IMover, IPlayableComponent
{
    private const float MIN_GRAVITY = -1f;
    private const float MAX_GRAVITY = -9.81f;
    private Transform _transform;
    private CharacterController _characterController;
    private MoveConfig _config;

    public MoverComponent(Transform transform, CharacterController characterController)
    {
        _transform = transform;
        _characterController = characterController;
    }

    public void UpdateConfig(MoveConfig config)
    {
        _config = config;
    }

    public bool IsStop { get; private set; }
    public void Play() => IsStop = false;
    public void Stop() => IsStop = true;

    public void Move(Vector3 value, float delta)
    {
        if(IsStop) return;

        Debug.Log($"Move {value}");
        var moveDirection = _transform.TransformDirection(value);

        Vector3 velocity = moveDirection * _config.MoveSpeed;
        velocity.y = _characterController.isGrounded ? MIN_GRAVITY : MAX_GRAVITY;

        _characterController.Move(velocity * delta);
    }
}

