using UnityEngine;

public class DontDestroyOnLoad : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] public Camera cameraToSave;
    [SerializeField] public bool saveCamera = true;

    void SaveCameraBeforeDestruction()
    {
        if (!saveCamera || cameraToSave == null) return;

        
        if (cameraToSave.transform.IsChildOf(transform))
        {
            
            cameraToSave.transform.SetParent(null, true);

            cameraToSave.gameObject.SetActive(true);

            Debug.Log($"Camera '{cameraToSave.gameObject.name}' saved from destruction.");
        }
    }
    public void Start()
    {
        SaveCameraBeforeDestruction();
    }
}
