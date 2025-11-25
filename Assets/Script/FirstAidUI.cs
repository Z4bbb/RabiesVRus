using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FirstAidUI : MonoBehaviour
{
    public GameObject firstAidPanel;
    public Button firstAidButton;

    void Start()
    {
        Debug.Log("🔧 FirstAidUI Start() called");
        
        if (firstAidPanel != null)
        {
            firstAidPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("❌ firstAidPanel is NULL - assign in Inspector!");
        }

        // Setup button listener for VR controller input
        if (firstAidButton != null)
        {
            firstAidButton.onClick.AddListener(GoToBathroomScene);
            Debug.Log("🔧 VR Button listener added");
        }
        else
        {
            Debug.LogError("❌ firstAidButton is NULL - assign in Inspector!");
        }
    }

    public void ShowFirstAidPanel()
    {
        Debug.Log("🩹 ShowFirstAidPanel() called");
        
        if (firstAidPanel != null)
        {
            firstAidPanel.SetActive(true);
            Debug.Log("✅ First Aid Panel activated - Ready for VR input");
        }
        else
        {
            Debug.LogError("❌ firstAidPanel is still null!");
        }
    }

    public void GoToBathroomScene()
    {
        Debug.Log("🚀 VR Button Clicked - Loading bathroom scene...");
        
        string sceneName = "BRP Sample Scene 1";
        
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"❌ Scene '{sceneName}' not found in build settings!");
        }
    }
}