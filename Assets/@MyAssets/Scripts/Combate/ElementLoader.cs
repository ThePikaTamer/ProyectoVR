using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class ElementRelations
{
    public Dictionary<string, List<string>> efectividades;
    public Dictionary<string, List<string>> resistencias;
}

public class ElementLoader : MonoBehaviour
{
    public ElementRelations elementos;

    void Start()
    {
        LoadElementData();
    }

    void LoadElementData()
    {
        string path = Application.streamingAssetsPath + "/elementos.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            elementos = JsonUtility.FromJson<ElementRelations>(json);
        }
        else
        {
            Debug.LogError("Archivo JSON de elementos no encontrado en " + path);
        }
    }

    // Método para comprobar si un elemento es efectivo contra otro
    public bool EsEfectivoContra(string elementoAtacante, string elementoDefensor)
    {
        return elementos.efectividades.ContainsKey(elementoAtacante) &&
               elementos.efectividades[elementoAtacante].Contains(elementoDefensor);
    }

    // Método para comprobar si un elemento es resistente a otro
    public bool EsResistenteContra(string elementoAtacante, string elementoDefensor)
    {
        return elementos.resistencias.ContainsKey(elementoDefensor) &&
               elementos.resistencias[elementoDefensor].Contains(elementoAtacante);
    }
}
