using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR;

public class SpawnPlayerOnLoad : MonoBehaviour
{
    [Header("OVRCameraRig root (this object)")]
    public Transform ovrCameraRigRoot;

    [Header("TrackingSpace child of OVRCameraRig")]
    public Transform trackingSpace;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(MoveRigToSpawnNextFrame(scene));
    }

    private IEnumerator MoveRigToSpawnNextFrame(Scene scene)
    {
        yield return null;

        GameObject spawn = GameObject.Find("PlayerSpawnPoint");
        if (spawn != null && ovrCameraRigRoot != null && trackingSpace != null)
        {
            Transform centerEye = trackingSpace.Find("CenterEyeAnchor");
            if (centerEye != null)
            {
                // 1️⃣ Reset TrackingSpace first to get clean offset
                trackingSpace.localPosition = Vector3.zero;
                trackingSpace.localRotation = Quaternion.identity;

                // 2️⃣ Wait another frame for tracking to update
                yield return null;

                // 3️⃣ Calculate offset using only X/Z (ignore Y from headset height)
                Vector3 offset = centerEye.position - ovrCameraRigRoot.position;
                offset.y = 0f; // Ignore vertical offset from headset

                // 4️⃣ Position rig at spawn point
                Vector3 targetPosition = spawn.transform.position - offset;
                ovrCameraRigRoot.position = targetPosition;

                // 5️⃣ Set Y rotation only
                Vector3 spawnEuler = spawn.transform.eulerAngles;
                ovrCameraRigRoot.rotation = Quaternion.Euler(0f, spawnEuler.y, 0f);

                // 6️⃣ Recenter BEFORE final positioning (optional)
                List<XRInputSubsystem> subsystems = new List<XRInputSubsystem>();
                SubsystemManager.GetSubsystems(subsystems);
                foreach (var xr in subsystems)
                {
                    xr.TryRecenter();
                }

                Debug.Log($"[SpawnPlayerOnLoad] Rig positioned at: {ovrCameraRigRoot.position}");
                Debug.Log($"[SpawnPlayerOnLoad] CenterEye at: {centerEye.position}");
                Debug.Log($"[SpawnPlayerOnLoad] Spawn point at: {spawn.transform.position}");
            }
            else
            {
                Debug.LogWarning("[SpawnPlayerOnLoad] CenterEyeAnchor not found.");
            }
        }
        else
        {
            Debug.LogWarning($"[SpawnPlayerOnLoad] Spawn point or camera rig not found in scene: {scene.name}");
        }
    }
}