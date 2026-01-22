using UnityEngine;
using UnityEngine.Diagnostics;

public class ObjectDoDamage : MonoBehaviour
{
    [Header("Damage field")]
    [SerializeField] private int Damage;


    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<VehicleRotateScript>())
        {
            other.GetComponent<VehicleRotateScript>().TakeDamage(Damage);
        }
    }
}
