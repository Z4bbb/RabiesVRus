using UnityEngine;
using TMPro;

public class InfoPanelUI : MonoBehaviour
{
    public TMP_Text locationText;
    public TMP_Text yearText;
    public TMP_Text caseText;

    // Default display
    public void ShowDefault(int year, int totalCases)
    {
        // locationText.text = "Cebu City";
        // yearText.text = "Year: " + year;
        // caseText.text = "Animal Rabies Case: " + totalCases;

        Debug.Log($"ShowDefault called: Year: {year}, Total: {totalCases}");
    
        if (locationText != null) locationText.text = "Cebu City";
        if (yearText != null) yearText.text = "Year: " + year;
        if (caseText != null) caseText.text = "Animal Rabies Case: " + totalCases;
    }

    // Show barangay data
    public void ShowBarangay(string barangayName, int year, int cases)
    {
        // locationText.text = "Barangay: " + barangayName;
        // yearText.text = "Year: " + year;
        // caseText.text = "Animal Rabies Case: " + cases;

        Debug.Log($"ShowBarangay called: {barangayName}, Year: {year}, Cases: {cases}");
        Debug.Log($"locationText null? {locationText == null}");
        Debug.Log($"yearText null? {yearText == null}");
        Debug.Log($"caseText null? {caseText == null}");
        
        if (locationText != null) locationText.text = "Barangay: " + barangayName;
        if (yearText != null) yearText.text = "Year: " + year;
        if (caseText != null) caseText.text = "Animal Rabies Case: " + cases;
    }
}
