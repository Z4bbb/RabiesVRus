using TMPro;       // or UnityEngine.UI if using legacy Text
using UnityEngine;

public class RabiesYearDisplay : MonoBehaviour
{
    public TextMeshProUGUI totalCasesText; // Drag your text element here
    public float[] cityTotals;             // Fill or load this with city totals

    public void UpdateYearDisplay(float sliderValue)
    {
        int index = Mathf.RoundToInt(sliderValue);
        if (cityTotals == null || cityTotals.Length == 0) return;

        if (index < 0) index = 0;
        if (index >= cityTotals.Length) index = cityTotals.Length - 1;

        // Keep the label text, change only the number
        if (totalCasesText != null)
        {
            // Preserve the static part and only update the value
            totalCasesText.text = $"Dog/Cat Rabies Case: {cityTotals[index]}";
        }
    }
}
