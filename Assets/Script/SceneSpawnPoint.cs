using UnityEngine;
using System.Collections;
using UnityEngine.XR;

public class SceneSpawnPoint : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(ForceRigPosition());
    }

    IEnumerator ForceRigPosition()
    {
        yield return new WaitForSeconds(0.5f);
        
        // Recenter the XR tracking origin
        InputTracking.Recenter();
        
        yield return new WaitForSeconds(0.1f);
        
        GameObject rig = GameObject.Find("[BuildingBlock] Camera Rig");
        
        if (rig != null)
        {
            rig.transform.position = new Vector3(5f, 1.83f, 5.6f);
            rig.transform.rotation = Quaternion.identity;
            
            Debug.Log($"✔ Rig positioned and XR recentered");
        }
    }
}