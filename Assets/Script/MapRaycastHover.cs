using UnityEngine;

public class MapRaycastHover : MonoBehaviour
{
    public Camera playerCamera;
    public TooltipUIScript tooltip;
    public float distanceFromHit = 0.05f;
    public float heightOffset = 0.02f;

    private Transform currentBarangay;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = GameObject.Find("CenterEyeAnchor")?.GetComponent<Camera>() ?? Camera.main;

        if (tooltip == null)
            tooltip = FindObjectOfType<TooltipUIScript>();
    }

    void Update()
    {
        if (playerCamera == null)
            return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            var barangay = GetBarangayRootFromHit(hit.collider.transform);

            if (barangay != currentBarangay)
            {
                currentBarangay = barangay;
                ShowTooltip(barangay, hit);
            }
        }
        else
        {
            if (currentBarangay != null)
            {
                currentBarangay = null;
                if (tooltip != null)
                    tooltip.Hide();
            }
        }
    }

    Transform GetBarangayRootFromHit(Transform hitTransform)
    {
        // No CebuColorManager usage — return the hit transform (caller may be a child collider).
        // If you have a specific marker/component on the barangay root, replace this traversal.
        return hitTransform;
    }

    void ShowTooltip(Transform barangay, RaycastHit hit)
    {
        if (tooltip == null)
            return;

        string name = barangay != null ? barangay.name.Trim() : "Unknown";

        // Without a color manager, show defaults (no year/cases).
        Vector3 worldPos = hit.point + hit.normal * distanceFromHit + Vector3.up * heightOffset;
        tooltip.Show(name, 0, 0, worldPos);
    }
}
