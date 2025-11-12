using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Camera arCamera;
    
    void Start()
    {
        arCamera = Camera.main;
    }
    
    void LateUpdate()
    {
        if (arCamera != null)
        {
            // Make panel face the camera
            transform.LookAt(arCamera.transform);
            
            // Flip it 180 degrees (so text isn't backwards)
            transform.Rotate(0, 180, 0);
        }
    }
}
