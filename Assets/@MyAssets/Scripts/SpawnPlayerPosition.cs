using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;

public class SpawnPlayerPosition : MonoBehaviour
{
    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var spawn = GameObject.FindWithTag("PlayerSpawner");
        if (spawn == null)
        {
            Debug.LogWarning("No he encontrado ningún GameObject con la tag 'PlayerSpawn'");
            return;
        }
        var rig = FindObjectOfType<XROrigin>();
        if (rig != null)
        {
            rig.transform.position = spawn.transform.position;
            rig.transform.rotation = spawn.transform.rotation;
        
            foreach (var subsystem in new List<XRInputSubsystem>())
                if (subsystem.running)
                    subsystem.TryRecenter();
        }

    }
}
