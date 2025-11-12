using UnityEngine;

public class AnimatedRing : MonoBehaviour
{
    [Header("Rotation Settings - All 3 Axes")]
    public float rotationSpeedX = 30f;
    public float rotationSpeedY = 50f;
    public float rotationSpeedZ = 40f;
    
    [Header("Pulse Effect")]
    public bool enablePulse = true;
    public float pulseSpeed = 2f;
    public float pulseMinScale = 0.9f;
    public float pulseMaxScale = 1.1f;
    
    [Header("Color Animation")]
    public bool enableColorCycle = true;
    public float colorCycleSpeed = 2f; // Speed of color change
    
    [Header("Color Scheme")]
    public Color[] colorPalette = new Color[]
    {
        Color.cyan,              // Bright cyan
        Color.blue,              // Blue
        new Color(1, 0, 1),      // Magenta
        Color.red,               // Red
        new Color(1, 0.5f, 0),   // Orange
        Color.yellow,            // Yellow
        Color.green              // Green
    };
    
    [Header("Emission Pulse")]
    public bool pulseEmission = true;
    public float minEmissionIntensity = 1f;
    public float maxEmissionIntensity = 3f;
    
    private Vector3 baseScale;
    private Renderer ringRenderer;
    private Material ringMaterial;
    
    void Start()
    {
        baseScale = transform.localScale;
        ringRenderer = GetComponent<Renderer>();
        
        if (ringRenderer != null)
        {
            ringMaterial = new Material(ringRenderer.material);
            ringRenderer.material = ringMaterial;
            
            Debug.Log($"✅ Ring material created with shader: {ringMaterial.shader.name}");
        }
        else
        {
            Debug.LogError("❌ No Renderer found on ring!");
        }
    }
    
    void Update()
    {
        // ===== ROTATION ON ALL 3 AXES =====
        float rotX = rotationSpeedX * Time.deltaTime;
        float rotY = rotationSpeedY * Time.deltaTime;
        float rotZ = rotationSpeedZ * Time.deltaTime;
        
        transform.Rotate(rotX, rotY, rotZ, Space.Self);
        
        // ===== PULSE SCALE =====
        if (enablePulse)
        {
            float pulseValue = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
            float scaleFactor = Mathf.Lerp(pulseMinScale, pulseMaxScale, pulseValue);
            transform.localScale = baseScale * scaleFactor;
        }
        
        // ===== COLOR ANIMATION =====
        if (enableColorCycle && ringMaterial != null)
        {
            Color animatedColor = GetCycleColor();
            
            // Add emission intensity pulse
            if (pulseEmission)
            {
                float emissionValue = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
                float emissionIntensity = Mathf.Lerp(minEmissionIntensity, maxEmissionIntensity, emissionValue);
                animatedColor *= emissionIntensity;
            }
            
            ringMaterial.color = animatedColor;
        }
    }
    
    // Get color from palette cycling smoothly
    private Color GetCycleColor()
    {
        // Cycle through colors based on time
        float cycleTime = Time.time * colorCycleSpeed;
        
        // Get position in the palette (loops between 0 and colorPalette.Length)
        float palettePosition = Mathf.Repeat(cycleTime, colorPalette.Length);
        
        // Which two colors to blend between
        int currentColorIndex = (int)palettePosition;
        int nextColorIndex = (currentColorIndex + 1) % colorPalette.Length;
        
        // Blend factor between the two colors
        float blendFactor = palettePosition - currentColorIndex;
        
        // Smoothly interpolate between colors
        Color currentColor = colorPalette[currentColorIndex];
        Color nextColor = colorPalette[nextColorIndex];
        
        return Color.Lerp(currentColor, nextColor, blendFactor);
    }
}
