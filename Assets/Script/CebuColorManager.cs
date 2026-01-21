using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class CebuColorManager : MonoBehaviour
{
    [Header("Assign your Barangay GameObjects here")]
    public GameObject[] barangayObjects;

    [Header("Year Settings")]
    public int startYear = 2014;
    public int endYear = 2024;

    [Header("CSV Settings")]
    public string csvFileName = "BarangayRabiesData.csv"; // put this file in StreamingAssets

    [Header("UI References")]
    public Slider yearSlider;
    public Text yearLabel;
    public TMP_Text yearHandleLabel;
    public InfoPanelUI infoPanel;


    // [Header("3D Button Reference (Optional)")]
    // public PlayButton controlButton; // assign "button" root here in Inspector

    private Dictionary<string, int[]> barangayData = new Dictionary<string, int[]>();
    private int yearIndex = 0;
    private bool isPlaying = false;
    private string selectedBarangay = null;


    void Start()
    {
        LoadCSV();

        if (barangayData.Count == 0)
        {
            Debug.LogError("No barangay data found!");
            return;
        }

        // Setup slider
        if (yearSlider != null)
        {
            yearSlider.minValue = 0;
            yearSlider.maxValue = (endYear - startYear);
            yearSlider.wholeNumbers = true;
            yearSlider.onValueChanged.AddListener(SetYearFromSlider);
        }

        UpdateBarangayColors();
    }

    void LoadCSV()
    {
        string path = Path.Combine(Application.streamingAssetsPath, csvFileName);

        if (!File.Exists(path))
        {
            Debug.LogError("CSV not found at: " + path);
            return;
        }

        string[] lines = File.ReadAllLines(path);
        int yearCount = endYear - startYear + 1;

        // Start at i = 2 → skip blank row 1 and header row 2
        for (int i = 2; i < lines.Length; i++)
        {
            string[] row = lines[i].Split(',');
            if (row.Length < 2) continue;

            string barangayName = row[0].Trim();
            int[] yearlyData = new int[yearCount];

            for (int j = 0; j < yearCount; j++)
            {
                int val = 0;
                if (j + 1 < row.Length)
                    int.TryParse(row[j + 1], out val);
                yearlyData[j] = val;
            }

            barangayData[barangayName] = yearlyData;
        }

        Debug.Log("CSV loaded: " + barangayData.Count + " barangays");
    }

    void UpdateBarangayColors()
    {
        foreach (GameObject barangayObj in barangayObjects)
        {
            string name = barangayObj.name.Trim();

            if (!barangayData.ContainsKey(name))
            {
                Debug.LogWarning("No data for " + name);
                continue;
            }

            int cases = barangayData[name][yearIndex];
            Color color = GetColorBySeverity(cases);

            Renderer rend = barangayObj.GetComponent<Renderer>();
            if (rend != null) rend.material.color = color;
        }

        int year = startYear + yearIndex;
        if (yearLabel != null) yearLabel.text = "Year: " + year;
        if (yearHandleLabel != null) yearHandleLabel.text = year.ToString();

        // ADD THIS DEBUG
        Debug.Log($"UpdateBarangayColors - selectedBarangay: '{selectedBarangay}' | infoPanel null? {infoPanel == null}");

        // Update info panel depending on selection
        if (infoPanel != null)
        {
            if (selectedBarangay != null && barangayData.ContainsKey(selectedBarangay))
            {
                int cases = barangayData[selectedBarangay][yearIndex];
                Debug.Log($"Showing barangay: {selectedBarangay}, cases: {cases}");
                infoPanel.ShowBarangay(selectedBarangay, year, cases);
            }
            else if (barangayData.ContainsKey("TOTAL"))
            {
                int totalCases = barangayData["TOTAL"][yearIndex];
                Debug.Log($"Showing default - selectedBarangay was: '{selectedBarangay}'");
                infoPanel.ShowDefault(year, totalCases);
            }
            else
            {
                Debug.Log("Showing default - no TOTAL data");
                infoPanel.ShowDefault(year, 0);
            }
        }
    }



    Color GetColorBySeverity(int cases)
    {
        if (cases == 0) return HexToColor("#ffffffff");
        else if (cases <= 3) return HexToColor("#8eb4e3");
        else if (cases <= 6) return HexToColor("#558ed5");
        else if (cases <= 10) return HexToColor("#17375e");
        else return HexToColor("#10253f");
    }

    Color HexToColor(string hex)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString(hex, out color)) return color;
        return Color.white;
    }

    public void SetYearFromSlider(float value)
    {
        yearIndex = Mathf.RoundToInt(value);
        UpdateBarangayColors();
    }

    // This replaces UI Button → called by your 3D model
    // public void On3DButtonPressed()
    // {
    //     if (!isPlaying) StartCoroutine(PlayTimelapse());
    //     else isPlaying = false;
    // }
    // public PlayButton controlButton; // assign "button" root here in Inspector

    public void TogglePlay()
    {
        // if (controlButton != null)
        //     controlButton.PlayPressAnimation();

        if (!isPlaying) StartCoroutine(PlayTimelapse());
        else isPlaying = false;

        Debug.Log("TogglePlay() called. isPlaying = " + isPlaying);
    }

    IEnumerator PlayTimelapse()
    {
        isPlaying = true;

        while (isPlaying)
        {
            yearIndex++;
            if (yearIndex > (endYear - startYear))
                yearIndex = 0;

            if (yearSlider != null)
                yearSlider.value = yearIndex; // triggers SetYearFromSlider

            yield return new WaitForSeconds(1.5f);
        }
    }

    public void OnBarangayClicked(string barangayName)
    {
        // Debug.Log("Clicked on: " + barangayName);

        Debug.Log($"Clicked: '{barangayName}' | Exists in CSV: {barangayData.ContainsKey(barangayName)}");
    
        // Verify the barangay exists in data
        if (!barangayData.ContainsKey(barangayName))
        {
            Debug.LogWarning($"Barangay '{barangayName}' not found in CSV data!");
            return;
        }
        
        selectedBarangay = barangayName;

        // Force update to reflect the selection
        UpdateBarangayColors();

        // int year = startYear + yearIndex;
        // int cases = barangayData[barangayName][yearIndex];
        // infoPanel.ShowBarangay(barangayName, year, cases);

        // if (infoPanel != null && barangayData.ContainsKey(barangayName))
        // {
        //     int cases = barangayData[barangayName][yearIndex];
        //     infoPanel.ShowBarangay(barangayName, year, cases);
        // }
    }

    public void OnBarangayReleased()
    {
        selectedBarangay = null;

        // int year = startYear + yearIndex;
        // if (barangayData.ContainsKey("TOTAL"))
        // {
        //     int totalCases = barangayData["TOTAL"][yearIndex];
        //     infoPanel.ShowDefault(year, totalCases);
        // }
        // else 
        // {
        //     infoPanel.ShowDefault(year, 0);
        // }

        // Force update to show default
        UpdateBarangayColors();
    }

}
