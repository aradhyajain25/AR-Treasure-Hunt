using UnityEngine;

public class CubeFaceCreation : MonoBehaviour
{
    public Material front;
    public Material back;
    public Material left;
    public Material right;
    public Material top;
    public Material bottom;

    void Start()
    {
        float x = 0.125f; // 12.5 cm
        float y = 0.094f; // 9.4 cm
        float z = 0.048f; // 4.8 cm
        // float x = 12.5f, y = 9.4f, z = 4.8f;
        // float x = 1f, y = 1f, z = 1f;

        // Create one quad for each side
        CreateFace("Front", new Vector3(0, 0, z / 2), Quaternion.identity, front, x, y);
        CreateFace("Back", new Vector3(0, 0, -z / 2), Quaternion.Euler(0, 180, 0), back, x, y);
        CreateFace("Left", new Vector3(-x / 2, 0, 0), Quaternion.Euler(0, 90, 0), left, z, y);
        CreateFace("Right", new Vector3(x / 2, 0, 0), Quaternion.Euler(0, -90, 0), right, z, y);
        CreateFace("Top", new Vector3(0, y / 2, 0), Quaternion.Euler(-90, 0, 0), top, x, z);
        CreateFace("Bottom", new Vector3(0, -y / 2, 0), Quaternion.Euler(90, 0, 0), bottom, x, z);
    }

    void CreateFace(string name, Vector3 localPos, Quaternion localRot, Material mat, float width, float height)
    {
        // Create a single outward-facing quad
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        quad.transform.SetParent(transform, false);
        quad.transform.localPosition = localPos;
        quad.transform.localRotation = localRot;
        quad.transform.localScale = new Vector3(width, height, 1);

        if (mat != null)
            quad.GetComponent<Renderer>().material = mat;
    }
}
