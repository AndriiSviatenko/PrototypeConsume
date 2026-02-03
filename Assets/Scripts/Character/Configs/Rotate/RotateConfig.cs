using UnityEngine;

[CreateAssetMenu(fileName = "RotateSettings", menuName = "SO/Configs/RotateSettings", order = 0)]
public class RotateConfig : ScriptableObject
{
    public float RotationSpeed;
    public float CameraSensitivitySpeed;
    public float CameraMinAngle;
    public float CameraMaxAngle;
}
