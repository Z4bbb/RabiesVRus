using TMPro;
using UnityEngine;

public class TooltipUIScript : MonoBehaviour
{
    public TextMeshProUGUI infoText;
    public Camera mainCamera;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        Hide();
    }

    void LateUpdate()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera && gameObject.activeSelf)
        {
            transform.LookAt(mainCamera.transform);
            transform.Rotate(0, 180, 0);
        }
    }

    public void Show(string barangay, int cases, int year, Vector3 worldPos)
    {
        transform.position = worldPos;

        if (infoText != null)
            infoText.text = $"{barangay}\nCases ({year}): {cases}";
        else
            Debug.LogWarning("TooltipUIScript: infoText is not assigned.");

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
