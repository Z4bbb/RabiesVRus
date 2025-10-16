using UnityEngine;

public class BarangayClick : MonoBehaviour
{
    private CebuColorManager colorManager;

    void Start()
    {
        colorManager = FindObjectOfType<CebuColorManager>();
    }

    // ✅ Works in Editor (mouse click)
    void OnMouseDown()
    {
        if (colorManager != null)
            colorManager.OnBarangayClicked(gameObject.name);
    }
    void OnMouseUp()
    {
        if (colorManager != null)
            colorManager.OnBarangayReleased();
    }

    // ✅ Works in VR (Meta Quest or Simulator)
    public void OnClicked()
    {
        if (colorManager != null)
            colorManager.OnBarangayClicked(gameObject.name);
    }
    public void OnUnclicked()
    {
        if (colorManager != null)
            colorManager.OnBarangayReleased();
    }
}
