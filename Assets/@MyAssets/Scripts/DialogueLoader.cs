using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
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
        LoadDialogues();
    }

    public static void LoadDialogues()
    {
        if (Dialogues != null) return;  // ya cargado
        string path = Path.Combine(Application.streamingAssetsPath, "dialogues.json");
        if (!File.Exists(path))
        {
            Debug.LogError($"[DialogueLoader] No encuentro dialogues.json en: {path}");
            Dialogues = new Dictionary<string, string[]>();
            return;
        }

        string json = File.ReadAllText(path);
        DialogueData data = JsonUtility.FromJson<DialogueData>(json);
        Dialogues = new Dictionary<string, string[]>();
        foreach (var item in data.items)
        {
            if (string.IsNullOrEmpty(item.scene)) continue;
            Dialogues[item.scene.ToLower()] = item.sentences;
        }

        Debug.Log($"[DialogueLoader] Cargados {Dialogues.Count} diálogos.");
    }
}
