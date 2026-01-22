using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor.ShaderGraph;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

abstract class Cam : MonoBehaviour
{
    public Transform _cameraTransform;
    public Rigidbody _auto;
    public Camera _mainCamera;


    protected float _rotationX;
    protected float _rotationY;

    public abstract float MouseSensitivity { get; set; }


    protected virtual float _normalFov { get; }

    protected virtual float _mediumFov { get; }
    protected virtual float _highSpeedFov { get; }

    protected float _targetFov;
    protected float _currentSpeed;
    protected float fovChangeSpeed = 5f;


    protected float GetSpeed()
    {
        float currentSpeed = _auto.linearVelocity.magnitude * 3.6f;
        return currentSpeed;
    }

    protected virtual void CameraRotate()
    {
        float MouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime;
        float MouseY = Input.GetAxis("Mouse Y") * MouseSensitivity * Time.deltaTime;

        _rotationX -= MouseY;

        _rotationX = Mathf.Clamp(_rotationX, -50f, 50f);

        _cameraTransform.localRotation = Quaternion.Euler(_rotationX, 0, 0).normalized;

        transform.Rotate(Vector3.up * MouseX);

    }

    
    protected virtual void FovScale()
    {
        _currentSpeed = GetSpeed();

        if (_currentSpeed > 35f)
        {
            _targetFov = _mediumFov;
        }
        else if (_currentSpeed > 50f)
        {
            _targetFov = _highSpeedFov;
        }
        else
        {
            _targetFov = _normalFov;
        }

        _mainCamera.fieldOfView = Mathf.Lerp(_mainCamera.fieldOfView, _targetFov, Time.deltaTime * fovChangeSpeed);
    }

}
