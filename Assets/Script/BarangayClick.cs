using UnityEngine;

public class BarangayClick : MonoBehaviour
{
    private CebuColorManager colorManager;

    void Start()
    {
        colorManager = FindObjectOfType<CebuColorManager>();

        // Debug logging
        Debug.Log($"BarangayClick on '{gameObject.name}' - colorManager found: {colorManager != null}");

        // Check for collider
        Collider col = GetComponent<Collider>();
        Debug.Log($"'{gameObject.name}' has collider: {col != null}");
        if (col != null)
        {
            Debug.Log($"'{gameObject.name}' collider enabled: {col.enabled}, isTrigger: {col.isTrigger}");
        }
    }

    // ✅ Works in Editor (mouse click)
    void OnMouseDown()
    {
        Debug.Log($"OnMouseDown fired on '{gameObject.name}'");
        if (colorManager != null)
            colorManager.OnBarangayClicked(gameObject.name);
        else
            Debug.LogError($"colorManager is NULL on '{gameObject.name}'");
    }
    void OnMouseUp()
    {
        Debug.Log($"OnMouseUp fired on '{gameObject.name}'");
        if (colorManager != null)
            colorManager.OnBarangayReleased();
    }

    // ✅ Works in VR (Meta Quest or Simulator)
    public void OnClicked()
    {
        Debug.Log($"OnClicked (VR) fired on '{gameObject.name}'");
        if (colorManager != null)
            colorManager.OnBarangayClicked(gameObject.name);
        else
            Debug.LogError($"colorManager is NULL on '{gameObject.name}'");
    }
    public void OnUnclicked()
    {
        Debug.Log($"OnUnclicked (VR) fired on '{gameObject.name}'");
        if (colorManager != null)
            colorManager.OnBarangayReleased();
    }
}
