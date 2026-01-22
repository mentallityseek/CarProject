using TMPro;
using UnityEngine;

abstract class Car : MonoBehaviour
{
    public Camera cameraToSave;
    public bool saveCamera = true;

    public Rigidbody _auto;

    protected abstract float _enginePower { get; }

    protected abstract float _carHealth { get; }

    public abstract float CurrentHealth { get; set; }

    protected abstract float _wheelMaxAngle { get; }

    protected virtual void WheelRotate(WheelCollider collider, Transform transform)
    {
        Vector3 position;
        Quaternion rotation;

        collider.GetWorldPose(out position, out rotation);

        transform.position = position;
        transform.rotation = rotation;
    }

    protected virtual void Drive()
    {

    }
    public virtual void TakeDamage(int Damage)
    {

    }

    public virtual void SpeedGrapgh_ToFixedUpdateVoid()
    {
        _auto = GetComponent<Rigidbody>();

        float currentSpeed = _auto.linearVelocity.magnitude * 3.6f;
    }

    public virtual void SaveCameraBeforeDestruction()
    {
        if (!saveCamera || cameraToSave == null) return;


        if (cameraToSave.transform.IsChildOf(transform))
        {

            cameraToSave.transform.SetParent(null, true);

            cameraToSave.gameObject.SetActive(true);

            Debug.Log($"Camera '{cameraToSave.gameObject.name}' saved from destruction.");
        }
    }
}
