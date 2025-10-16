using UnityEngine;

public class SimpleBarangayHover : MonoBehaviour
{
    [Header("VR Settings")]
    public Camera playerCamera;         // CenterEyeAnchor
    public float rayDistance = 50f;
    public string targetTag = "Barangay";

    [Header("Tooltip Settings")]
    public Vector3 tooltipOffset = new Vector3(0, 0.2f, 0); // offset above hit point
    public GameObject tooltipPrefab;    // Drag your world-space tooltip prefab

    private GameObject currentTooltip;
    private Transform lastHitBarangay;

    void Start()
    {
        if (playerCamera == null)
        {
            var eye = GameObject.Find("CenterEyeAnchor");
            if (eye != null)
                playerCamera = eye.GetComponent<Camera>();
            else
                playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogError("❌ No player camera assigned or found!");
        }

        if (tooltipPrefab == null)
        {
            Debug.LogError("❌ Tooltip prefab not assigned!");
        }
        else
        {
            // instantiate but hide initially
            currentTooltip = Instantiate(tooltipPrefab);
            currentTooltip.SetActive(false);
        }
    }

    void Update()
    {
        if (playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance) && hit.collider.CompareTag(targetTag))
        {
            Transform barangay = hit.collider.transform;

            // Only update if hitting a new barangay
            if (barangay != lastHitBarangay)
            {
                lastHitBarangay = barangay;

                if (currentTooltip != null)
                {
                    currentTooltip.SetActive(true);
                    currentTooltip.transform.position = hit.point + tooltipOffset;

                    // Optionally: update text if your prefab has a TextMeshPro component
                    var tmp = currentTooltip.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                    if (tmp != null)
                        tmp.text = $"{barangay.name}\nCases: 0"; // replace 0 with actual data

                    Debug.Log($"🟩 Tooltip shown for {barangay.name}");
                }
            }
            else
            {
                // Keep tooltip at the current hit point
                if (currentTooltip != null)
                    currentTooltip.transform.position = hit.point + tooltipOffset;
            }
        }
        else
        {
            // Hide tooltip when not looking at a barangay
            if (currentTooltip != null)
                currentTooltip.SetActive(false);

            lastHitBarangay = null;
        }

        // Always face camera
        if (currentTooltip != null && currentTooltip.activeSelf)
        {
            currentTooltip.transform.LookAt(playerCamera.transform);
            currentTooltip.transform.Rotate(0, 180, 0);
        }
    }
}
