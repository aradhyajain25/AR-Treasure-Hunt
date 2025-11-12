using UnityEngine;
using Vuforia;

public class ShowLionOnImageTarget : MonoBehaviour
{
    public GameObject lionModel; // Drag your Seated Lion here in Inspector

    void Start()
    {
        if (lionModel != null)
            lionModel.SetActive(false); // Hide at start

        var observer = GetComponent<ObserverBehaviour>();
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool tracked = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;
        if (lionModel != null)
            lionModel.SetActive(tracked);
    }
}
