using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class CebuDataManager : MonoBehaviour
{
    public static CebuDataManager Instance { get; private set; }
    public int currentYear = 2014;
    private Dictionary<string, Dictionary<int, int>> barangayData = new();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        LoadCSV();
    }

    void LoadCSV()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "BarangayRabiesData.csv");

        if (!File.Exists(filePath))
        {
            Debug.LogError($"❌ CSV file not found at {filePath}");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        // Expected format: BarangayName,Year,Cases
        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(',');
            if (parts.Length < 3) continue;

            string barangayName = parts[0].Trim();
            int year = int.Parse(parts[1].Trim());
            int cases = int.Parse(parts[2].Trim());

            if (!barangayData.ContainsKey(barangayName))
                barangayData[barangayName] = new Dictionary<int, int>();

            barangayData[barangayName][year] = cases;
        }

        Debug.Log($"✅ Loaded {barangayData.Count} barangays from CSV.");
    }

    public int GetCases(string barangayName, int year)
    {
        if (barangayData.TryGetValue(barangayName, out var yearData))
        {
            if (yearData.TryGetValue(year, out int cases))
                return cases;
        }

        return 0; // default if not found
    }

    // Optional: update year from slider
    public void UpdateYear(int newYear)
    {
        currentYear = newYear;
        Debug.Log($"📅 Year updated to {newYear}");
    }
}
