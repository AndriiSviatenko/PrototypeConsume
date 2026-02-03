using UnityEngine;

public class RotateComponent : IRotate, IPlayableComponent
{
    private readonly Transform _owner;
    private readonly Transform _cameraPivot;
    private RotateConfig _config;

    private float _currentCameraAngle;
    private Vector2 _lookInput;
    public bool IsStop { get; private set; }

    public RotateComponent(
        Transform owner,
        Transform cameraPivot)
    {
        _owner = owner;
        _cameraPivot = cameraPivot;
    }

    public void UpdateConfig(RotateConfig config)
    {
        _config = config;
    }

    public void Play() => IsStop = false;
    public void Stop() => IsStop = true;

    public void UpdateRotation(Vector3 lookInput, float delta)
    {
        if (IsStop) return;

        if (lookInput.magnitude < 0.01f) return;
        _lookInput = lookInput;

        RotateCamera();
        RotateOwner();
    }

    private void RotateCamera()
    {
        _currentCameraAngle -= _lookInput.y;
        _currentCameraAngle = Mathf.Clamp(_currentCameraAngle, _config.CameraMinAngle, _config.CameraMaxAngle);
        _cameraPivot.localRotation = Quaternion.Euler(_currentCameraAngle, 0f, 0f);
    }
    private void RotateOwner()
    {
        _owner.Rotate(Vector3.up * _lookInput.x);
    }
}