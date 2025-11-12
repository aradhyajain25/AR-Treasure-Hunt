using UnityEngine;
using System.Collections;

public class InfoPanelAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public float animationDuration = 0.5f;
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    private Vector3 targetScale;
    
    void Start()
    {
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero; // Start invisible
    }
    
    public void ShowPanel()
    {
        StartCoroutine(AnimateIn());
    }
    
    public void HidePanel()
    {
        StartCoroutine(AnimateOut());
    }
    
    IEnumerator AnimateIn()
    {
        float elapsed = 0f;
        
        while (elapsed < animationDuration)
        {
            float t = elapsed / animationDuration;
            float curveValue = scaleCurve.Evaluate(t);
            
            transform.localScale = targetScale * curveValue;
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        transform.localScale = targetScale;
    }
    
    IEnumerator AnimateOut()
    {
        float elapsed = 0f;
        
        while (elapsed < animationDuration)
        {
            float t = elapsed / animationDuration;
            float curveValue = scaleCurve.Evaluate(1 - t);
            
            transform.localScale = targetScale * curveValue;
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        transform.localScale = Vector3.zero;
    }
}
