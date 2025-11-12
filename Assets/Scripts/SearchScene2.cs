using UnityEngine;
using Vuforia;

public class OverlayOnDetect : MonoBehaviour
{
    public GameObject overlayObject;

    void Start()
    {
        var observer = GetComponent<ObserverBehaviour>();
        if (observer)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        if (overlayObject != null)
            overlayObject.SetActive(false);
    }

    void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            if (overlayObject != null)
                overlayObject.SetActive(true);
        }
        else
        {
            if (overlayObject != null)
                overlayObject.SetActive(false);
        }
    }
}
