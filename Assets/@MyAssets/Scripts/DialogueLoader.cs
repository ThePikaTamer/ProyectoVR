using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;

[Serializable]
public class DialogueItem
{
    public string scene;
    public string[] sentences;
}

[Serializable]
public class DialogueData
{
    public DialogueItem[] items;
}

public class DialogueLoader : MonoBehaviour
{
    public static Dictionary<string, string[]> Dialogues { get; private set; }

    void Awake()
    {
        StartCoroutine(LoadDialogues());
    }

    IEnumerator LoadDialogues()
    {
        if (Dialogues != null) yield break;

        string filePath = Path.Combine(Application.streamingAssetsPath, "dialogues.json");
        string json;

#if UNITY_ANDROID && !UNITY_EDITOR
            UnityWebRequest www = UnityWebRequest.Get(filePath);
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success) {
                Debug.LogError($"[DialogueLoader] Error cargando {filePath}: {www.error}");
                json = "{}";
            } else json = www.downloadHandler.text;
#else
        if (!File.Exists(filePath))
        {
            Debug.LogError($"[DialogueLoader] No existe {filePath}");
            json = "{}";
        }
        else json = File.ReadAllText(filePath);
#endif

        var data = JsonUtility.FromJson<DialogueData>(json);
        Dialogues = new Dictionary<string, string[]>();
        foreach (var item in data.items)
        {
            if (string.IsNullOrEmpty(item.scene)) continue;
            Dialogues[item.scene.ToLower()] = item.sentences;
        }

        Debug.Log($"[DialogueLoader] Cargados {Dialogues.Count} diálogos desde StreamingAssets");
    }
}
