using UnityEngine;
using Oculus.Interaction;
using TMPro;

public class BarangayHoverUI : MonoBehaviour
{
    private GameObject tooltip;
    private TextMeshProUGUI tooltipText;
    private CebuDataManager dataManager;
    private Camera mainCamera;

    private void Start()
    {
        dataManager = FindObjectOfType<CebuDataManager>();
        mainCamera = Camera.main;
    }

    public void OnHoverEnter()
    {
        if (tooltip != null) return;

        tooltip = Instantiate(Resources.Load<GameObject>("Tooltip"));
        tooltipText = tooltip.GetComponentInChildren<TextMeshProUGUI>();

        UpdateTooltip();
        tooltip.transform.position = transform.position + Vector3.up * 0.3f;
        tooltip.transform.LookAt(mainCamera.transform);
    }

    public void OnHoverExit()
    {
        if (tooltip != null)
            Destroy(tooltip);
    }

    public void UpdateTooltip()
    {
        if (tooltipText == null) return;

        string barangay = gameObject.name;
        int year = dataManager.currentYear;
        int cases = dataManager.GetCases(barangay, year);
        tooltipText.text = $"{barangay}\n🐕 Cases ({year}): {cases}";
    }

    private void Update()
    {
        if (tooltip != null)
        {
            tooltip.transform.LookAt(mainCamera.transform);
        }
    }
}
