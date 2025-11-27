using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        // Find ALL camera rigs, including those in DontDestroyOnLoad
        GameObject[] allRigs = GameObject.FindObjectsOfType<GameObject>();
        
        foreach (GameObject obj in allRigs)
        {
            if (obj.name.Contains("Camera Rig"))
            {
                Debug.Log($"Destroying camera rig: {obj.name}");
                Destroy(obj);
            }
        }
        
        // Small delay to ensure destruction completes
        StartCoroutine(LoadSceneAfterCleanup(sceneName));
    }
    
    System.Collections.IEnumerator LoadSceneAfterCleanup(string sceneName)
    {
        yield return new WaitForEndOfFrame();
        SceneManager.LoadScene(sceneName);
    }
}