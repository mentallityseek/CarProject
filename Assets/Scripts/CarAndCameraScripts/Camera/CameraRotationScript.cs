using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor.ShaderGraph;
using UnityEngine;

class CameraRotationScript : Cam
{
    [Header("Mouse Sensivity")]

    [Range(50f, 200f)]
    [SerializeField] private float mouseSensitivity = 50f;

    [Header("Fov Settings")]

    protected override float _normalFov { get { return 60f; } }
    protected override float _mediumFov { get { return 65f; } }
    protected override float _highSpeedFov { get { return 70f; } }


    void Update()
    {
        CameraRotate();
        GetSpeed();
        FovScale();
    }

    protected override void CameraRotate()
    {
        base.CameraRotate();
    }

    public override float MouseSensitivity
    {
        get => mouseSensitivity;
        set => mouseSensitivity = value;
    }

}
