using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentXRRig : MonoBehaviour
{
    private static PersistentXRRig instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject spawn = GameObject.Find("PlayerSpawnPoint");
        if (spawn != null)
        {
            transform.position = spawn.transform.position;    // Align with floor
            transform.rotation = spawn.transform.rotation;    // Face correct direction

            Transform trackingSpace = transform.Find("TrackingSpace");
            if (trackingSpace != null)
            {
                trackingSpace.localPosition = Vector3.zero;    // Reset offsets
                trackingSpace.localRotation = Quaternion.identity;
            }

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;   // Prevent gravity from pulling while moving
            }
        }
        else
        {
            Debug.LogWarning($"No SpawnPoint found in scene: {scene.name}");
        }
    }


    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
