using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class UILineGraph : MonoBehaviour
{
    [Header("Graph Settings")]
    public RectTransform graphContainer;
    public Sprite dotSprite;
    public Color pointColor = Color.red;
    public Color lineColor = Color.red;
    public float pointSize = 10f;
    public float lineThickness = 3f;

    [Header("Data")]
    public float[] rabiesCases;    // Rabies case data
    public string[] years;         // Corresponding years for each point
    public Vector2[] labelOffsets; // Per-year custom label offsets

    private List<GameObject> points = new List<GameObject>();
    private List<GameObject> lines = new List<GameObject>();
    private List<GameObject> labels = new List<GameObject>();

    // Called from slider (float)
    public void UpdateGraph(float sliderValue)
    {
        int currentIndex = Mathf.RoundToInt(sliderValue);
        UpdateGraph(currentIndex);
    }

    // Core graph update using int index
    public void UpdateGraph(int currentIndex)
    {
        if (rabiesCases == null || rabiesCases.Length == 0) return;
        if (currentIndex < 0) currentIndex = 0;
        if (currentIndex >= rabiesCases.Length) currentIndex = rabiesCases.Length - 1;

        // Clear previous graph elements
        foreach (var p in points) Destroy(p);
        foreach (var l in lines) Destroy(l);
        foreach (var lbl in labels) Destroy(lbl);
        points.Clear();
        lines.Clear();
        labels.Clear();

        float graphHeight = graphContainer.sizeDelta.y;
        float graphWidth = graphContainer.sizeDelta.x;
        float xSpacing = graphWidth / (rabiesCases.Length - 1);
        float yMax = Mathf.Max(rabiesCases);

        GameObject lastPoint = null;

        for (int i = 0; i <= currentIndex; i++)
        {
            float xPosition = i * xSpacing;
            float yPosition = (rabiesCases[i] / yMax) * graphHeight;
            Vector2 pointPosition = new Vector2(xPosition, yPosition);

            // Create point
            GameObject point = CreatePoint(pointPosition);
            points.Add(point);

            // Draw connecting line
            if (lastPoint != null)
            {
                GameObject line = CreateLine(
                    lastPoint.GetComponent<RectTransform>().anchoredPosition,
                    point.GetComponent<RectTransform>().anchoredPosition
                );
                lines.Add(line);
            }

            // Determine offset for this label
            Vector2 customOffset = Vector2.zero;
            if (labelOffsets != null && i < labelOffsets.Length)
            {
                customOffset = labelOffsets[i];
            }
            else
            {
                // Default offset below point
                float defaultY = -Mathf.Clamp(pointSize * 1.5f, 5f, graphContainer.sizeDelta.y * 0.05f);
                customOffset = new Vector2(0, defaultY);
            }

            // Create label with offset
            string yearLabel = (years != null && i < years.Length) ? years[i] : i.ToString();
            GameObject label = CreateLabel(yearLabel, pointPosition + customOffset);
            labels.Add(label);

            lastPoint = point;
        }

        // Bring all labels to the front
        foreach (var lbl in labels)
        {
            lbl.transform.SetAsLastSibling();
        }
    }

    private GameObject CreatePoint(Vector2 anchoredPosition)
    {
        GameObject obj = new GameObject("Point", typeof(Image));
        obj.transform.SetParent(graphContainer, false);
        Image img = obj.GetComponent<Image>();
        img.sprite = dotSprite;
        img.color = pointColor;

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = new Vector2(pointSize, pointSize);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;

        return obj;
    }

    private GameObject CreateLine(Vector2 start, Vector2 end)
    {
        GameObject obj = new GameObject("Line", typeof(Image));
        obj.transform.SetParent(graphContainer, false);
        Image img = obj.GetComponent<Image>();
        img.color = lineColor;

        RectTransform rt = obj.GetComponent<RectTransform>();
        Vector2 dir = (end - start).normalized;
        float distance = Vector2.Distance(start, end);

        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.sizeDelta = new Vector2(distance, lineThickness);
        rt.anchoredPosition = start + dir * distance * 0.5f;
        rt.localEulerAngles = new Vector3(0, 0,
            Mathf.Atan2(end.y - start.y, end.x - start.x) * Mathf.Rad2Deg);

        return obj;
    }

    private GameObject CreateLabel(string text, Vector2 anchoredPosition)
    {
        GameObject labelObj = new GameObject("YearLabel", typeof(TextMeshProUGUI));
        labelObj.transform.SetParent(graphContainer, false);

        TextMeshProUGUI tmp = labelObj.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 14;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.black;

        RectTransform rt = tmp.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = new Vector2(50, 20);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;

        return labelObj;
    }
}
