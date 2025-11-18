using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FirstAidUI : MonoBehaviour
{
    public GameObject firstAidPanel;
    public Button firstAidButton;

    [Header("Keyboard Testing")]
    public KeyCode useFirstAidKey = KeyCode.F; // F for First Aid
    public KeyCode debugKey = KeyCode.T; // T for Test
    public KeyCode alternativeKey = KeyCode.Space; // Space as backup

    void Start()
    {
        Debug.Log("🔧 FirstAidUI Start() called - Script is running!");
        Debug.Log("🔧 Controls: F = Use First Aid, T = Debug Test, Space = Alternative");
        
        if (firstAidPanel != null)
        {
            firstAidPanel.SetActive(false);
            Debug.Log("🔧 Panel reference found and hidden");
        }
        else
        {
            Debug.LogError("❌ firstAidPanel is NULL - assign in Inspector!");
        }

        if (firstAidButton != null)
        {
            firstAidButton.onClick.AddListener(GoToBathroomScene);
            Debug.Log("🔧 Button listener added");
        }
        else
        {
            Debug.LogWarning("⚠️ firstAidButton is NULL");
        }
    }

    void Update()
    {
        // Test if Update is running
        if (Input.anyKeyDown)
        {
            Debug.Log($"🔧 Key pressed: {Input.inputString}");
        }

        // Debug key check - T for Test
        if (Input.GetKeyDown(debugKey))
        {
            Debug.Log("🎯 DEBUG KEY T PRESSED - Loading bathroom scene!");
            GoToBathroomScene();
        }

        // Normal key check - F for First Aid
        if (firstAidPanel != null && firstAidPanel.activeInHierarchy)
        {
            if (Input.GetKeyDown(useFirstAidKey) || Input.GetKeyDown(alternativeKey))
            {
                Debug.Log("🎯 F KEY or SPACE PRESSED - Using first aid kit");
                GoToBathroomScene();
            }
        }
    }

    public void ShowFirstAidPanel()
    {
        Debug.Log("🩹 ShowFirstAidPanel() called");
        Debug.Log("🎮 Controls: Press F or Space to use first aid kit, T to debug");
        
        if (firstAidPanel != null)
        {
            firstAidPanel.SetActive(true);
            Debug.Log("✅ Panel is now active");
        }
        else
        {
            Debug.LogError("❌ Panel is still null!");
        }
    }

    public void GoToBathroomScene()
    {
        Debug.Log("🚀 GoToBathroomScene() method called!");
        
        string sceneName = "BRP Sample Scene 1";
        Debug.Log($"🔧 Attempting to load scene: {sceneName}");
        
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.Log("✅ Scene found in build settings - LOADING...");
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"❌ Scene '{sceneName}' NOT in build settings!");
            
            // List all available scenes
            Debug.Log("Available scenes in build:");
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
                string scene = System.IO.Path.GetFileNameWithoutExtension(scenePath);
                Debug.Log($"   {i}: {scene}");
            }
        }
    }
}