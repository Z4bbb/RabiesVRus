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
        locationText.text = "Cebu City";
        yearText.text = "Year: " + year;
        caseText.text = "Animal Rabies Case: " + totalCases;
    }

    // Show barangay data
    public void ShowBarangay(string barangayName, int year, int cases)
    {
        locationText.text = "Barangay: " + barangayName;
        yearText.text = "Year: " + year;
        caseText.text = "Animal Rabies Case: " + cases;
    }
}
