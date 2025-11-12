using UnityEngine;
using Vuforia;
using UnityEngine.SceneManagement;  // For scene loading
using System.Collections;

public class CintholBox : MonoBehaviour
{
    public Material front;
    public Material back;
    public Material left;
    public Material right;
    public Material top;
    public Material bottom;

    public GameObject popupText1; // Reference to first popup text
    public GameObject popupText2; // Reference to second popup text
    public string nextSceneName;  // Name of the next scene to load

    void Start()
    {
        var observer = GetComponent<ObserverBehaviour>();
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;

        CreateOverlayCube();

        // Initially hide both popups
        if (popupText1 != null) popupText1.SetActive(false);
        if (popupText2 != null) popupText2.SetActive(false);
    }


    void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool tracked = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;
        foreach (Transform child in transform)
            child.gameObject.SetActive(tracked);

        if (tracked)
            StartCoroutine(ShowPopupsAndLoadScene());
        else
        {
            // When lost tracking hide both popups
            if (popupText1 != null) popupText1.SetActive(false);
            if (popupText2 != null) popupText2.SetActive(false);
            StopAllCoroutines();
        }
    }

    IEnumerator ShowPopupsAndLoadScene()
    {
        if (popupText1 != null) popupText1.SetActive(true);
        if (popupText2 != null) popupText2.SetActive(false);

        yield return new WaitForSeconds(5f);

        if (popupText1 != null) popupText1.SetActive(false);
        if (popupText2 != null) popupText2.SetActive(true);

        yield return new WaitForSeconds(5f);

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    void CreateOverlayCube()
    {
        float x = 12.5f; // 12.5 cm
        float y = 9.4f; // 9.4 cm
        float z = 4.8f; // 4.8 cm
        x += 1.25f;
        y += 0.94f;
        z += 0.48f;
        CreateFace("Front", new Vector3(0, 0, -z / 2), Quaternion.identity, front, x, y);
        CreateFace("Back", new Vector3(0, 0, z / 2), Quaternion.Euler(0, 180, 0), back, x, y);
        CreateFace("Left", new Vector3(-x / 2, 0, 0), Quaternion.Euler(0, 90, 0), left, z, y);
        CreateFace("Right", new Vector3(x / 2, 0, 0), Quaternion.Euler(0, -90, 0), right, z, y);
        CreateFace("Top", new Vector3(0, -y / 2, 0), Quaternion.Euler(-90, 0, 0), top, x, z);
        CreateFace("Bottom", new Vector3(0, y / 2, 0), Quaternion.Euler(90, 0, 0), bottom, x, z);
    }


    void CreateFace(string name, Vector3 localPos, Quaternion localRot, Material mat, float width, float height)
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        quad.transform.SetParent(transform, false);
        quad.transform.localPosition = localPos;
        quad.transform.localRotation = localRot;
        quad.transform.localScale = new Vector3(width, height, 1);
        quad.SetActive(false);

        if (mat != null)
            quad.GetComponent<Renderer>().material = mat;
    }
}
